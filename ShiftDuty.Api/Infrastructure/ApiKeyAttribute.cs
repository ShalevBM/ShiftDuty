using System.Configuration; // appSettings
using System.Linq; // FirstOrDefault
using System.Net; // קודי סטטוס
using System.Net.Http; // תגובה
using System.Web.Http; // AuthorizeAttribute
using System.Web.Http.Controllers; // ActionContext

namespace ShiftDuty.Api.Infrastructure // מרחב עזר
{
    public class ApiKeyAttribute : AuthorizeAttribute // תכונת הרשאה מותאמת
    {
        protected override bool IsAuthorized(HttpActionContext actionContext) // האם הבקשה מורשית
        {
            var hasHeader = actionContext.Request.Headers.TryGetValues("X-Api-Key", out var values); // ניסיון לקרוא כותרת
            var provided = hasHeader ? values.FirstOrDefault() : null; // הערך שסופק
            var expected = ConfigurationManager.AppSettings["ApiKey"]; // הערך הצפוי מהקובץ config
            var ok = !string.IsNullOrWhiteSpace(provided) && provided == expected; // בדיקת זהות
            return ok; // החזרת תוצאת הבדיקה
        } // סוף IsAuthorized

        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext) // טיפול כשאין הרשאה
        {
            var body = new { error = true, message = "Unauthorized", code = "Unauthorized" }; // גוף JSON לשגיאה
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, body); // החזרת 401
        } // סוף HandleUnauthorizedRequest
    } // סוף ApiKeyAttribute
} // סוף namespace
