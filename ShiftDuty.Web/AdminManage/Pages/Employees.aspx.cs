using ShiftDuty.Web.BLL; // שימוש בשכבת BLL
using System; // טיפוסים בסיסיים ואירועי עמוד
using System.Data; // DataTable לקשירה
using ShiftDuty.Web.Security;

namespace ShiftDuty.Web.AdminManage.Pages // מרחב שמות תואם ל-Inherits
{
    public partial class Employees : System.Web.UI.Page // מחלקת הדף יורשת מ-Page
    {
        private readonly EmployeeBL _bl = new EmployeeBL(); // מופע BLL לעובדים

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת הדף
        {
            Auth.RequireAdmin(this);

            if (!IsPostBack) // רץ רק בטעינה ראשונה
            {
                BindGrid(); // קריאה לקשירת נתונים לגריד
            }
        }


        private void BindGrid() // מתודה לקשירת נתונים
        {
            DataTable dt = _bl.ListAll(); // שליפת כל העובדים מה-BLL
            gvEmployees.DataSource = dt; // הצבת מקור הנתונים לגריד
            gvEmployees.DataBind(); // ביצוע הקשירה בפועל
        }

        protected void gvEmployees_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e) // אירוע פקודות מהגריד
        {
            if (e.CommandName == "Del") // בדיקה אם הפקודה היא מחיקה
            {
                Guid id; // משתנה למזהה
                if (Guid.TryParse(Convert.ToString(e.CommandArgument), out id)) // ניסיון המרה של ה-Id
                {
                    _bl.Delete(id, null); // מחיקה דרך ה-BLL (ללא מזהה משתמש)
                    BindGrid(); // רענון הגריד לאחר מחיקה
                }
            }
        }
    }
}
