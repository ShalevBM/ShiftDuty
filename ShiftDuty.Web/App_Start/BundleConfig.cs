using System; // טיפוסים בסיסיים
using System.Collections.Generic; // אוספים (לשמירת תאימות תבניתית)
using System.Linq; // LINQ (לא חובה כאן)
using System.Web; // מחלקות Web בסיסיות
using System.Web.Optimization; // ✅ Bundling/Minification
using System.Web.UI; // ScriptManager להגדרת jQuery

namespace ShiftDuty.Web // מרחב שמות של פרויקט ה‑WebForms
{
    public class BundleConfig // מחלקה שמרכזת רישום Bundles
    {
        // For more information on Bundling, visit https://go.microsoft.com/fwlink/?LinkID=303951
        public static void RegisterBundles(BundleCollection bundles) // מתודה שרצים באתחול
        {
            RegisterJQueryScriptManager(); // ✅ רושם מיפוי ל‑jQuery עבור ScriptManager

            // ✅ חבילת CSS בשם הווירטואלי ~/Content/css (זה מה שה‑Site.Master טוען)
            bundles.Add( // מוסיפים חבילת סגנונות
                new StyleBundle("~/Content/css") // שם החבילה כפי שמופיע ב‑<webopt:BundleReference path="~/Content/css" />
                    .Include( // קבצי ה‑CSS בפועל (עדכן לשמות שקיימים אצלך)
                        "~/Content/bootstrap.css", // אם יש Bootstrap – השאר; אם אין, מחק שורה זו
                        "~/Content/site.css"       // קובץ הסגנונות הראשי שלך
                    )
            );

            // ✅ חבילות JS הקיימות (השארתי כפי שנתת)
            bundles.Add(new ScriptBundle("~/bundles/WebFormsJs").Include(
                "~/Scripts/WebForms/WebForms.js",
                "~/Scripts/WebForms/WebUIValidation.js",
                "~/Scripts/WebForms/MenuStandards.js",
                "~/Scripts/WebForms/Focus.js",
                "~/Scripts/WebForms/GridView.js",
                "~/Scripts/WebForms/DetailsView.js",
                "~/Scripts/WebForms/TreeView.js",
                "~/Scripts/WebForms/WebParts.js"));

            // ✅ סדר חשוב – קבצי MsAjax
            bundles.Add(new ScriptBundle("~/bundles/MsAjaxJs").Include(
                "~/Scripts/WebForms/MsAjax/MicrosoftAjax.js",
                "~/Scripts/WebForms/MsAjax/MicrosoftAjaxApplicationServices.js",
                "~/Scripts/WebForms/MsAjax/MicrosoftAjaxTimer.js",
                "~/Scripts/WebForms/MsAjax/MicrosoftAjaxWebForms.js"));

            // ✅ Modernizr לפיתוח
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                "~/Scripts/modernizr-*"));
        }

        public static void RegisterJQueryScriptManager() // מיפוי jQuery ל‑ScriptManager
        {
            ScriptManager.ScriptResourceMapping.AddDefinition("jquery", // שם המזהה
                new ScriptResourceDefinition
                {
                    Path = "~/scripts/jquery-3.7.0.min.js", // נתיב לקובץ מכווץ מקומי
                    DebugPath = "~/scripts/jquery-3.7.0.js", // נתיב לקובץ Debug מקומי
                    CdnPath = "http://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.7.0.min.js", // CDN מהיר
                    CdnDebugPath = "http://ajax.aspnetcdn.com/ajax/jQuery/jquery-3.7.0.js" // CDN לגרסת Debug
                });
        }
    }
}
