using System; // טיפוסים בסיסיים (Guid, DateTime, bool)
using System.Configuration; // קריאת ConnectionStrings מ-Web.config
using System.Data; // עבודה עם DataTable/SqlDbType
using System.Data.SqlClient; // ADO.NET לחיבור SQL Server
using System.Linq; // LINQ לעבודה על DataTable
using System.Net; // קודי סטטוס HTTP
using System.Web.Http; // בסיס לבקרי Web API
using ShiftDuty.Api.Infrastructure; // ApiKeyAttribute, JsonExceptionFilter

namespace ShiftDuty.Api.Controllers // מרחב שמות הבקרים בפרויקט ה-API
{
    [ApiKey] // בדיקת מפתח API (Header X-Api-Key)
    [JsonExceptionFilter] // פילטר שגיאות ל-JSON אחיד
    [RoutePrefix("api/shifts")] // בסיס נתיב לבקר
    public class ShiftsController : ApiController // בקר Web API
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור למסד

        // -------- DTOים פנימיים לבקשות/תגובות --------

        public class ShiftCreateRequest // DTO ליצירת משמרת (POST)
        {
            public Guid TemplateId { get; set; } // מזהה תבנית (חובה)
            public DateTime ShiftDate { get; set; } // תאריך משמרת (חובה, יום בלבד)
            public Guid? LocationId { get; set; } // מיקום (רשות)
            public string Notes { get; set; } // הערות (רשות)
            public bool? IsActive { get; set; } // סטטוס (ברירת מחדל true)
        }

        public class ShiftUpdateRequest // DTO לעדכון משמרת (PUT)
        {
            public Guid TemplateId { get; set; } // מזהה תבנית (חובה)
            public DateTime ShiftDate { get; set; } // תאריך משמרת (חובה)
            public Guid? LocationId { get; set; } // מיקום (רשות)
            public string Notes { get; set; } // הערות (רשות)
            public bool IsActive { get; set; } // סטטוס (חובה בעדכון)
        }

        // -------- פונקציית עזר: מיפוי DataRow לאובייקט תצוגה --------

        private object MapShiftRow(DataTable dt, DataRow r) // ממפה שורה לאובייקט יציב לשמות חלופיים
        {
            Func<string[], string> pickCol = (names) => names.First(n => dt.Columns.Contains(n)); // בוחר שם עמודה ראשון שקיים
            Func<string[], object> get = (names) => r[pickCol(names)]; // מחזיר ערך לפי שם עמודה קיים

            // החזרת אובייקט אנונימי עם תמיכה בשמות חלופיים (View/Join)
            return new
            {
                Id = (Guid)get(new[] { "Id", "ShiftId" }), // מזהה משמרת (Id/ShiftId)
                TemplateId = (Guid)get(new[] { "TemplateId", "ShiftTemplateId" }), // מזהה תבנית (TemplateId/ShiftTemplateId)
                ShiftDate = (DateTime)get(new[] { "ShiftDate", "Date" }), // תאריך משמרת (ShiftDate/Date)
                LocationId =
                    dt.Columns.Contains("LocationId") && r["LocationId"] != DBNull.Value ? (Guid?)r["LocationId"] :
                    dt.Columns.Contains("LocId") && r["LocId"] != DBNull.Value ? (Guid?)r["LocId"] : // שם חלופי LocId
                    (Guid?)null, // ייתכן שאין מיקום
                Notes = dt.Columns.Contains("Notes") ? r["Notes"] as string : null, // הערות (אופציונלי)
                IsActive =
                    dt.Columns.Contains("IsActive") && r["IsActive"] != DBNull.Value
                        ? Convert.ToBoolean(r["IsActive"])
                        : false, // המרה בטוחה ל-bool
                TemplateName = dt.Columns.Contains("TemplateName") ? r["TemplateName"] as string : null, // שם תבנית (אם קיים)
                StartTime =
                    dt.Columns.Contains("StartTime") && r["StartTime"] != DBNull.Value ? (TimeSpan?)r["StartTime"] :
                    dt.Columns.Contains("Start") && r["Start"] != DBNull.Value ? (TimeSpan?)r["Start"] :
                    (TimeSpan?)null, // תמיכה גם ב-Start
                EndTime =
                    dt.Columns.Contains("EndTime") && r["EndTime"] != DBNull.Value ? (TimeSpan?)r["EndTime"] :
                    dt.Columns.Contains("End") && r["End"] != DBNull.Value ? (TimeSpan?)r["End"] :
                    (TimeSpan?)null, // תמיכה גם ב-End
                IsOvernight =
                    dt.Columns.Contains("IsOvernight") && r["IsOvernight"] != DBNull.Value
                        ? (r["IsOvernight"] is bool b ? b : Convert.ToInt32(r["IsOvernight"]) == 1)
                        : (bool?)null // חוצה חצות אם קיים
            };
        }

        // -------- GET: רשימת משמרות עם סינון --------

        [HttpGet] // שיטת GET
        [Route("")] // GET api/shifts
        public IHttpActionResult GetList(DateTime? from = null, DateTime? to = null, bool? isActive = null) // סינון אופציונלי
        {
            string sql = @"
IF OBJECT_ID('dbo.v_ShiftsWithTemplate') IS NOT NULL
BEGIN
    SELECT * 
    FROM dbo.v_ShiftsWithTemplate WITH (NOLOCK)
    WHERE (@From IS NULL OR ShiftDate >= @From)
      AND (@To   IS NULL OR ShiftDate  < @To)
      AND (@Active IS NULL OR IsActive = @Active)
    ORDER BY ShiftDate DESC, StartTime ASC;
END
ELSE
BEGIN
    SELECT 
        s.Id,
        s.TemplateId,
        s.ShiftDate,
        s.LocationId,
        s.Notes,
        s.IsActive,
        t.Name      AS TemplateName,
        t.StartTime AS StartTime,
        t.EndTime   AS EndTime,
        CASE WHEN t.EndTime < t.StartTime THEN 1 ELSE 0 END AS IsOvernight
    FROM dbo.Shifts s WITH (NOLOCK)
    LEFT JOIN dbo.ShiftTemplates t WITH (NOLOCK) ON t.Id = s.TemplateId
    WHERE (@From IS NULL OR s.ShiftDate >= @From)
      AND (@To   IS NULL OR s.ShiftDate  < @To)
      AND (@Active IS NULL OR s.IsActive = @Active)
    ORDER BY s.ShiftDate DESC, t.StartTime ASC;
END"; // שימוש ב-View אם קיים; אחרת Join

            using (var con = new SqlConnection(_connStr)) // חיבור למסד
            using (var cmd = new SqlCommand(sql, con)) // פקודת SQL
            using (var da = new SqlDataAdapter(cmd)) // אדפטר למילוי
            {
                cmd.Parameters.Add("@From", SqlDbType.Date).Value = (object)from ?? DBNull.Value; // פרמטר תאריך התחלה
                cmd.Parameters.Add("@To", SqlDbType.Date).Value = (object)to ?? DBNull.Value; // פרמטר תאריך סיום (בלעדי)
                cmd.Parameters.Add("@Active", SqlDbType.Bit).Value = (object)isActive ?? DBNull.Value; // פרמטר סטטוס

                var dt = new DataTable(); // טבלת תוצאות
                da.Fill(dt); // מילוי

                var rows = dt.Rows.Cast<DataRow>().Select(r => MapShiftRow(dt, r)).ToList(); // מיפוי כל השורות
                return Ok(rows); // 200 OK עם מערך
            }
        }

        // -------- GET: שליפה בודדת לפי מזהה --------

        [HttpGet] // שיטת GET
        [Route("{id:guid}", Name = "GetShiftById")] // GET api/shifts/{id} + שם ל-Route לצורך CreatedAtRoute
        public IHttpActionResult GetById(Guid id) // שליפת משמרת בודדת
        {
            string sql = @"
IF OBJECT_ID('dbo.v_ShiftsWithTemplate') IS NOT NULL
BEGIN
    SELECT TOP 1 * 
    FROM dbo.v_ShiftsWithTemplate WITH (NOLOCK)
    WHERE (Id = @Id OR ShiftId = @Id);
END
ELSE
BEGIN
    SELECT TOP 1 
        s.Id,
        s.TemplateId,
        s.ShiftDate,
        s.LocationId,
        s.Notes,
        s.IsActive,
        t.Name      AS TemplateName,
        t.StartTime AS StartTime,
        t.EndTime   AS EndTime,
        CASE WHEN t.EndTime < t.StartTime THEN 1 ELSE 0 END AS IsOvernight
    FROM dbo.Shifts s WITH (NOLOCK)
    LEFT JOIN dbo.ShiftTemplates t WITH (NOLOCK) ON t.Id = s.TemplateId
    WHERE s.Id = @Id;
END"; // שליפה בודדת (View או Join)

            using (var con = new SqlConnection(_connStr)) // חיבור למסד
            using (var cmd = new SqlCommand(sql, con)) // פקודת SQL
            using (var da = new SqlDataAdapter(cmd)) // אדפטר
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id; // פרמטר מזהה

                var dt = new DataTable(); // טבלה
                da.Fill(dt); // מילוי

                if (dt.Rows.Count == 0) return NotFound(); // אין רשומה => 404

                var row = MapShiftRow(dt, dt.Rows[0]); // מיפוי שורה יחידה
                return Ok(row); // 200 OK
            }
        }

        // -------- POST: יצירת משמרת --------

        [HttpPost] // שיטת POST
        [Route("")] // POST api/shifts
        public IHttpActionResult Post([FromBody] ShiftCreateRequest req) // יצירת משמרת חדשה
        {
            if (req == null) return BadRequest("Empty body"); // ולידציה בסיסית
            if (req.TemplateId == Guid.Empty) return BadRequest("TemplateId is required"); // TemplateId חובה
            if (req.ShiftDate == default(DateTime)) return BadRequest("ShiftDate is required"); // תאריך חובה

            // נורמליזציה: ניקח רק תאריך (ללא שעה) לשדה ShiftDate
            var dateOnly = req.ShiftDate.Date; // חיתוך לשעה 00:00:00
            var isActive = req.IsActive ?? true; // ברירת מחדל: פעיל

            // נבדוק שהתבנית קיימת
            const string sqlCheckTemplate = "SELECT COUNT(1) FROM dbo.ShiftTemplates WITH (NOLOCK) WHERE Id = @TId AND IsActive = 1"; // בדיקת תבנית פעילה
            // נבצע Insert
            const string sqlInsert = @"
INSERT INTO dbo.Shifts (Id, TemplateId, ShiftDate, LocationId, Notes, IsActive)
VALUES (@Id, @TemplateId, @ShiftDate, @LocationId, @Notes, @IsActive);"; // הוספת רשומה

            var newId = Guid.NewGuid(); // מזהה חדש למשמרת

            using (var con = new SqlConnection(_connStr)) // חיבור למסד
            using (var cmdCheck = new SqlCommand(sqlCheckTemplate, con)) // פקודת בדיקה לתבנית
            using (var cmdInsert = new SqlCommand(sqlInsert, con)) // פקודת Insert
            {
                // פרמטרים לבדיקה
                cmdCheck.Parameters.Add("@TId", SqlDbType.UniqueIdentifier).Value = req.TemplateId; // מזהה תבנית

                // פרמטרים ל-Insert
                cmdInsert.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = newId; // מזהה חדש
                cmdInsert.Parameters.Add("@TemplateId", SqlDbType.UniqueIdentifier).Value = req.TemplateId; // תבנית
                cmdInsert.Parameters.Add("@ShiftDate", SqlDbType.Date).Value = dateOnly; // תאריך בלבד
                cmdInsert.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value =
                    (object)req.LocationId ?? DBNull.Value; // מיקום (יכול להיות NULL)
                cmdInsert.Parameters.Add("@Notes", SqlDbType.NVarChar, 4000).Value =
                    (object)req.Notes ?? DBNull.Value; // הערות (יכול להיות NULL)
                cmdInsert.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive; // סטטוס פעיל/מושבת

                con.Open(); // פתיחת חיבור

                var exists = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0; // בדיקת קיום תבנית
                if (!exists) return Content(HttpStatusCode.BadRequest, new { message = "Template not found or inactive" }); // 400 אם אין תבנית

                var affected = cmdInsert.ExecuteNonQuery(); // הרצת Insert בפועל
                if (affected != 1) return InternalServerError(); // אם לא הושפעה שורה אחת — שגיאה פנימית

                // נחזיר 201 Created + מיקום הכתובת של המשאב החדש (GetById)
                return CreatedAtRoute("GetShiftById", new { id = newId }, new { id = newId }); // 201 עם קישור ל-GET/{id}
            }
        }

        // -------- PUT: עדכון משמרת --------

        [HttpPut] // שיטת PUT
        [Route("{id:guid}")] // PUT api/shifts/{id}
        public IHttpActionResult Put(Guid id, [FromBody] ShiftUpdateRequest req) // עדכון משמרת קיימת
        {
            if (req == null) return BadRequest("Empty body"); // ולידציה בסיסית
            if (id == Guid.Empty) return BadRequest("Invalid id"); // בדיקת מזהה
            if (req.TemplateId == Guid.Empty) return BadRequest("TemplateId is required"); // תבנית חובה
            if (req.ShiftDate == default(DateTime)) return BadRequest("ShiftDate is required"); // תאריך חובה

            var dateOnly = req.ShiftDate.Date; // רק תאריך

            // בדיקת קיום רשומה + תבנית פעילה, ואז עדכון
            const string sqlCheck = @"
SELECT 
    (SELECT COUNT(1) FROM dbo.Shifts WITH (NOLOCK) WHERE Id = @Id) AS ShiftExists,
    (SELECT COUNT(1) FROM dbo.ShiftTemplates WITH (NOLOCK) WHERE Id = @TId AND IsActive = 1) AS TemplateOk;"; // בדיקות

            const string sqlUpdate = @"
UPDATE dbo.Shifts
SET TemplateId = @TemplateId,
    ShiftDate  = @ShiftDate,
    LocationId = @LocationId,
    Notes      = @Notes,
    IsActive   = @IsActive
WHERE Id = @Id;"; // עדכון השדות

            using (var con = new SqlConnection(_connStr)) // חיבור למסד
            using (var cmdCheck = new SqlCommand(sqlCheck, con)) // פקודת בדיקה
            using (var cmdUpdate = new SqlCommand(sqlUpdate, con)) // פקודת עדכון
            {
                // פרמטרים לבדיקה
                cmdCheck.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id; // מזהה משמרת
                cmdCheck.Parameters.Add("@TId", SqlDbType.UniqueIdentifier).Value = req.TemplateId; // מזהה תבנית

                // פרמטרים לעדכון
                cmdUpdate.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id; // מזהה משמרת
                cmdUpdate.Parameters.Add("@TemplateId", SqlDbType.UniqueIdentifier).Value = req.TemplateId; // תבנית
                cmdUpdate.Parameters.Add("@ShiftDate", SqlDbType.Date).Value = dateOnly; // תאריך
                cmdUpdate.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value =
                    (object)req.LocationId ?? DBNull.Value; // מיקום (יכול להיות NULL)
                cmdUpdate.Parameters.Add("@Notes", SqlDbType.NVarChar, 4000).Value =
                    (object)req.Notes ?? DBNull.Value; // הערות (יכול להיות NULL)
                cmdUpdate.Parameters.Add("@IsActive", SqlDbType.Bit).Value = req.IsActive; // סטטוס

                con.Open(); // פתיחת חיבור

                using (var da = new SqlDataAdapter(cmdCheck)) // אדפטר לבדיקות
                {
                    var dt = new DataTable(); // טבלה
                    da.Fill(dt); // מילוי
                    if (dt.Rows.Count == 0) return NotFound(); // הגנה (לא אמור לקרות)

                    var row = dt.Rows[0]; // שורה ראשונה
                    var exists = Convert.ToInt32(row["ShiftExists"]) > 0; // האם המשמרת קיימת
                    var templateOk = Convert.ToInt32(row["TemplateOk"]) > 0; // האם תבנית תקינה

                    if (!exists) return NotFound(); // 404 אם אין משמרת
                    if (!templateOk) return Content(HttpStatusCode.BadRequest, new { message = "Template not found or inactive" }); // 400 אם תבנית לא תקינה
                }

                var affected = cmdUpdate.ExecuteNonQuery(); // הרצת עדכון
                if (affected != 1) return InternalServerError(); // אם לא שונה שורה אחת — שגיאה

                return StatusCode(HttpStatusCode.NoContent); // 204 No Content
            }
        }

        // -------- DELETE: מחיקה לוגית --------

        [HttpDelete] // שיטת DELETE
        [Route("{id:guid}")] // DELETE api/shifts/{id}
        public IHttpActionResult Delete(Guid id) // מחיקה לוגית (IsActive=false)
        {
            if (id == Guid.Empty) return BadRequest("Invalid id"); // בדיקת מזהה

            const string sql = @"
UPDATE dbo.Shifts
SET IsActive = 0
WHERE Id = @Id;"; // מחיקה לוגית

            using (var con = new SqlConnection(_connStr)) // חיבור למסד
            using (var cmd = new SqlCommand(sql, con)) // פקודת עדכון
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id; // מזהה משמרת

                con.Open(); // פתיחת חיבור
                var affected = cmd.ExecuteNonQuery(); // הרצת עדכון

                if (affected == 0) return NotFound(); // לא נמצאה רשומה — 404
                return StatusCode(HttpStatusCode.NoContent); // הצלחה — 204
            }
        }
    }
}
