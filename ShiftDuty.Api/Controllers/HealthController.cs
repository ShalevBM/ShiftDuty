using System.Web.Http; // בסיס לבקרים
using ShiftDuty.Api.Infrastructure; // שימוש ב-[ApiKey]

namespace ShiftDuty.Api.Controllers // מרחב הבקרים
{
    [RoutePrefix("api/health")] // בסיס הנתיב לכל הפעולות בבקר זה
    public class HealthController : ApiController // בקר בריאות
    {
        [HttpGet] // שיטת GET
        [Route("")] // GET /api/health
        public IHttpActionResult Ping() // פעולה שמחזירה OK פשוט
        {
            return Ok(new { ok = true, service = "ShiftDuty.Api", status = "alive" }); // JSON בסיסי
        } // סוף Ping

        [HttpGet] // שיטת GET
        [ApiKey] // דרישת מפתח API
        [Route("secure")] // GET /api/health/secure
        public IHttpActionResult SecurePing() // פעולה מאובטחת לבדיקה
        {
            return Ok(new { ok = true, secure = true }); // החזרה אם הכותרת תקינה
        } // סוף SecurePing
    } // סוף HealthController
} // סוף namespace
