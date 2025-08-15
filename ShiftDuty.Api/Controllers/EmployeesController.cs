using System; // טיפוסים בסיסיים (Guid, DateTime, bool)
using System.Collections.Generic; // רשימות למענה מרובה
using System.Configuration; // קריאת ConnectionStrings מתוך Web.config
using System.Data; // DataTable לעבודה עם תוצאות
using System.Data.SqlClient; // ADO.NET לחיבור ל-SQL Server
using System.Linq; // LINQ לעבודה נוחה עם DataTable
using System.Web.Http; // בסיס לבקרי Web API
using ShiftDuty.Api.Infrastructure; // ApiKeyAttribute, JsonExceptionFilter
using System.ComponentModel.DataAnnotations; // ולידציה עם DataAnnotations

namespace ShiftDuty.Api.Controllers // מרחב שמות הבקרים
{
    [ApiKey] // בדיקת מפתח API בכל בקשה
    [JsonExceptionFilter] // טיפול בשגיאות בפורמט JSON אחיד
    [RoutePrefix("api/employees")] // בסיס הכתובת של הבקר
    public class EmployeesController : ApiController
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור למסד הנתונים

        // DTO לקריאה/כתיבה
        public class EmployeeDto
        {
            public Guid Id { get; set; } // מזהה עובד
            [Required, StringLength(100)]
            public string FullName { get; set; } // שם מלא
            [StringLength(30)]
            public string Phone { get; set; } // טלפון
            [EmailAddress, StringLength(120)]
            public string Email { get; set; } // אימייל
            public Guid? DepartmentId { get; set; } // מזהה מחלקה
            public Guid? RoleId { get; set; } // מזהה תפקיד
            public DateTime? HireDate { get; set; } // תאריך העסקה
            public bool IsActive { get; set; } // פעיל/לא פעיל
            public string Notes { get; set; } // הערות
        }

        // שליפה עם עימוד + חיפוש
        [HttpGet, Route("")]
        public IHttpActionResult GetList(string search = "", int page = 1, int pageSize = 20)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(@"
                SELECT *
                FROM Employees
                WHERE IsActive = 1
                AND (@search = '' OR FullName LIKE '%' + @search + '%')
                ORDER BY FullName
                OFFSET (@skip) ROWS FETCH NEXT @take ROWS ONLY", conn))
            {
                cmd.Parameters.AddWithValue("@search", search ?? "");
                cmd.Parameters.AddWithValue("@skip", (page - 1) * pageSize);
                cmd.Parameters.AddWithValue("@take", pageSize);

                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    var list = new List<EmployeeDto>();
                    while (rdr.Read())
                    {
                        list.Add(new EmployeeDto
                        {
                            Id = rdr.GetGuid(rdr.GetOrdinal("Id")),
                            FullName = rdr["FullName"].ToString(),
                            Phone = rdr["Phone"] as string,
                            Email = rdr["Email"] as string,
                            DepartmentId = rdr["DepartmentId"] as Guid?,
                            RoleId = rdr["RoleId"] as Guid?,
                            HireDate = rdr["HireDate"] as DateTime?,
                            IsActive = (bool)rdr["IsActive"],
                            Notes = rdr["Notes"] as string
                        });
                    }
                    return Ok(list);
                }
            }
        }

        // שליפה לפי ID
        [HttpGet, Route("{id:guid}")]
        public IHttpActionResult GetById(Guid id)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("SELECT * FROM Employees WHERE Id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read())
                        return NotFound();

                    var emp = new EmployeeDto
                    {
                        Id = rdr.GetGuid(rdr.GetOrdinal("Id")),
                        FullName = rdr["FullName"].ToString(),
                        Phone = rdr["Phone"] as string,
                        Email = rdr["Email"] as string,
                        DepartmentId = rdr["DepartmentId"] as Guid?,
                        RoleId = rdr["RoleId"] as Guid?,
                        HireDate = rdr["HireDate"] as DateTime?,
                        IsActive = (bool)rdr["IsActive"],
                        Notes = rdr["Notes"] as string
                    };
                    return Ok(emp);
                }
            }
        }

        // יצירת עובד חדש
        [HttpPost, Route("")]
        public IHttpActionResult Create(EmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.Id = Guid.NewGuid();
            dto.IsActive = true;

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(@"
                INSERT INTO Employees (Id, FullName, Phone, Email, DepartmentId, RoleId, HireDate, IsActive, Notes)
                VALUES (@Id, @FullName, @Phone, @Email, @DepartmentId, @RoleId, @HireDate, @IsActive, @Notes)", conn))
            {
                cmd.Parameters.AddWithValue("@Id", dto.Id);
                cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                cmd.Parameters.AddWithValue("@Phone", (object)dto.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)dto.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentId", (object)dto.DepartmentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RoleId", (object)dto.RoleId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HireDate", (object)dto.HireDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", dto.IsActive);
                cmd.Parameters.AddWithValue("@Notes", (object)dto.Notes ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
                return Created($"api/employees/{dto.Id}", dto);
            }
        }

        // עדכון עובד קיים
        [HttpPut, Route("{id:guid}")]
        public IHttpActionResult Update(Guid id, EmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(@"
                UPDATE Employees
                SET FullName = @FullName,
                    Phone = @Phone,
                    Email = @Email,
                    DepartmentId = @DepartmentId,
                    RoleId = @RoleId,
                    HireDate = @HireDate,
                    IsActive = @IsActive,
                    Notes = @Notes
                WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@FullName", dto.FullName);
                cmd.Parameters.AddWithValue("@Phone", (object)dto.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)dto.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentId", (object)dto.DepartmentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RoleId", (object)dto.RoleId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HireDate", (object)dto.HireDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", dto.IsActive);
                cmd.Parameters.AddWithValue("@Notes", (object)dto.Notes ?? DBNull.Value);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    return NotFound();

                return StatusCode(System.Net.HttpStatusCode.NoContent);
            }
        }

        // מחיקה לוגית
        [HttpDelete, Route("{id:guid}")]
        public IHttpActionResult Delete(Guid id)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("UPDATE Employees SET IsActive = 0 WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    return NotFound();

                return StatusCode(System.Net.HttpStatusCode.NoContent);
            }
        }
    }
}
