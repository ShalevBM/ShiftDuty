using System; // טיפוסים בסיסיים (Guid, DateTime)
using System.Collections.Generic; // רשימות להחזרת אוספים
using System.Configuration; // קריאת מחרוזת חיבור מה-Web.config
using System.Data; // DataTable/DbType
using System.Data.SqlClient; // עבודה מול SQL Server
using System.Linq; // עיבוד תוצאות (במקרה הצורך)
using System.Net; // קודי סטטוס
using System.Web.Http; // בסיס לבקרי Web API
using ShiftDuty.Api.Infrastructure; // ApiKeyAttribute, JsonExceptionFilter
using System.ComponentModel.DataAnnotations; // ולידציה של DTO

namespace ShiftDuty.Api.Controllers // מרחב שמות הבקרים בפרויקט ה‑API
{
    [ApiKey] // בדיקת X-Api-Key בכותרות
    [JsonExceptionFilter] // לכידה והחזרה אחידה של שגיאות כ‑JSON
    [RoutePrefix("api/assignments")] // בסיס נתיב לכל פעולות השיבוצים
    public class AssignmentsController : ApiController // בקר Web API
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // חיבור ל‑DB

        // DTO להצגה/שליפה מפורטת (מתוך view או join)
        public class AssignmentViewDto // ייצוג לקריאה
        {
            public Guid Id { get; set; } // מזהה שיבוץ
            public Guid ShiftId { get; set; } // מזהה משמרת
            public Guid EmployeeId { get; set; } // מזהה עובד
            public string EmployeeName { get; set; } // שם עובד (מה‑Employees)
            public DateTime ShiftDate { get; set; } // תאריך המשמרת
            public string TemplateName { get; set; } // שם תבנית המשמרת (אם קיים)
            public TimeSpan? StartTime { get; set; } // שעת התחלה (אם קיימת במשמרת)
            public TimeSpan? EndTime { get; set; } // שעת סיום (אם קיימת במשמרת)
            public bool IsActive { get; set; } // דגל פעיל
            public string Notes { get; set; } // הערות
        }

        // DTO לבקשות יצירה/עדכון
        public class AssignmentUpsertDto // נתוני כניסה ל‑POST/PUT
        {
            [Required] public Guid ShiftId { get; set; } // מזהה משמרת – חובה
            [Required] public Guid EmployeeId { get; set; } // מזהה עובד – חובה
            [StringLength(400)] public string Notes { get; set; } // הערות (רשות)
        }

        // GET /api/assignments?from=YYYY-MM-DD&to=YYYY-MM-DD&employeeId=&shiftId=&page=1&pageSize=20
        [HttpGet, Route("")]
        public IHttpActionResult GetList(
            string from = null, // סינון מתאריך (רשות)
            string to = null,   // סינון עד תאריך (רשות)
            Guid? employeeId = null, // סינון לפי עובד (רשות)
            Guid? shiftId = null,    // סינון לפי משמרת (רשות)
            int page = 1, int pageSize = 20) // עימוד ברירת מחדל
        {
            // המרת תאריכים לחוצץ (null אם אין/לא תקין)
            DateTime? dFrom = null; // תאריך התחלה
            DateTime? dTo = null;   // תאריך סיום

            DateTime tmpFrom, tmpTo; // נכריז מחוץ ל-if כדי שיהיו בטווח

            if (!string.IsNullOrWhiteSpace(from) && DateTime.TryParse(from, out tmpFrom))
            {
                dFrom = tmpFrom.Date; // אם הומר בהצלחה – נשמור
            }

            if (!string.IsNullOrWhiteSpace(to) && DateTime.TryParse(to, out tmpTo))
            {
                dTo = tmpTo.Date; // אם הומר בהצלחה – נשמור
            }

            using (var conn = new SqlConnection(_connStr)) // פתיחת חיבור
            using (var cmd = new SqlCommand(@"
                /* נשתמש ב-view אם קיים; אחרת נבצע join ידני */
                IF OBJECT_ID('dbo.v_AssignmentsDetailed') IS NOT NULL
                BEGIN
                    SELECT *
                    FROM dbo.v_AssignmentsDetailed
                    WHERE (@EmpId IS NULL OR EmployeeId = @EmpId)
                      AND (@ShiftId IS NULL OR ShiftId = @ShiftId)
                      AND (@From IS NULL OR ShiftDate >= @From)
                      AND (@To   IS NULL OR ShiftDate <= @To)
                    ORDER BY ShiftDate DESC
                    OFFSET (@Skip) ROWS FETCH NEXT @Take ROWS ONLY;
                END
                ELSE
                BEGIN
                    SELECT a.Id,
                           a.ShiftId,
                           a.EmployeeId,
                           e.FullName AS EmployeeName,
                           s.ShiftDate,
                           st.Name AS TemplateName,
                           s.StartTime,
                           s.EndTime,
                           a.IsActive,
                           a.Notes
                    FROM dbo.ShiftAssignments a
                    INNER JOIN dbo.Employees e ON e.Id = a.EmployeeId
                    INNER JOIN dbo.Shifts s ON s.Id = a.ShiftId
                    LEFT JOIN dbo.ShiftTemplates st ON st.Id = s.TemplateId
                    WHERE a.IsActive = 1
                      AND (@EmpId IS NULL OR a.EmployeeId = @EmpId)
                      AND (@ShiftId IS NULL OR a.ShiftId = @ShiftId)
                      AND (@From IS NULL OR s.ShiftDate >= @From)
                      AND (@To   IS NULL OR s.ShiftDate <= @To)
                    ORDER BY s.ShiftDate DESC
                    OFFSET (@Skip) ROWS FETCH NEXT @Take ROWS ONLY;
                END
            ", conn))
            {
                cmd.Parameters.AddWithValue("@EmpId", (object)employeeId ?? DBNull.Value); // פרמטר עובד
                cmd.Parameters.AddWithValue("@ShiftId", (object)shiftId ?? DBNull.Value); // פרמטר משמרת
                cmd.Parameters.AddWithValue("@From", (object)dFrom ?? DBNull.Value); // פרמטר מתאריך
                cmd.Parameters.AddWithValue("@To", (object)dTo ?? DBNull.Value); // פרמטר עד תאריך
                cmd.Parameters.AddWithValue("@Skip", (page - 1) * pageSize); // עימוד: דילוג
                cmd.Parameters.AddWithValue("@Take", pageSize); // עימוד: כמות

                conn.Open(); // פתיחת חיבור
                using (var rdr = cmd.ExecuteReader()) // קריאת תוצאות
                {
                    var list = new List<AssignmentViewDto>(); // רשימת תוצאות
                    while (rdr.Read()) // מעבר על כל שורה
                    {
                        // קריאת שדות בצורה בטוחה (כולל NULL)
                        var dto = new AssignmentViewDto
                        {
                            Id = rdr.GetGuid(rdr.GetOrdinal("Id")), // Id
                            ShiftId = rdr.GetGuid(rdr.GetOrdinal("ShiftId")), // ShiftId
                            EmployeeId = rdr.GetGuid(rdr.GetOrdinal("EmployeeId")), // EmployeeId
                            EmployeeName = rdr["EmployeeName"] as string, // שם עובד (עשוי להיות null אם ה-view שונה)
                            ShiftDate = rdr["ShiftDate"] is DateTime dt ? dt : DateTime.MinValue, // תאריך משמרת
                            TemplateName = rdr["TemplateName"] as string, // שם תבנית
                            StartTime = rdr["StartTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)rdr["StartTime"], // התחלה
                            EndTime = rdr["EndTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)rdr["EndTime"], // סיום
                            IsActive = rdr["IsActive"] is bool b ? b : true, // פעיל
                            Notes = rdr["Notes"] as string // הערות
                        };
                        list.Add(dto); // הוספה לרשימה
                    }
                    return Ok(list); // החזרת הרשימה
                }
            }
        }

        // GET /api/assignments/{id}
        [HttpGet, Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id) // שליפה בודדת לפי מזהה
        {
            using (var conn = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(@"
                IF OBJECT_ID('dbo.v_AssignmentsDetailed') IS NOT NULL
                BEGIN
                    SELECT TOP 1 * FROM dbo.v_AssignmentsDetailed WHERE Id = @Id;
                END
                ELSE
                BEGIN
                    SELECT TOP 1 a.Id,
                           a.ShiftId,
                           a.EmployeeId,
                           e.FullName AS EmployeeName,
                           s.ShiftDate,
                           st.Name AS TemplateName,
                           s.StartTime,
                           s.EndTime,
                           a.IsActive,
                           a.Notes
                    FROM dbo.ShiftAssignments a
                    INNER JOIN dbo.Employees e ON e.Id = a.EmployeeId
                    INNER JOIN dbo.Shifts s ON s.Id = a.ShiftId
                    LEFT JOIN dbo.ShiftTemplates st ON st.Id = s.TemplateId
                    WHERE a.Id = @Id;
                END
            ", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id); // פרמטר מזהה

                conn.Open(); // פתיחת חיבור
                using (var rdr = cmd.ExecuteReader()) // הפעלת שאילתה
                {
                    if (!rdr.Read()) return NotFound(); // אם אין שורה – 404

                    var dto = new AssignmentViewDto // בניית DTO מהתוצאות
                    {
                        Id = rdr.GetGuid(rdr.GetOrdinal("Id")), // Id
                        ShiftId = rdr.GetGuid(rdr.GetOrdinal("ShiftId")), // ShiftId
                        EmployeeId = rdr.GetGuid(rdr.GetOrdinal("EmployeeId")), // EmployeeId
                        EmployeeName = rdr["EmployeeName"] as string, // שם עובד
                        ShiftDate = rdr["ShiftDate"] is DateTime dt ? dt : DateTime.MinValue, // תאריך
                        TemplateName = rdr["TemplateName"] as string, // שם תבנית
                        StartTime = rdr["StartTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)rdr["StartTime"], // התחלה
                        EndTime = rdr["EndTime"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)rdr["EndTime"], // סיום
                        IsActive = rdr["IsActive"] is bool b ? b : true, // פעיל
                        Notes = rdr["Notes"] as string // הערות
                    };
                    return Ok(dto); // החזרה ללקוח
                }
            }
        }

        // POST /api/assignments  (שיבוץ עובד למשמרת)
        [HttpPost, Route("")]
        public IHttpActionResult Assign(AssignmentUpsertDto dto) // יצירת שיבוץ
        {
            if (!ModelState.IsValid) return BadRequest(ModelState); // בדיקת ולידציה בסיסית

            using (var conn = new SqlConnection(_connStr)) // חיבור ל‑DB
            using (var cmd = new SqlCommand(@"
                /* בדיקות קיום בסיסיות */
                IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE Id = @EmployeeId AND IsActive = 1)
                    THROW 51000, 'Employee not found or inactive', 1;

                IF NOT EXISTS (SELECT 1 FROM dbo.Shifts WHERE Id = @ShiftId AND IsActive = 1)
                    THROW 51001, 'Shift not found or inactive', 1;

                /* מניעת כפילות שיבוץ פעיל לאותה משמרת+עובד */
                IF EXISTS (SELECT 1 FROM dbo.ShiftAssignments WHERE ShiftId = @ShiftId AND EmployeeId = @EmployeeId AND IsActive = 1)
                    THROW 51002, 'Assignment already exists', 1;

                /* יצירה */
                INSERT INTO dbo.ShiftAssignments (Id, ShiftId, EmployeeId, IsActive, Notes)
                VALUES (@Id, @ShiftId, @EmployeeId, 1, @Notes);
            ", conn))
            {
                var newId = Guid.NewGuid(); // מזהה חדש לשיבוץ
                cmd.Parameters.AddWithValue("@Id", newId); // פרמטר Id
                cmd.Parameters.AddWithValue("@ShiftId", dto.ShiftId); // פרמטר משמרת
                cmd.Parameters.AddWithValue("@EmployeeId", dto.EmployeeId); // פרמטר עובד
                cmd.Parameters.AddWithValue("@Notes", (object)dto.Notes ?? DBNull.Value); // פרמטר הערות

                conn.Open(); // פתיחת חיבור
                cmd.ExecuteNonQuery(); // הרצת פקודה
                return Created($"api/assignments/{newId}", new { Id = newId }); // החזרת 201 עם המזהה
            }
        }

        // PUT /api/assignments/{id}  (עדכון הערות בלבד ברירת מחדל; אפשר להרחיב לפי צורך)
        [HttpPut, Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, AssignmentUpsertDto dto) // עדכון שיבוץ
        {
            if (!ModelState.IsValid) return BadRequest(ModelState); // בדיקת ולידציה

            using (var conn = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.ShiftAssignments WHERE Id = @Id)
                    THROW 51003, 'Assignment not found', 1;

                UPDATE dbo.ShiftAssignments
                   SET Notes = @Notes
                 WHERE Id = @Id;
            ", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id); // מזהה לעדכון
                cmd.Parameters.AddWithValue("@Notes", (object)dto.Notes ?? DBNull.Value); // עדכון הערות

                conn.Open(); // פתיחת חיבור
                cmd.ExecuteNonQuery(); // ביצוע
                return StatusCode(HttpStatusCode.NoContent); // 204 ללא גוף
            }
        }

        // DELETE /api/assignments/{id}  (מחיקה לוגית)
        [HttpDelete, Route("{id:guid}")]
        public IHttpActionResult Unassign(Guid id) // ביטול שיבוץ (IsActive = 0)
        {
            using (var conn = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(@"
                UPDATE dbo.ShiftAssignments
                   SET IsActive = 0
                 WHERE Id = @Id;
            ", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id); // מזהה למחיקה לוגית

                conn.Open(); // פתיחת חיבור
                int rows = cmd.ExecuteNonQuery(); // מספר שורות שהושפעו
                if (rows == 0) return NotFound(); // אם לא נמצאה שורה – 404
                return StatusCode(HttpStatusCode.NoContent); // הצלחה 204
            }
        }
    }
}
