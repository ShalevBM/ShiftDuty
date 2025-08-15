using System; // טיפוסים בסיסיים
using System.Web; // HttpContext, Session, Response
using System.Web.UI; // Page, MasterPage

namespace ShiftDuty.Web.Security // מרחב שמות לוגי לאבטחה
{
    public static class Auth // מחלקת עזר סטטית
    {
        // ===== גרסאות לדפי תוכן (Page) =====

        public static void RequireLogin(Page page) // חובת התחברות לכל משתמש
        {
            if (page == null) return; // הגנה מאפס
            if (page.Session["UserId"] == null) // אם אין סשן פעיל
                page.Response.Redirect("~/Login.aspx"); // מעבר ללוגין
        }

        public static void RequireAdmin(Page page)
        {
            RequireLogin(page);

            bool isAdmin = page.Session["IsAdmin"] != null && Convert.ToBoolean(page.Session["IsAdmin"]);
            if (!isAdmin)
            {
                page.Response.Redirect("~/AccessDenied.aspx");
            }
        }


        // ===== גרסאות למאסטר (MasterPage) – מפנות לגרסאות של Page =====

        public static void RequireLogin(MasterPage master) // חובת התחברות כאשר קוראים מתוך מאסטר
        {
            if (master == null || master.Page == null) return; // הגנה מאפס
            RequireLogin(master.Page); // ניתוב לגרסת Page
        }

        public static void RequireAdmin(MasterPage master) // חובת מנהל כאשר קוראים מתוך מאסטר
        {
            if (master == null || master.Page == null) return; // הגנה מאפס
            RequireAdmin(master.Page); // ניתוב לגרסת Page
        }
    }
}
