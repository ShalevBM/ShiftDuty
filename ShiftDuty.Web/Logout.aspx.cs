using System; // טיפוסים בסיסיים

namespace ShiftDuty.Web // מרחב שמות (התאם ל-Inherits)
{
    public partial class Logout : System.Web.UI.Page // דף התנתקות
    {
        protected void Page_Load(object sender, EventArgs e) // טעינת הדף
        {
            Session.Clear(); // ניקוי כל הערכים מה-Session
            Session.Abandon(); // ניתוק ה-Session
            Response.Redirect("~/Login.aspx"); // חזרה למסך התחברות
        }
    }
}
