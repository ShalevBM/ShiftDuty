using System; // שימוש בטיפוסים בסיסיים
using System.Web; // HttpApplication ואירועי יישום
using System.Web.Optimization; // Bundles (כבר קיים אצלך)
using System.Web.Routing; // Routes (כבר קיים אצלך)
using System.Web.Security; // (לא חובה כרגע) תמיכה בטפסי התחברות אם תשתמש
using System.Web.SessionState; // תמיכה ב-Session
using System.Configuration; // שליפת AppSettings מ-web.config

namespace ShiftDuty.Web // מרחב שמות של היישום (חייב להתאים ל-Global.asax)
{
    public class Global : HttpApplication // מחלקת היישום הגלובלי
    {
        void Application_Start(object sender, EventArgs e) // אירוע שמופעל כשהאתר עולה
        {
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes); // רישום ראוטים (כבר היה)
            BundleConfig.RegisterBundles(BundleTable.Bundles); // רישום באנדלים (כבר היה)

            LoadAppCache(); // ✅ טעינת קאש אפליקטיבי (Roles, הגדרות בסיסיות)
        }

        public static void LoadAppCache() // פונקציה סטטית לטעינת נתונים ל-Application
        {
            // --- Roles בסיסיים למערכת (ללא תלות ב-DB) ---
            HttpContext.Current.Application["Roles"] = new[] { "Admin", "Employee" }; // שמירת מערך תפקידים בקאש יישומי

            // --- הגדרות בסיסיות מתוך AppSettings (לא חובה, אבל נוח) ---
            // דוגמה: אם תרצה להציב "DefaultShiftHours" ב-AppSettings ב-web.config, נשלוף אותו כאן לדוגמה.
            var defaultShiftHours = ConfigurationManager.AppSettings["DefaultShiftHours"]; // ניסיון לקרוא ערך ברירת מחדל לשעות משמרת
            HttpContext.Current.Application["DefaultShiftHours"] = string.IsNullOrWhiteSpace(defaultShiftHours) ? "8" : defaultShiftHours; // שמירה בקאש עם דיפולט 8
        }

        public static string GetAppSetting(string key, string @default = null) // עזר לשליפת ערך מ-AppSettings
        {
            if (string.IsNullOrWhiteSpace(key)) return @default; // אם לא הועבר מפתח – החזר דיפולט
            var val = ConfigurationManager.AppSettings[key]; // קריאה מ-web.config
            return string.IsNullOrEmpty(val) ? @default : val; // החזרת ערך או דיפולט
        }
    }
}
