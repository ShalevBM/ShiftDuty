using System; // טיפוסים בסיסיים
using System.Web.Http; // GlobalConfiguration
using ShiftDuty.Api.Infrastructure; // JsonExceptionFilter
using System.Net; // ServicePointManager + SecurityProtocolType

namespace ShiftDuty.Api // מרחב שמות האפליקציה
{
    public class WebApiApplication : System.Web.HttpApplication // מחלקת היישום
    {
        protected void Application_Start() // אירוע עליית האפליקציה
        {
            // הבטחת שימוש ב‑TLS 1.2 לקריאות HTTP חיצוניות (Nager.Date דורש זאת)
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12; // הפעלת TLS 1.2

            GlobalConfiguration.Configure(WebApiConfig.Register); // רישום ראוטים + CORS אם יש
            GlobalConfiguration.Configuration.Filters.Add(new JsonExceptionFilter()); // החזרת שגיאות בפורמט JSON אחיד
        } // סוף Application_Start
    } // סוף WebApiApplication
} // סוף namespace
