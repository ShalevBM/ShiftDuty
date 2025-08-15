using ShiftDuty.Web.BLL; // BLL
using ShiftDuty.Web.Models; // מודל
using System; // טיפוסים ותאריכים
using System.Configuration; // ConnectionString
using System.Data; // DataTable לקשירות
using System.Data.SqlClient; // לשליפות ישירות
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // חייב להתאים ל-Inherits
{
    public partial class AssignmentsAddEdit : System.Web.UI.Page // דף הוספה/עריכה
    {
        private readonly ShiftAssignmentBL _bl = new ShiftAssignmentBL(); // BLL שיבוצים
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור לשליפות עזר

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינה
        {
            Auth.RequireAdmin(this);
            if (!IsPostBack) // רק בפעם הראשונה
            {
                BindEmployees(); // טעינת עובדים
                BindShifts(); // טעינת משמרות

                // מילוי ברירת מחדל לשדה תאריך אם ריק (נוח להזנה)
                if (string.IsNullOrWhiteSpace(txtAssignedAt.Text)) // בדיקה אם אין ערך
                    txtAssignedAt.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm"); // כתיבת תאריך-שעה נוכחיים

                string id = Request.QueryString["id"]; // קריאת מזהה אם בעריכה
                if (!string.IsNullOrEmpty(id)) // אם יש מזהה
                {
                    hfId.Value = id; // שמירה בשדה מוסתר
                    LoadEntity(new Guid(id)); // טעינה לטופס
                }
            }
        }

        private void BindEmployees() // מילוי רשימת עובדים
        {
            string sql = "SELECT Id, FullName FROM dbo.Employees ORDER BY FullName"; // שאילתת שליפה
            var dt = new DataTable(); // טבלה
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var da = new SqlDataAdapter(sql, con)) // מתאם
            {
                da.Fill(dt); // מילוי טבלה
            }
            ddlEmployee.DataSource = dt; // מקור נתונים
            ddlEmployee.DataTextField = "FullName"; // שם להצגה
            ddlEmployee.DataValueField = "Id"; // ערך GUID
            ddlEmployee.DataBind(); // קשירה
            ddlEmployee.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- בחר עובד --", "")); // פריט בחירה
        }

        private void BindShifts() // מילוי רשימת משמרות
        {
            string sql = @"
SELECT s.Id,
       CONVERT(NVARCHAR(10), s.ShiftDate, 104) + N' | ' + st.Name + N' | ' +
       RIGHT('0'+CONVERT(VARCHAR(2), DATEPART(HOUR, st.StartTime)),2) + ':' + RIGHT('0'+CONVERT(VARCHAR(2), DATEPART(MINUTE, st.StartTime)),2)
       + N'-' +
       RIGHT('0'+CONVERT(VARCHAR(2), DATEPART(HOUR, st.EndTime)),2) + ':' + RIGHT('0'+CONVERT(VARCHAR(2), DATEPART(MINUTE, st.EndTime)),2)
       AS DisplayText
FROM dbo.Shifts s
INNER JOIN dbo.ShiftTemplates st ON s.TemplateId = st.Id
ORDER BY s.ShiftDate DESC"; // בניית תצוגה ידידותית
            var dt = new DataTable(); // טבלה
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var da = new SqlDataAdapter(sql, con)) // מתאם
            {
                da.Fill(dt); // מילוי טבלה
            }
            ddlShift.DataSource = dt; // מקור
            ddlShift.DataTextField = "DisplayText"; // טקסט
            ddlShift.DataValueField = "Id"; // ערך
            ddlShift.DataBind(); // קשירה
            ddlShift.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- בחר משמרת --", "")); // פריט בחירה
        }

        private void LoadEntity(Guid id) // טעינת ישות למסך בעריכה
        {
            var dt = _bl.GetById(id); // שליפה מה-BL
            if (dt.Rows.Count == 0) return; // אם לא נמצא – יציאה
            var dr = dt.Rows[0]; // שורה יחידה

            var shiftId = dr["ShiftId"].ToString(); // מזהה משמרת
            var empId = dr["EmployeeId"].ToString(); // מזהה עובד

            if (ddlShift.Items.FindByValue(shiftId) != null) ddlShift.SelectedValue = shiftId; // בחירת משמרת
            if (ddlEmployee.Items.FindByValue(empId) != null) ddlEmployee.SelectedValue = empId; // בחירת עובד

            txtNotes.Text = dr["Notes"] == DBNull.Value ? "" : dr["Notes"].ToString(); // הערות
            txtAssignedBy.Text = dr["AssignedBy"] == DBNull.Value ? "" : dr["AssignedBy"].ToString(); // שובץ ע"י

            // אם מגיע זמן שיבוץ מהמסד – מציגים, אחרת משאירים ברירת מחדל
            if (dt.Columns.Contains("AssignedOn") && dr["AssignedOn"] != DBNull.Value) // בדיקת עמודה וערך
                txtAssignedAt.Text = Convert.ToDateTime(dr["AssignedOn"]).ToString("yyyy-MM-dd HH:mm"); // הצגת זמן
        }

        protected void btnSave_Click(object sender, EventArgs e) // אירוע לחיצה שמירה
        {
            // ולידציות בסיסיות
            if (string.IsNullOrEmpty(ddlShift.SelectedValue)) { ShowMsg("בחר משמרת.", "warning"); return; } // בדיקת משמרת
            if (string.IsNullOrEmpty(ddlEmployee.SelectedValue)) { ShowMsg("בחר עובד.", "warning"); return; } // בדיקת עובד

            var a = new ShiftAssignment(); // יצירת אובייקט מודל

            // אם יש מזהה לעריכה – נטען אותו
            a.Id = string.IsNullOrEmpty(hfId.Value) ? Guid.Empty : new Guid(hfId.Value); // GUID קיים/ריק

            a.ShiftId = new Guid(ddlShift.SelectedValue); // מזהה משמרת מהנפתחת
            a.EmployeeId = new Guid(ddlEmployee.SelectedValue); // מזהה עובד מהנפתחת
            a.Notes = (txtNotes.Text ?? string.Empty).Trim(); // הערות (Trim)
            a.AssignedBy = (txtAssignedBy.Text ?? string.Empty).Trim(); // מי שיבץ (Trim)

            // פרס של AssignedAt עם ברירת מחדל "עכשיו" אם הקלט לא תקין
            if (!DateTime.TryParse(txtAssignedAt.Text, out var t)) t = DateTime.Now; // ניסיון פרס
            a.AssignedAt = t; // כתיבת זמן

            // שמירה – בהתאם אם הוספה או עדכון (BL מחזיר סטטוס int)
            int status = (a.Id == Guid.Empty) ? _bl.Insert(a) : _bl.Update(a); // קבלת סטטוס

            if (a.Id == Guid.Empty) // מצב הוספה
            {
                if (status == 1) // הוסף חדש
                {
                    ShowMsg("השיבוץ נשמר בהצלחה.", "success"); // הודעת הצלחה
                    ClearForm(); // ניקוי הטופס להוספה נוספת
                    BindEmployees(); // רענון רשימות (אם נוספו/נמחקו עובדים)
                    BindShifts(); // רענון משמרות
                }
                else if (status == 0) // כפילות
                {
                    ShowMsg("העובד כבר משובץ למשמרת הזו. לא בוצעה הוספה כפולה.", "warning"); // הודעת כפילות
                }
                else // שגיאה אחרת
                {
                    ShowMsg("אירעה שגיאה בעת שמירת השיבוץ.", "danger"); // הודעת כשל
                }
            }
            else // מצב עדכון
            {
                if (status == 1) // עודכן בהצלחה
                {
                    ShowMsg("השיבוץ עודכן בהצלחה.", "success"); // הודעת הצלחה
                }
                else if (status == 0) // ניסיון ליצור כפילות עם רשומה אחרת
                {
                    ShowMsg("לא עודכן – כבר קיימת רשומה עם אותו עובד לאותה משמרת.", "warning"); // הודעת כפילות
                }
                else if (status == -1) // לא נמצא Id לעדכון
                {
                    ShowMsg("לא נמצאה רשומה לעדכון (ייתכן שה‑Id שגוי).", "warning"); // Id לא קיים
                }
                else // שגיאה אחרת
                {
                    ShowMsg("אירעה שגיאה בעת עדכון השיבוץ.", "danger"); // הודעת כשל
                }
            }
        }

        private void ClearForm() // ניקוי הטופס להוספה נוספת
        {
            hfId.Value = string.Empty; // איפוס מזהה
            ddlShift.SelectedIndex = 0; // חזרה לפריט ברירת המחדל
            ddlEmployee.SelectedIndex = 0; // חזרה לפריט ברירת המחדל
            txtNotes.Text = string.Empty; // ניקוי הערות
            txtAssignedBy.Text = string.Empty; // ניקוי "שובץ ע"י"
            txtAssignedAt.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm"); // מילוי זמן נוכחי
        }

        private void ShowMsg(string text, string type) // הצגת הודעה Bootstrap (success|warning|danger|info)
        {
            // דורש ב-ASPX: <asp:Literal ID="lblMsg" runat="server" EnableViewState="false" />
            lblMsg.Text = $"<div class='alert alert-{type} mb-3'>{Server.HtmlEncode(text)}</div>"; // הזרקת הודעה בטוחה
        }
    }
}
