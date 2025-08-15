using System; // טיפוסים ותאריכים
using System.Configuration; // קריאת Connection String
using System.Data; // DataTable לתוצאות
using System.Data.SqlClient; // ADO.NET לשליפות
using System.IO; // עבודה עם קבצים
using System.Text; // StringBuilder לבניית HTML
using System.Web; // Server.MapPath, HttpUtility
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.Employee.Pages // מרחב שמות (חייב להתאים ל-Inherits בדף)
{
    public partial class Dashboard : System.Web.UI.Page // קוד-מאחורי של הדאשבורד
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור למסד

        private const string UploadsNotesVirtual = "~/Uploads/Notes"; // נתיב וירטואלי להצגת תמונות
        private string UploadsNotesPhysical => Server.MapPath(UploadsNotesVirtual); // נתיב פיזי לשמירה

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת הדף
        {
            Auth.RequireLogin(this); // ✅ רק התחברות חובה — גם Worker וגם Admin נכנסים

            // ❌ הסר/השבת את פלטי הדיבאג מהמסך (מבלבלים משתמשים ויכולים לדלוף מידע)
            // Response.Write(Application["Roles"]);
            // Response.Write("<br/>");
            // Response.Write(Application["DefaultShiftHours"]);

            // אופציונלי: אם RequireLogin כבר מבטיח שיש UserId, אפשר לוותר על זה.
            if (Session["UserId"] == null) // הגנת יתר: אם אין משתמש בסשן
            {
                Response.Redirect("~/Login.aspx", true); // חזרה ללוגין
                return; // יציאה בטוחה (ללא continue)
            }

            if (!IsPostBack) // רק בטעינה ראשונה
            {
                EnsureUploadsFolder(); // ודא תיקיית העלאות
                DateTime today = DateTime.Today; // היום
                DateTime weekStart = StartOfWeekSunday(today); // ראשון של השבוע
                hfWeekStart.Value = weekStart.ToString("yyyy-MM-dd"); // שמירה בהידדן
                BindWeek(); // בניית טבלת השבוע
                LoadWeekNote(weekStart); // טעינת הערה/תמונה לשבוע
            }
        }


        private static DateTime StartOfWeekSunday(DateTime date) // מחזיר את יום ראשון של השבוע
        {
            int diff = (int)date.DayOfWeek; // Sunday=0
            return date.AddDays(-diff).Date; // הזזה לראשון
        }

        protected void btnPrevWeek_Click(object sender, EventArgs e) // כפתור שבוע קודם
        {
            DateTime ws = DateTime.Parse(hfWeekStart.Value); // תחילת שבוע נוכחי
            DateTime prev = ws.AddDays(-7); // שבוע אחורה
            hfWeekStart.Value = prev.ToString("yyyy-MM-dd"); // עדכון הידדן
            BindWeek(); // רענון לוח
            LoadWeekNote(prev); // טעינת הערה/תמונה
        }

        protected void btnNextWeek_Click(object sender, EventArgs e) // כפתור שבוע הבא
        {
            DateTime ws = DateTime.Parse(hfWeekStart.Value); // תחילת שבוע נוכחי
            DateTime next = ws.AddDays(7); // שבוע קדימה
            hfWeekStart.Value = next.ToString("yyyy-MM-dd"); // עדכון הידדן
            BindWeek(); // רענון לוח
            LoadWeekNote(next); // טעינת הערה/תמונה
        }

        private void BindWeek() // בניית הלוח השבועי
        {
            DateTime weekStart = DateTime.Parse(hfWeekStart.Value); // תחילת שבוע
            DateTime weekEnd = weekStart.AddDays(7); // סוף שבוע (בלעדי)
            lblWeekRange.Text = $"{weekStart:dd/MM/yyyy} - {weekEnd.AddDays(-1):dd/MM/yyyy}"; // טווח תאריכים

            DataTable dt = GetWeekAssignments(weekStart, weekEnd); // שליפת שיבוצים
            string html = BuildWeekHtml(weekStart, dt); // בניית HTML תצוגה

            phWeek.Controls.Clear(); // ניקוי אזור התצוגה
            phWeek.Controls.Add(new System.Web.UI.LiteralControl(html)); // הזרקת HTML
        }

        private DataTable GetWeekAssignments(DateTime from, DateTime to) // שליפת שיבוצים מה-View
        {
            var dt = new DataTable(); // טבלת תוצאות
            string sql = @"
SELECT 
    ShiftDate,              -- תאריך משמרת
    StartTime,              -- שעת התחלה
    EndTime,                -- שעת סיום
    FullName     AS EmployeeName, -- שם עובד
    TemplateName,           -- שם תבנית
    LocationName            -- שם מיקום
FROM dbo.v_AssignmentsDetailed
WHERE ShiftDate >= @From AND ShiftDate < @To
ORDER BY ShiftDate, StartTime, EmployeeName;"; // סדר תצוגה

            using (var con = new SqlConnection(_connStr)) // חיבור DB
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            using (var da = new SqlDataAdapter(cmd)) // דאפטר למילוי
            {
                cmd.Parameters.Add("@From", SqlDbType.Date).Value = from.Date; // פרמטר התחלה
                cmd.Parameters.Add("@To", SqlDbType.Date).Value = to.Date; // פרמטר סוף
                da.Fill(dt); // מילוי לטבלה
            }

            return dt; // החזרה
        }

        private static string AsTimeHHmm(object val) // המרת שעה ל-HH:mm
        {
            if (val == null || val == DBNull.Value) return ""; // אין ערך
            if (val is TimeSpan ts) return ts.ToString(@"hh\:mm"); // TimeSpan
            if (val is DateTime dt) return dt.ToString("HH:mm"); // DateTime
            if (TimeSpan.TryParse(val.ToString(), out var ts2)) return ts2.ToString(@"hh\:mm"); // פרסינג מחרוזת -> TimeSpan
            if (DateTime.TryParse(val.ToString(), out var dt2)) return dt2.ToString("HH:mm"); // פרסינג מחרוזת -> DateTime
            return ""; // פולבק
        }

        private enum ShiftBucket { Morning, Afternoon, Night } // קבוצות משמרות

        private static ShiftBucket GetBucket(object startTimeObj) // קביעה אם בוקר/צהריים/לילה
        {
            TimeSpan start = TimeSpan.Zero; // ברירת מחדל
            if (startTimeObj is TimeSpan ts) start = ts; // אם TimeSpan
            else if (startTimeObj is DateTime dt) start = dt.TimeOfDay; // אם DateTime
            else TimeSpan.TryParse(startTimeObj?.ToString() ?? "00:00", out start); // נסיון ממחרוזת

            if (start >= new TimeSpan(6, 0, 0) && start < new TimeSpan(14, 0, 0)) return ShiftBucket.Morning; // בוקר
            if (start >= new TimeSpan(14, 0, 0) && start < new TimeSpan(22, 0, 0)) return ShiftBucket.Afternoon; // צהריים
            return ShiftBucket.Night; // לילה
        }

        private string BuildWeekHtml(DateTime weekStart, DataTable dt) // בניית HTML לשבוע
        {
            var sb = new StringBuilder(); // בונה מחרוזת
            sb.Append("<div class='week-grid'>"); // פתיחת גריד

            for (int i = 0; i < 7; i++) // מעבר על 7 ימים
            {
                DateTime day = weekStart.AddDays(i); // היום הנוכחי
                string dayFilter = string.Format(
                    "ShiftDate >= #{0}# AND ShiftDate < #{1}#",
                    day.ToString("MM/dd/yyyy"), // תחילת היום
                    day.AddDays(1).ToString("MM/dd/yyyy") // סוף היום (בלעדי)
                ); // פילטר ל-DataTable.Select

                DataRow[] rows = dt.Select(dayFilter, "StartTime, EmployeeName"); // שורות של אותו יום

                var morning = new StringBuilder(); // מצבור בוקר
                var afternoon = new StringBuilder(); // מצבור צהריים
                var night = new StringBuilder(); // מצבור לילה

                foreach (DataRow r in rows) // בניית פריטים לכל שורה
                {
                    string emp = Convert.ToString(r["EmployeeName"]); // שם עובד
                    string tpl = Convert.ToString(r["TemplateName"]); // תבנית
                    string loc = Convert.ToString(r["LocationName"]); // מיקום
                    string start = AsTimeHHmm(r["StartTime"]); // התחלה
                    string end = AsTimeHHmm(r["EndTime"]); // סיום

                    string itemHtml =
                        $"<div class='shift-item'><div><strong>{emp}</strong></div><div class='small'>{tpl} · {start}-{end}</div><div class='small text-muted'>{loc}</div></div>"; // כרטיסית משמרת

                    var bucket = GetBucket(r["StartTime"]); // קבוצה לפי שעה
                    if (bucket == ShiftBucket.Morning) morning.Append(itemHtml); // לבוקר
                    else if (bucket == ShiftBucket.Afternoon) afternoon.Append(itemHtml); // לצהריים
                    else night.Append(itemHtml); // ללילה
                }

                sb.Append("<div class='day-card'>"); // פתיחת קלף יום
                sb.Append("<div class='day-header'>"); // כותרת
                sb.Append($"<div class='day-title'>{GetHebDayName(day.DayOfWeek)}</div>"); // שם יום
                sb.Append($"<div class='text-muted'>{day:dd/MM}</div>"); // תאריך
                sb.Append("</div>"); // סיום כותרת

                sb.Append("<div class='shift-group'>"); // קבוצת בוקר
                sb.Append("<div class='shift-title'>בוקר</div>");
                sb.Append(morning.Length > 0 ? morning.ToString() : "<div class='text-muted small'>אין שיבוצים</div>");
                sb.Append("</div>");

                sb.Append("<div class='shift-group'>"); // קבוצת צהריים
                sb.Append("<div class='shift-title'>צהריים</div>");
                sb.Append(afternoon.Length > 0 ? afternoon.ToString() : "<div class='text-muted small'>אין שיבוצים</div>");
                sb.Append("</div>");

                sb.Append("<div class='shift-group'>"); // קבוצת לילה
                sb.Append("<div class='shift-title'>לילה</div>");
                sb.Append(night.Length > 0 ? night.ToString() : "<div class='text-muted small'>אין שיבוצים</div>");
                sb.Append("</div>");

                sb.Append("</div>"); // סיום קלף יום
            }

            sb.Append("</div>"); // סיום גריד
            return sb.ToString(); // החזרת HTML
        }

        private static string GetHebDayName(DayOfWeek dow) // שם יום בעברית
        {
            switch (dow) // לפי enum
            {
                case DayOfWeek.Sunday: return "ראשון"; // א'
                case DayOfWeek.Monday: return "שני"; // ב'
                case DayOfWeek.Tuesday: return "שלישי"; // ג'
                case DayOfWeek.Wednesday: return "רביעי"; // ד'
                case DayOfWeek.Thursday: return "חמישי"; // ה'
                case DayOfWeek.Friday: return "שישי"; // ו'
                case DayOfWeek.Saturday: return "שבת"; // ש'
                default: return ""; // פולבק
            }
        }

        // ====== אזור הערות + תמונה לשבוע ======

        private void EnsureUploadsFolder() // יצירת תיקיית ההעלאות אם חסרה
        {
            if (!Directory.Exists(UploadsNotesPhysical)) // אם לא קיימת
            {
                Directory.CreateDirectory(UploadsNotesPhysical); // צור אותה
            }
        }

        private Guid GetCurrentUserId() // החזרת מזהה משתמש מה-Session
        {
            object val = Session["UserId"]; // קריאה מהסשן
            if (val is Guid g) return g; // אם זה כבר GUID
            Guid parsed; // משתנה עזר
            if (val != null && Guid.TryParse(val.ToString(), out parsed)) return parsed; // פרסינג ממחרוזת
            Response.Redirect("~/Login.aspx"); // אם אין – חזרה ללוגין
            return Guid.Empty; // החזרה מגן
        }

        private sealed class NoteState // אובייקט עזר למצב ההערה
        {
            public string ImagePath { get; set; } // נתיב תמונה (וירטואלי)
        }

        private NoteState GetNoteState(Guid userId, DateTime weekStart) // שליפת מצב הערה (רק נתיב תמונה)
        {
            const string sql = @"SELECT TOP 1 ImagePath FROM dbo.EmployeeWeekNotes WHERE UserId=@u AND WeekStartDate=@ws"; // שאילתה
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.Add("@u", SqlDbType.UniqueIdentifier).Value = userId; // uid
                cmd.Parameters.Add("@ws", SqlDbType.Date).Value = weekStart.Date; // שבוע
                con.Open(); // פתיחה
                using (var rd = cmd.ExecuteReader()) // רידר
                {
                    if (rd.Read()) // אם יש שורה
                    {
                        return new NoteState { ImagePath = rd.IsDBNull(0) ? null : rd.GetString(0) }; // בניה מהתוצאה
                    }
                }
            }
            return new NoteState { ImagePath = null }; // ברירת מחדל
        }

        private void LoadWeekNote(DateTime weekStart) // טעינת הערה/תמונה לדף
        {
            Guid userId = GetCurrentUserId(); // uid
            if (userId == Guid.Empty) return; // הגנה

            const string sql = @"
SELECT TOP 1 Note, ImagePath
FROM dbo.EmployeeWeekNotes
WHERE UserId = @uid AND WeekStartDate = @ws"; // שליפה

            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.Add("@uid", SqlDbType.UniqueIdentifier).Value = userId; // uid
                cmd.Parameters.Add("@ws", SqlDbType.Date).Value = weekStart.Date; // שבוע
                con.Open(); // פתיחה
                using (var rd = cmd.ExecuteReader()) // רידר
                {
                    if (rd.Read()) // אם נמצאה רשומה
                    {
                        txtNote.Text = rd.IsDBNull(0) ? "" : rd.GetString(0); // טקסט מהמסד
                        string imgPath = rd.IsDBNull(1) ? null : rd.GetString(1); // נתיב תמונה
                        if (!string.IsNullOrWhiteSpace(imgPath)) // אם יש תמונה
                        {
                            imgPreview.ImageUrl = ResolveUrl(imgPath); // הצגה
                            imgPreview.Visible = true; // נראה
                        }
                        else
                        {
                            imgPreview.Visible = false; // אין מה להציג
                        }
                    }
                    else // אין רשומה
                    {
                        txtNote.Text = ""; // טקסט ריק
                        imgPreview.Visible = false; // אין תמונה
                    }
                }
            }
        }

        private void UpsertWeekNote(Guid userId, DateTime weekStart, string noteHtml, string imageVirtualPath) // יצירה/עדכון רשומת הערה
        {
            const string sql = @"
UPDATE dbo.EmployeeWeekNotes
SET Note = @note, ImagePath = @img, IsImageHidden = 0, UpdatedAt = SYSUTCDATETIME()
WHERE UserId = @uid AND WeekStartDate = @ws;

IF @@ROWCOUNT = 0
BEGIN
    INSERT INTO dbo.EmployeeWeekNotes (Id, UserId, WeekStartDate, Note, ImagePath, IsImageHidden, CreatedAt, UpdatedAt)
    VALUES (NEWID(), @uid, @ws, @note, @img, 0, SYSUTCDATETIME(), SYSUTCDATETIME());
END"; // שומר תמיד IsImageHidden=0 (לא משתמשים בו בקוד)

            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.Add("@uid", SqlDbType.UniqueIdentifier).Value = userId; // uid
                cmd.Parameters.Add("@ws", SqlDbType.Date).Value = weekStart.Date; // שבוע
                cmd.Parameters.Add("@note", SqlDbType.NVarChar).Value = (object)noteHtml ?? DBNull.Value; // טקסט
                if (string.IsNullOrWhiteSpace(imageVirtualPath)) // אם אין נתיב תמונה
                    cmd.Parameters.Add("@img", SqlDbType.NVarChar, 255).Value = DBNull.Value; // שמור NULL
                else
                    cmd.Parameters.Add("@img", SqlDbType.NVarChar, 255).Value = imageVirtualPath; // שמור נתיב

                con.Open(); // פתיחה
                cmd.ExecuteNonQuery(); // ביצוע
            }
        }

        protected void btnSaveNote_Click(object sender, EventArgs e) // אירוע שמירה
        {
            Guid userId = GetCurrentUserId(); // uid
            if (userId == Guid.Empty) return; // הגנה

            DateTime weekStart = DateTime.Parse(hfWeekStart.Value); // תאריך תחילת שבוע
            string noteHtml = txtNote.Text ?? ""; // תוכן העורך
            string imageVirtualPath = null; // נתיב תמונה חדש/קיים

            var state = GetNoteState(userId, weekStart); // מצב קודם (לשימור תמונה קיימת)

            if (fuImage != null && fuImage.HasFile) // אם הועלתה תמונה חדשה
            {
                string ext = Path.GetExtension(fuImage.FileName)?.ToLowerInvariant() ?? ""; // סיומת
                bool okExt = ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".webp"; // בדיקת סוג
                if (!okExt) // קובץ לא תמונה
                {
                    lblMsg.CssClass = "text-danger"; // אדום
                    lblMsg.Text = "סוג הקובץ אינו נתמך. נא להעלות jpg/png/gif/webp."; // הודעה
                    return; // עצירה
                }

                EnsureUploadsFolder(); // ודא תיקייה
                string fileName = Guid.NewGuid().ToString("N") + ext; // שם קובץ ייחודי
                string physical = Path.Combine(UploadsNotesPhysical, fileName); // נתיב פיזי
                fuImage.SaveAs(physical); // שמירה לדיסק
                imageVirtualPath = VirtualPathUtility.AppendTrailingSlash(UploadsNotesVirtual) + fileName; // נתיב וירטואלי
            }
            else // אין העלאה חדשה
            {
                imageVirtualPath = state.ImagePath; // השאר את הנתיב הקיים
            }

            UpsertWeekNote(userId, weekStart, noteHtml, imageVirtualPath); // כתיבה למסד

            if (!string.IsNullOrWhiteSpace(imageVirtualPath)) // אם יש תמונה לשייך
            {
                imgPreview.ImageUrl = ResolveUrl(imageVirtualPath); // הצגה
                imgPreview.Visible = true; // נראה
            }
            else
            {
                imgPreview.Visible = false; // אין תמונה
            }

            lblMsg.CssClass = "text-success"; // ירוק
            lblMsg.Text = "השמירה בוצעה בהצלחה."; // הודעת הצלחה
        }

        protected void btnDeleteImage_Click(object sender, EventArgs e) // אירוע מחיקת תמונה
        {
            Guid userId = GetCurrentUserId(); // uid
            if (userId == Guid.Empty) return; // הגנה

            DateTime weekStart = DateTime.Parse(hfWeekStart.Value); // תאריך שבוע
            var state = GetNoteState(userId, weekStart); // מצב נוכחי (כולל הנתיב)

            if (!string.IsNullOrWhiteSpace(state.ImagePath)) // אם קיים נתיב לתמונה
            {
                try // ניסיון מחיקה פיזית
                {
                    string phys = Server.MapPath(state.ImagePath); // המרה לנתיב פיזי
                    if (File.Exists(phys)) File.Delete(phys); // מחיקה אם קיים
                }
                catch { /* בולע חריגה כדי לא להפיל את הדף; אפשר ללוג */ } // הגנה
            }

            const string sql = @"UPDATE dbo.EmployeeWeekNotes SET ImagePath = NULL, IsImageHidden = 0, UpdatedAt = SYSUTCDATETIME() WHERE UserId=@u AND WeekStartDate=@ws"; // ניקוי שדות
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.Add("@u", SqlDbType.UniqueIdentifier).Value = userId; // uid
                cmd.Parameters.Add("@ws", SqlDbType.Date).Value = weekStart.Date; // שבוע
                con.Open(); // פתיחה
                cmd.ExecuteNonQuery(); // ביצוע
            }

            imgPreview.Visible = false; // הסתרת התצוגה
            lblMsg.CssClass = "text-success"; // ירוק
            lblMsg.Text = "התמונה נמחקה בהצלחה."; // משוב למשתמש
        }
    }
}
