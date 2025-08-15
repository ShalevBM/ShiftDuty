using ShiftDuty.Web.BLL; // שכבת BLL
using System; // שימוש במחלקות בסיסיות
using System.Data; // שימוש ב-DataTable לטעינה
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // צריך להתאים ל-Inherits
{
    public partial class ShiftTemplateAddEdit : System.Web.UI.Page // דף הוספה/עריכה
    {
        private readonly ShiftTemplateBL _bl = new ShiftTemplateBL(); // BLL לעבודת הדף

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינה
        {
            Auth.RequireAdmin(this);
            if (!IsPostBack) // רק בטעינה הראשונה
            {
                string id = Request.QueryString["id"]; // קבלת פרמטר id מה-QueryString
                if (!string.IsNullOrEmpty(id)) // אם יש ערך => מצב עריכה
                {
                    hfId.Value = id; // שמירת המזהה בשדה חבוי
                    LoadTemplate(id); // טעינת נתוני התבנית לטופס
                }
                else // אין מזהה => מצב הוספה
                {
                    chkActive.Checked = true; // דיפולט תבנית פעילה
                }
            }
        }

        private void LoadTemplate(string id) // טעינת נתונים לעריכה
        {
            DataTable dt = _bl.Get(id); // שליפת התבנית לפי מזהה
            if (dt == null || dt.Rows.Count == 0) // אם לא נמצאה תבנית
            {
                lblMsg.CssClass = "text-danger"; // עיצוב שגיאה
                lblMsg.Text = "התבנית לא נמצאה."; // הודעה למשתמש
                return; // יציאה
            }

            DataRow r = dt.Rows[0]; // שורה יחידה עם הנתונים
            txtName.Text = r["Name"].ToString(); // מילוי שם
            txtStart.Text = TimeToHHmm(r["StartTime"]); // המרת Time ל-HH:mm
            txtEnd.Text = TimeToHHmm(r["EndTime"]); // המרת Time ל-HH:mm
            chkActive.Checked = Convert.ToBoolean(r["IsActive"]); // מצב פעיל
        }

        protected void btnSave_Click(object sender, EventArgs e) // לחיצה על "שמור"
        {
            lblMsg.Text = ""; // ניקוי הודעה קודמת
            lblMsg.CssClass = "mt-3 d-block"; // איפוס קלאסים

            // ולידציות בסיסיות בצד שרת
            if (string.IsNullOrWhiteSpace(txtName.Text)) // בדיקת שם
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "יש להזין שם תבנית.";
                return; // יציאה ללא שמירה
            }

            // המרת שעות מטקסט ל-TimeSpan
            if (!TryParseHHmm(txtStart.Text, out TimeSpan start)) // ניסיון לפרסר שעת התחלה
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "שעת התחלה בפורמט לא תקין (HH:mm).";
                return; // יציאה
            }

            if (!TryParseHHmm(txtEnd.Text, out TimeSpan end)) // ניסיון לפרסר שעת סיום
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "שעת סיום בפורמט לא תקין (HH:mm).";
                return; // יציאה
            }

            // ✅ מאפשרים משמרות שעוברות חצות:
            // אם end <= start – פירושו שהסיום ביום הבא, ולכן מוסיפים 24 שעות לצורך חישוב משך.
            double durationHours = (end > start)
                ? (end - start).TotalHours
                : (end + TimeSpan.FromHours(24) - start).TotalHours;

            // ✅ בדיקת היגיון למשמרת
            if (durationHours <= 0 || durationHours > 24)
            {
                lblMsg.CssClass = "text-danger";
                lblMsg.Text = "משך המשמרת חייב להיות בין 0 ל-24 שעות.";
                return;
            }

            string id = hfId.Value; // קריאת מזהה (יהיה ריק בהוספה)
            bool isActive = chkActive.Checked; // סטטוס פעיל

            try // בלוק ניסיון/תפיסה לשמירה
            {
                if (string.IsNullOrEmpty(id)) // הוספה
                {
                    int rows = _bl.Create(txtName.Text.Trim(), start, end, isActive); // שמירה דרך BLL
                    if (rows > 0) // אם הצליח
                    {
                        Response.Redirect("~/AdminManage/Pages/ShiftTemplates.aspx"); // חזרה לרשימה
                        return; // יציאה
                    }

                    lblMsg.CssClass = "text-danger"; // אם לא נשמרה שורה
                    lblMsg.Text = "לא נשמרו נתונים.";
                    return; // יציאה
                }

                // עדכון
                int affected = _bl.Update(id, txtName.Text.Trim(), start, end, isActive); // עדכון דרך BLL
                if (affected > 0) // אם הצליח
                {
                    Response.Redirect("~/AdminManage/Pages/ShiftTemplates.aspx"); // חזרה לרשימה
                    return; // יציאה
                }

                lblMsg.CssClass = "text-danger"; // אם לא עודכנה שורה
                lblMsg.Text = "לא עודכנו נתונים.";
            }
            catch (Exception ex) // טיפול בשגיאה בלתי צפויה
            {
                lblMsg.CssClass = "text-danger"; // עיצוב שגיאה
                lblMsg.Text = "שגיאה בשמירה: " + ex.Message; // הצגת הודעה
            }
        }

        private static bool TryParseHHmm(string text, out TimeSpan time) // המרת "HH:mm" ל-TimeSpan בבטחה
        {
            time = default(TimeSpan); // אתחול ערך ברירת מחדל
            if (string.IsNullOrWhiteSpace(text)) // אם ריק
            {
                return false; // החזרה כשגיאה
            }

            string[] parts = text.Trim().Split(':'); // פיצול לפי נקודתיים
            if (parts.Length != 2) // חייבים שני חלקים
            {
                return false; // החזרה כשגיאה
            }

            int hh; // שעות
            int mm; // דקות

            bool okH = int.TryParse(parts[0], out hh); // ניסיון לפרסר שעות
            bool okM = int.TryParse(parts[1], out mm); // ניסיון לפרסר דקות
            if (!okH || !okM) // אם אחד מהם לא מספר
            {
                return false; // החזרה כשגיאה
            }

            if (hh < 0 || hh > 23) // טווח שעות
            {
                return false; // החזרה כשגיאה
            }

            if (mm < 0 || mm > 59) // טווח דקות
            {
                return false; // החזרה כשגיאה
            }

            time = new TimeSpan(hh, mm, 0); // יצירת TimeSpan מהשעות/דקות
            return true; // הצלחה
        }

        private static string TimeToHHmm(object sqlTimeValue) // המרת ערך Time מ-SQL לטקסט "HH:mm"
        {
            try // ניסיון המרה
            {
                TimeSpan ts = (TimeSpan)sqlTimeValue; // המרת אובייקט ל-TimeSpan
                return ts.ToString(@"hh\:mm"); // פורמט "HH:mm"
            }
            catch // במקרה שערך לא תקין
            {
                return ""; // מחזיר ריק
            }
        }
    }
}
