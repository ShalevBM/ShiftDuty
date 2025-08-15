using System; // שימוש בטיפוסים בסיסיים
using System.Collections.Generic; // (לא חובה כרגע) אוספים – להשארת תאימות לקוד עתידי
using System.Linq; // (לא חובה כרגע) הרחבות LINQ – להשארה למקרה שימוש עתידי
using System.Web; // אובייקטים גלובליים של ASP.NET (Session, Request, Response)
using System.Web.UI; // בסיס לדפי ומאסטרים (Page, MasterPage)
using System.Web.UI.WebControls; // בקרי WebForms (למקרה שנשתמש בבקרי שרת נוספים)
using ShiftDuty.Web.Security; // ✅ בדיקות גישה (RequireLogin/RequireAdmin)

namespace ShiftDuty.Web.AdminManage // חייב להתאים ל-Inherits המוגדר ב-AdminMaster.Master
{
    public partial class AdminMaster : MasterPage // המחלקה של המאסטר, יורשת MasterPage
    {
        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת המאסטר
        {
            Auth.RequireLogin(this); // ✅ חובת התחברות לכל דף שמבוסס על המאסטר

            if (!IsPostBack) // מבצעים לוגיקה רק בטעינה ראשונה (לא בפוסטבק)
            {
                InitializeUi(); // אתחול UI בסיסי (אם ריק כרגע – זה בסדר)

                string displayName = (Session["DisplayName"] as string ?? "אורח").Trim(); // שם תצוגה או "אורח" כברירת מחדל
                bool isAdmin = Session["IsAdmin"] != null && Convert.ToBoolean(Session["IsAdmin"]); // המרת Session לבוליאני
                string roleText = isAdmin ? "Admin" : "Employee"; // טקסט תפקיד לתצוגה

                if (litUserBox != null) // הגנה: וידוא שהבקר קיים בעץ
                {
                    // ⛔ בלי $ ובלי Interpolation — חיבור מחרוזות רגיל:
                    litUserBox.Text = "שלום, " + displayName + " (" + roleText + ")"; // ✅ Literal משתמש ב-Text
                }
            }
        }

        private void InitializeUi() // אתחול תצוגה/מצב דף – שמור לעתיד
        {
            // כאן אפשר להוסיף בעתיד לוגיקה כללית של המאסטר (כמו החלפת Theme, מצבים וכד')
            // כרגע לא נוגעים בכלום כדי לשמור על מינימום שינוי ועל תאימות מלאה.
            // שים לב: ההדגשות בתפריט (active) נקבעות ב‑.master עצמו עם Request.Path.EndsWith(...)
        }

        // פונקציית עזר אופציונלית להדגשת קישור פעיל אם תרצה להעביר את הלוגיקה לקוד‑מאחורי
        // שימוש לדוגמה במאסטר: class='<%: ActiveIf("/Shifts.aspx") %>'
        public string ActiveIf(string fileName) // מחזירה "active" אם ה-URL הנוכחי מסתיים בשם קובץ ספציפי
        {
            if (string.IsNullOrEmpty(fileName)) return string.Empty; // אם לא קיבלנו שם קובץ – לא מחזירים הדגשה
            return Request.Path.EndsWith(fileName, StringComparison.OrdinalIgnoreCase) // בדיקה לא תלויה רישיות
                ? "active" // אם כן – החזר "active" (ל‑CSS)
                : string.Empty; // אחרת – ריק
        }
    }
}
