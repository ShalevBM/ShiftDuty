using ShiftDuty.Web.BLL; // שכבת BLL
using ShiftDuty.Web.DAL; // שכבת DAL (Db לעזר)
using ShiftDuty.Web.Security;
using System; // טיפוסים בסיסיים
using System.Data; // DataTable
using System.Globalization; // המרת תאריכים
using System.Web.UI.WebControls; // ולידציות ופקדי WebForms
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // מרחב שמות תואם ל-Inherits
{
    public partial class EmployeeAddEdit : System.Web.UI.Page // מחלקת הדף
    {
        private readonly EmployeeBL _bl = new EmployeeBL(); // מופע BLL לעובדים
        private readonly Db _db = new Db(); // מופע Db לשאילתות עזר למחלקות/תפקידים

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת הדף
        {
            Auth.RequireAdmin(this);
            if (!IsPostBack) // רץ רק בטעינה ראשונה של הדף
            {
                BindLookups(); // טעינת רשימות מחלקות/תפקידים
                LoadIfEdit(); // אם יש ?id ב-QueryString—טוען נתוני עריכה
            }
        }

        private void BindLookups() // טעינת קומבואים של מחלקות ותפקידים
        {
            var cmdDept = new System.Data.SqlClient.SqlCommand("SELECT Id, Name FROM Departments WHERE IsActive=1 ORDER BY Name"); // שאילתת מחלקות פעילות
            var cmdRole = new System.Data.SqlClient.SqlCommand("SELECT Id, Name FROM Roles WHERE IsActive=1 ORDER BY Name"); // שאילתת תפקידים פעילים

            DataTable dtDept = _db.ExecQuery(cmdDept); // שליפת מחלקות
            DataTable dtRole = _db.ExecQuery(cmdRole); // שליפת תפקידים

            ddlDepartment.DataSource = dtDept; // מקור נתונים למחלקות
            ddlDepartment.DataTextField = "Name"; // שדה תצוגה
            ddlDepartment.DataValueField = "Id"; // שדה ערך
            ddlDepartment.DataBind(); // קשירה

            ddlRole.DataSource = dtRole; // מקור נתונים לתפקידים
            ddlRole.DataTextField = "Name"; // תצוגה
            ddlRole.DataValueField = "Id"; // ערך
            ddlRole.DataBind(); // קשירה
        }

        private void LoadIfEdit() // טעינת נתוני עובד לעריכה
        {
            string idStr = Request.QueryString["id"]; // שליפת id מה-QueryString
            Guid id = Guid.Empty; // אתחול מזהה למניעת CS0165
            if (!string.IsNullOrEmpty(idStr) && Guid.TryParse(idStr, out id)) // בדיקת id תקין
            {
                DataTable dt = _bl.Get(id); // שליפת נתוני העובד מה-BLL
                if (dt.Rows.Count == 1) // אם נמצאה שורה אחת
                {
                    var r = dt.Rows[0]; // השורה היחידה
                    txtFullName.Text = Convert.ToString(r["FullName"]); // הצבת שם מלא לשדה
                    txtPhone.Text = Convert.ToString(r["Phone"]); // טלפון
                    txtEmail.Text = Convert.ToString(r["Email"]); // אימייל

                    // בחירת מחלקה אם קיימת ערך ברשימה
                    string deptVal = r["DepartmentId"] == DBNull.Value ? "" : Convert.ToString(r["DepartmentId"]); // ערך מחלקה כטקסט
                    SafeSelect(ddlDepartment, deptVal); // בחירה בטוחה

                    // בחירת תפקיד אם קיימת ערך ברשימה
                    string roleVal = r["RoleId"] == DBNull.Value ? "" : Convert.ToString(r["RoleId"]); // ערך תפקיד כטקסט
                    SafeSelect(ddlRole, roleVal); // בחירה בטוחה

                    chkActive.Checked = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"]); // סימון פעיל
                    txtNotes.Text = Convert.ToString(r["Notes"]); // הערות

                    DateTime hireDate; // משתנה תאריך תחילה
                    if (DateTime.TryParse(Convert.ToString(r["HireDate"]), out hireDate)) // אם יש תאריך
                        txtHireDate.Text = hireDate.ToString("yyyy-MM-dd"); // הצגת תאריך בפורמט קבוע
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e) // אירוע לחיצה על שמירה
        {
            string idStr = Request.QueryString["id"]; // קריאת id מה-QueryString
            Guid id = Guid.Empty; // אתחול מזהה למניעת CS0165
            bool isEdit = !string.IsNullOrEmpty(idStr) && Guid.TryParse(idStr, out id); // בדיקת מצב עריכה

            string fullName = txtFullName.Text; // שם מלא מהטופס
            string phone = txtPhone.Text; // טלפון מהטופס
            string email = txtEmail.Text; // אימייל מהטופס

            Guid? departmentId = string.IsNullOrEmpty(ddlDepartment.SelectedValue) ? (Guid?)null : Guid.Parse(ddlDepartment.SelectedValue); // המרת מחלקה ל-Guid?
            Guid? roleId = string.IsNullOrEmpty(ddlRole.SelectedValue) ? (Guid?)null : Guid.Parse(ddlRole.SelectedValue); // המרת תפקיד ל-Guid?

            DateTime? hireDate = null; // אתחול תאריך תחילה
            if (!string.IsNullOrWhiteSpace(txtHireDate.Text)) // אם המשתמש הקליד תאריך
            {
                DateTime hd; // משתנה תאריך זמני
                if (DateTime.TryParseExact(txtHireDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out hd)) // ניסיון המרה
                    hireDate = hd; // שמירת התאריך אם ההמרה הצליחה
            }

            bool isActive = chkActive.Checked; // קריאת סטטוס פעיל
            string notes = txtNotes.Text; // הערות

            try // בלוק ניסיון לביצוע
            {
                if (!isEdit) // אם מצב הוספה
                {
                    _bl.Create(fullName, phone, email, departmentId, roleId, hireDate, isActive, notes, null); // יצירת עובד חדש
                }
                else // מצב עריכה
                {
                    _bl.Update(id, fullName, phone, email, departmentId, roleId, hireDate, isActive, notes, null); // עדכון עובד קיים
                }

                Response.Redirect("~/AdminManage/Pages/Employees.aspx"); // חזרה לרשימה לאחר שמירה
            }
            catch (Exception ex) // טיפול בשגיאה
            {
                valSum.HeaderText = "שגיאה בשמירה:"; // כותרת לתקציר שגיאות
                valSum.ForeColor = System.Drawing.Color.Red; // צבע אדום לשגיאה
                Page.Validators.Add(new CustomValidator { IsValid = false, ErrorMessage = ex.Message }); // הוספת שגיאה לרשימת הולידציה
            }
        }

        private void SafeSelect(DropDownList ddl, string value) // בחירה בטוחה ב-DDL (רק אם הערך קיים)
        {
            if (string.IsNullOrEmpty(value)) return; // אין מה לבחור אם ריק
            var item = ddl.Items.FindByValue(value); // איתור פריט לפי ערך
            if (item != null) ddl.SelectedValue = value; // קביעה רק אם קיים כדי למנוע חריגה
        }
    }
}
