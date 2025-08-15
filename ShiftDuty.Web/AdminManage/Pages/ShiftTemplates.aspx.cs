using ShiftDuty.Web.DAL; // DAL (כולל ShiftTemplateDAL ו-Db)
using System; // אירועי דף
using System.Data; // DataTable
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // חייב להתאים ל-Inherits שב-ASPX
{
    public partial class ShiftTemplates : System.Web.UI.Page // שם המחלקה חייב להתאים לקובץ Designer
    {
        private readonly ShiftTemplateDAL _dal = new ShiftTemplateDAL(); // מופע DAL

        protected void Page_Load(object sender, EventArgs e) // טעינת דף
        {
            Auth.RequireAdmin(this);
            if (!IsPostBack) // רק בטעינה ראשונה
            {
                BindGrid(); // קשירת נתונים לגריד
            }
        }

        private void BindGrid() // מתודת עזר לקשירה
        {
            DataTable dt = _dal.GetAll(); // שליפה מהמסד
            gvTemplates.DataSource = dt; // מקור נתונים לגריד
            gvTemplates.DataBind(); // ביצוע קשירה
        }

        protected void gvTemplates_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e) // אירועים מהגריד
        {
            string idStr = e.CommandArgument as string; // חילוץ ה-ID מהפקודה
            if (string.IsNullOrEmpty(idStr)) // אם אין ערך
                return; // יציאה ללא פעולה

            if (e.CommandName == "editRow") // עריכה
            {
                Response.Redirect("~/AdminManage/Pages/ShiftTemplateAddEdit.aspx?id=" + idStr); // מעבר לדף עריכה
                return; // יציאה
            }

            if (e.CommandName == "deleteRow") // מחיקה
            {
                _dal.Delete(idStr); // מחיקה במסד
                BindGrid(); // רענון הגריד
            }
        }
    }
}
