using ShiftDuty.Web.BLL; // שכבת BLL
using System; // טיפוסים ואירועים
using System.Data; // DataTable
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // חייב להתאים ל-Inherits
{
    public partial class Shifts : System.Web.UI.Page // מחלקת דף הרשימה
    {
        private readonly ShiftBL _bl = new ShiftBL(); // מופע BLL לרשימה

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת הדף
        {
            Auth.RequireLogin(this); // ✅ רק מחובר – עובד/מנהל
            if (!IsPostBack) // ריצה רק בטעינה הראשונה
            {
                BindGrid(); // קישור נתונים לגריד
            }
        }



        private void BindGrid() // שיטת קישור נתונים
        {
            DataTable dt = _bl.GetList(); // שליפה מה-BLL
            gvShifts.DataSource = dt; // הצבת מקור נתונים
            gvShifts.DataBind(); // קשירה
        }

        protected void gvShifts_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e) // טיפול בפקודות שורה
        {
            if (e.CommandName == "Del") // אם לחצו מחיקה
            {
                Guid id; // משתנה למזהה
                if (Guid.TryParse(e.CommandArgument.ToString(), out id)) // המרת המחרוזת ל-GUID
                {
                    _bl.Delete(id); // מחיקה בפועל
                    BindGrid(); // רענון הטבלה אחרי מחיקה
                }
            }
        }
    }
}
