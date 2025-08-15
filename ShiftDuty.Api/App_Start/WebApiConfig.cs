using System.Web.Http; // שימוש ב-Web API
using System.Web.Http.Cors; // תמיכה ב-CORS

namespace ShiftDuty.Api // מרחב שמות של פרויקט ה-API
{
    public static class WebApiConfig // מחלקת קונפיגורציה ל-Web API
    {
        public static void Register(HttpConfiguration config) // נקודת רישום שמופעלת בעליית האפליקציה
        {
            var cors = new EnableCorsAttribute("*", "*", "*"); // מתיר כל מקור/כותרת/שיטה (פשוט להגשה)
            config.EnableCors(cors); // הפעלת CORS גלובלית

            config.MapHttpAttributeRoutes(); // הפעלת Attribute Routing

            config.Routes.MapHttpRoute( // רישום ראוט ברירת מחדל
                name: "DefaultApi", // שם הראוט
                routeTemplate: "api/{controller}/{id}", // תבנית נתיב
                defaults: new { id = RouteParameter.Optional } // id אופציונלי
            ); // סוף MapHttpRoute
        } // סוף Register
    } // סוף WebApiConfig
} // סוף namespace
