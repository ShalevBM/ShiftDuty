using System; // טיפוסים בסיסיים ואירועי דף
using System.Diagnostics; // לוג ל-Output window לצורכי אבחון
using ShiftDuty.Web.DAL; // שימוש ב-DAL (AuthDAL) לשליפת משתמש
using ShiftDuty.Web.Models; // שימוש במודל UserModel

namespace ShiftDuty.Web // מרחב שמות (חייב להתאים ל-Inherits שב-Login.aspx)
{
    public partial class Login : System.Web.UI.Page // מחלקת הדף Login
    {
        private readonly AuthDAL _dal = new AuthDAL(); // יצירת מופע DAL לאימות

        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת הדף
        {
            if (!IsPostBack) // ריצה רק בטעינה ראשונה (לא בפוסטבק)
            {
                Session.Clear(); // ניקוי Session קודם (מונע שאריות ממשתמש קודם)
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e) // אירוע לחיצה על כפתור "כניסה"
        {
            // --- קריאת קלט מהטופס ---
            string user = (txtUser.Text ?? string.Empty).Trim().ToLowerInvariant(); // שם משתמש מנורמל לרישיות אחידה
            string pass = (txtPass.Text ?? string.Empty).Trim(); // סיסמה ללא רווחים בקצוות

            // --- ולידציה בסיסית ---
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass)) // אם חסר אחד מהשדות
            {
                lblMsg.Text = "נא למלא שם משתמש וסיסמה."; // הודעה למשתמש
                return; // עצירה
            }

            try // מעטפת שגיאות כדי לא להפיל את הדף במקרה של חריגה
            {
                // --- שליפת המשתמש הפעיל לפי שם משתמש ---
                var u = _dal.GetActiveUserByUserName(user); // פנייה ל-DAL לקבלת משתמש פעיל
                if (u == null) // אם לא נמצא משתמש
                {
                    lblMsg.Text = "שם משתמש או סיסמה שגויים."; // הודעה ניטרלית (לא חושפים אם המשתמש קיים)
                    return; // עצירה
                }

                // --- בדיקת סיסמה מול ההאש השמור ---
                bool ok = AuthUtils.VerifyPassword(pass, u.PasswordHash); // אימות סיסמה מול האש
                if (!ok) // אם הסיסמה לא תואמת
                {
                    lblMsg.Text = "שם משתמש או סיסמה שגויים."; // הודעה ניטרלית
                    return; // עצירה
                }

                // --- שמירה ל-Session לשימוש באתר ---
                Session["UserId"] = u.Id; // מזהה משתמש (GUID/מחרוזת)
                Session["DisplayName"] = (u.DisplayName ?? string.Empty).Trim(); // שם לתצוגה
                Session["IsAdmin"] = u.IsAdmin; // האם מנהל (בוליאני)

                // --- ניתוב לפי תפקיד ---
                if (u.IsAdmin) // אם המשתמש מנהל
                {
                    string target = ResolveClientUrl("~/AdminManage/Pages/Dashboard.aspx"); // יעד
                    System.Diagnostics.Debug.WriteLine(">>> Redirect target = " + target);   // לוג ל-Output
                    bool exists = System.IO.File.Exists(Server.MapPath(target));             // האם הקובץ קיים פיזית
                    System.Diagnostics.Debug.WriteLine(">>> File exists? " + exists);
                    lblMsg.Text = "Login OK – redirecting to Admin Dashboard..."; // הודעה קצרה על המסך
                    Debug.WriteLine(">>> btnLogin_Click OK (Admin). Redirecting to ~/AdminManage/Pages/Dashboard.aspx"); // לוג ל-Output
                    Response.Redirect(ResolveClientUrl("~/AdminManage/Pages/Dashboard.aspx"), true); // ✅ הפניה קשיחה
                    return; // (לא יגיע לכאן בפועל)
                }

                // משתמש רגיל (עובד)
                lblMsg.Text = "Login OK – redirecting to Dashboard..."; // הודעה קצרה על המסך
                Debug.WriteLine(">>> btnLogin_Click OK (Worker). Redirecting to ~/AdminManage/Pages/Dashboard.aspx"); // לוג ל-Output
                Response.Redirect(ResolveClientUrl("~/AdminManage/Pages/Dashboard.aspx"), true); // ✅ אותה הפניה גם לעובד כרגע
                return; // (לא יגיע לכאן בפועל)
            }
            catch (Exception) // במקרה של שגיאה בלתי צפויה
            {
                lblMsg.Text = "אירעה שגיאה בהתחברות. נסה שוב."; // הודעה כללית למשתמש
                // טיפ: אפשר להוסיף כאן לוג ל-AuditLogs/EventLog לפי הצורך
            }
        }
    }
}
