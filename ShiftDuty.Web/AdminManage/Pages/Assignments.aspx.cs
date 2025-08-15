using ShiftDuty.Web.BLL; // שכבת BLL
using System; // שימוש באירועים
using System.Data; // DataTable לרשימה
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // חייב להתאים ל-Inherits
{
    public partial class Assignments : System.Web.UI.Page // דף רשימת שיבוצים
    {
        private readonly ShiftAssignmentBL _bl = new ShiftAssignmentBL(); // BLL לשיבוצים

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינה
        {
            Auth.RequireLogin(this); 

            if (!IsPostBack) // רק בטעינה ראשונה
            {
                BindGrid(); // טעינה לגריד
            }
        }


        private void BindGrid() // קשירה לגריד
        {
            DataTable dt = _bl.GetList(); // שליפה
            gvAssign.DataSource = dt; // מקור נתונים
            gvAssign.DataBind(); // קשירה
        }

        protected void gvAssign_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e) // אירוע פקודות
        {
            if (e.CommandName == "Del") // מחיקה
            {
                Guid id; // מזהה
                if (Guid.TryParse(e.CommandArgument.ToString(), out id)) // המרה
                {
                    _bl.Delete(id); // מחיקה
                    BindGrid(); // רענון
                }
            }
        }
    }
}
