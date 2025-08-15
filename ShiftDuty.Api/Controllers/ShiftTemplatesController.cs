using System; // טיפוסים בסיסיים
using System.Configuration; // קריאת ConnectionStrings
using System.Data; // DataTable
using System.Data.SqlClient; // ADO.NET
using System.Linq; // LINQ
using System.Net; // קודי סטטוס HTTP
using System.Web.Http; // בסיס לבקרי Web API
using ShiftDuty.Api.Infrastructure; // ApiKeyAttribute, JsonExceptionFilter

namespace ShiftDuty.Api.Controllers
{
    [ApiKey] // דרישת API Key
    [JsonExceptionFilter] // טיפול בשגיאות ל-JSON
    [RoutePrefix("api/shift-templates")] // בסיס הנתיב
    public class ShiftTemplatesController : ApiController
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור

        // DTO ליצירה
        public class TemplateCreateRequest
        {
            public string Name { get; set; } // שם תבנית
            public TimeSpan StartTime { get; set; } // שעת התחלה
            public TimeSpan EndTime { get; set; } // שעת סיום
            public bool? IsActive { get; set; } // פעיל/לא
        }

        // DTO לעדכון
        public class TemplateUpdateRequest
        {
            public string Name { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public bool IsActive { get; set; }
        }

        // פונקציית עזר למיפוי שורה לאובייקט
        private object MapTemplateRow(DataRow r)
        {
            return new
            {
                Id = (Guid)r["Id"],
                Name = r["Name"] as string,
                StartTime = r["StartTime"] != DBNull.Value ? (TimeSpan?)r["StartTime"] : null,
                EndTime = r["EndTime"] != DBNull.Value ? (TimeSpan?)r["EndTime"] : null,
                IsActive = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"]),
                IsOvernight =
                    r.Table.Columns.Contains("IsOvernight") && r["IsOvernight"] != DBNull.Value
                        ? (r["IsOvernight"] is bool b ? b : Convert.ToInt32(r["IsOvernight"]) == 1)
                        : (bool?)null
            };
        }

        // GET: רשימה עם חיפוש
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetList(string search = null, bool? isActive = null)
        {
            string sql = @"
SELECT *,
       CASE WHEN EndTime < StartTime THEN 1 ELSE 0 END AS IsOvernight
FROM dbo.ShiftTemplates WITH (NOLOCK)
WHERE (@Search IS NULL OR Name LIKE '%' + @Search + '%')
  AND (@Active IS NULL OR IsActive = @Active)
ORDER BY Name ASC;";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = (object)search ?? DBNull.Value;
                cmd.Parameters.Add("@Active", SqlDbType.Bit).Value = (object)isActive ?? DBNull.Value;

                var dt = new DataTable();
                da.Fill(dt);

                var rows = dt.Rows.Cast<DataRow>().Select(MapTemplateRow).ToList();
                return Ok(rows);
            }
        }

        // GET: לפי מזהה
        [HttpGet]
        [Route("{id:guid}", Name = "GetTemplateById")]
        public IHttpActionResult GetById(Guid id)
        {
            string sql = @"
SELECT *,
       CASE WHEN EndTime < StartTime THEN 1 ELSE 0 END AS IsOvernight
FROM dbo.ShiftTemplates WITH (NOLOCK)
WHERE Id = @Id;";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;

                var dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0) return NotFound();

                return Ok(MapTemplateRow(dt.Rows[0]));
            }
        }

        // POST: יצירה
        [HttpPost]
        [Route("")]
        public IHttpActionResult Post([FromBody] TemplateCreateRequest req)
        {
            if (req == null) return BadRequest("Empty body");
            if (string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name is required");

            var id = Guid.NewGuid();
            var isActive = req.IsActive ?? true;

            string sql = @"
INSERT INTO dbo.ShiftTemplates (Id, Name, StartTime, EndTime, IsActive)
VALUES (@Id, @Name, @StartTime, @EndTime, @IsActive);";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = req.Name;
                cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = req.StartTime;
                cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = req.EndTime;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;

                con.Open();
                var affected = cmd.ExecuteNonQuery();
                if (affected != 1) return InternalServerError();

                return CreatedAtRoute("GetTemplateById", new { id = id }, new { id });
            }
        }

        // PUT: עדכון
        [HttpPut]
        [Route("{id:guid}")]
        public IHttpActionResult Put(Guid id, [FromBody] TemplateUpdateRequest req)
        {
            if (req == null) return BadRequest("Empty body");
            if (id == Guid.Empty) return BadRequest("Invalid id");
            if (string.IsNullOrWhiteSpace(req.Name)) return BadRequest("Name is required");

            string sql = @"
UPDATE dbo.ShiftTemplates
SET Name = @Name,
    StartTime = @StartTime,
    EndTime = @EndTime,
    IsActive = @IsActive
WHERE Id = @Id;";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = req.Name;
                cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = req.StartTime;
                cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = req.EndTime;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = req.IsActive;

                con.Open();
                var affected = cmd.ExecuteNonQuery();
                if (affected == 0) return NotFound();

                return StatusCode(HttpStatusCode.NoContent);
            }
        }

        // DELETE: מחיקה לוגית
        [HttpDelete]
        [Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            if (id == Guid.Empty) return BadRequest("Invalid id");

            string sql = @"
UPDATE dbo.ShiftTemplates
SET IsActive = 0
WHERE Id = @Id;";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;

                con.Open();
                var affected = cmd.ExecuteNonQuery();
                if (affected == 0) return NotFound();

                return StatusCode(HttpStatusCode.NoContent);
            }
        }
    }
}
