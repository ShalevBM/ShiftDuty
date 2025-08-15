using ShiftDuty.Web.BLL; // שכבת BLL קיימת
using ShiftDuty.Web.Models; // מודל Shift
using System; // שימוש בתאריכים ו-GUID
using System.Configuration; // קריאת חיבור למיקומים במקרה של שליפה ישירה
using System.Data; // DataTable לקשירות
using System.Data.SqlClient; // ADO.NET למיקומים אם אין BLL/ DAL מוכנים
using System.Globalization; // המרת מחרוזת לתאריך בתרבות ספציפית
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // חייב להתאים ל-Inherits
{
    public partial class ShiftsAddEdit : System.Web.UI.Page // מחלקת דף ההוספה/עריכה
    {
        private readonly ShiftBL _bl = new ShiftBL(); // BLL למשמרות
        private readonly ShiftTemplateBL _tplBl = new ShiftTemplateBL(); // BLL לתבניות (קיים אצלך)

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינה
        {
            Auth.RequireAdmin(this);
            if (!IsPostBack) // רק בטעינה ראשונה
            {
                BindTemplates(); // טעינת תבניות
                BindLocations(); // טעינת מיקומים
                string id = Request.QueryString["id"]; // קריאת פרמטר מזהה מה-QueryString
                if (!string.IsNullOrEmpty(id)) // אם במצב עריכה
                {
                    hfId.Value = id; // שמירת מזהה בשדה מוסתר
                    LoadEntity(new Guid(id)); // טעינת הנתונים למסך
                }
                else // מצב הוספה
                {
                    chkIsActive.Checked = true; // ברירת מחדל – פעיל
                    txtDate.Text = DateTime.Today.ToString("dd/MM/yyyy"); // ברירת מחדל – היום
                }
            }
        }

        private void BindTemplates() // קשירת רשימת התבניות
        {
            DataTable dt = _tplBl.GetList(); // שליפת תבניות קיימות
            ddlTemplate.DataSource = dt; // הצבת מקור נתונים
            ddlTemplate.DataTextField = "Name"; // שדה להציג
            ddlTemplate.DataValueField = "Id"; // שדה ערך (GUID)
            ddlTemplate.DataBind(); // קשירה
            ddlTemplate.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- בחר תבנית --", "")); // שורת בחירה
        }

        private void BindLocations() // קשירת רשימת מיקומים
        {
            // אם יש לך כבר LocationBL – החלף לזה. כאן שליפה ישירה פשוטה.
            string conn = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור
            string sql = "SELECT Id, Name FROM dbo.Locations ORDER BY Name"; // שאילתת שליפה
            var dt = new DataTable(); // טבלה ריקה
            using (var con = new SqlConnection(conn)) // חיבור
            using (var da = new SqlDataAdapter(sql, con)) // מתאם
            {
                da.Fill(dt); // מילוי
            }
            ddlLocation.DataSource = dt; // מקור נתונים
            ddlLocation.DataTextField = "Name"; // שם להצגה
            ddlLocation.DataValueField = "Id"; // ערך GUID
            ddlLocation.DataBind(); // קשירה
            ddlLocation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- ללא מיקום --", "")); // אופציה ריקה
        }

        private void LoadEntity(Guid id) // טעינת ישות למסך
        {
            var dt = _bl.GetById(id); // שליפת רשומה
            if (dt.Rows.Count == 0) // אם לא נמצא
                return; // יציאה שקטה

            var dr = dt.Rows[0]; // שורת נתונים
            ddlTemplate.SelectedValue = dr["TemplateId"].ToString(); // בחירת תבנית
            txtDate.Text = Convert.ToDateTime(dr["ShiftDate"]).ToString("dd/MM/yyyy"); // מילוי תאריך
            var loc = dr["LocationId"] == DBNull.Value ? "" : dr["LocationId"].ToString(); // בדיקת מיקום
            if (!string.IsNullOrEmpty(loc)) // אם יש ערך
            {
                var item = ddlLocation.Items.FindByValue(loc); // חיפוש ברשימה
                if (item != null) ddlLocation.SelectedValue = loc; // בחירה אם קיים
            }
            txtNotes.Text = dr["Notes"] == DBNull.Value ? "" : dr["Notes"].ToString(); // מילוי הערות
            chkIsActive.Checked = Convert.ToBoolean(dr["IsActive"]); // מילוי סטטוס
        }

        protected void btnSave_Click(object sender, EventArgs e) // אירוע שמירה
        {
            // ולידציה בסיסית
            if (string.IsNullOrEmpty(ddlTemplate.SelectedValue)) // תבנית חובה
            {
                // אפשר להציג הודעת שגיאה ב-Label אם תרצה; כאן נזרוק חריגה עדינה
                throw new ApplicationException("יש לבחור תבנית משמרת."); // שגיאת ולידציה
            }

            DateTime d; // משתנה תאריך
            if (!DateTime.TryParseExact(txtDate.Text.Trim(), "dd/MM/yyyy", new CultureInfo("he-IL"), DateTimeStyles.None, out d)) // המרת תאריך
            {
                throw new ApplicationException("תאריך לא תקין. פורמט נדרש: dd/MM/yyyy"); // הודעת שגיאה
            }

            var entity = new Shift // יצירת אובייקט משמרת
            {
                Id = string.IsNullOrEmpty(hfId.Value) ? Guid.NewGuid() : new Guid(hfId.Value), // מזהה חדש/קיים
                TemplateId = new Guid(ddlTemplate.SelectedValue), // מזהה תבנית
                ShiftDate = d.Date, // תאריך בלבד
                LocationId = string.IsNullOrEmpty(ddlLocation.SelectedValue) ? (Guid?)null : new Guid(ddlLocation.SelectedValue), // מיקום אופציונלי
                Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(), // הערות
                IsActive = chkIsActive.Checked // סטטוס פעיל
            };

            bool isNew = string.IsNullOrEmpty(hfId.Value); // בדיקה אם הוספה

            if (isNew) // אם הוספה
                _bl.Insert(entity); // הוספת רשומה
            else // אחרת – עדכון
                _bl.Update(entity); // עדכון רשומה

            Response.Redirect("~/AdminManage/Pages/Shifts.aspx"); // חזרה לרשימה לאחר שמירה
        }
    }
}
