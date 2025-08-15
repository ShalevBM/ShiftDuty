using System.Net; // קודי סטטוס HTTP
using System.Net.Http; // יצירת תגובת HTTP
using System.Web.Http.Filters; // בסיס לפילטר חריגות

namespace ShiftDuty.Api.Infrastructure // מרחב עזר
{
    public class JsonExceptionFilter : ExceptionFilterAttribute // פילטר שמחזיר JSON במקום שגיאת שרת גנרית
    {
        public override void OnException(HttpActionExecutedContext ctx) // נקרא על כל חריגה לא מטופלת
        {
            var body = new // אובייקט תשובת שגיאה עקבית
            {
                error = true, // דגל שגיאה
                message = ctx.Exception.Message, // הודעת שגיאה לתצוגה
                code = "ServerError" // קוד לוגי פנימי
            }; // סוף יצירת אובייקט

            ctx.Response = ctx.Request.CreateResponse(HttpStatusCode.InternalServerError, body); // החזרת 500 כ-JSON
        } // סוף OnException
    } // סוף JsonExceptionFilter
} // סוף namespace
