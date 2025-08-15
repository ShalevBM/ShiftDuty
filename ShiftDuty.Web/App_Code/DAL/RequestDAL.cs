using System; // Guid/DateTime
using System.Data; // DataTable
using System.Data.SqlClient; // SqlCommand

namespace ShiftDuty.Web.DAL // namespace עקבי
{
    public class RequestDAL // DAL לבקשות עובדים
    {
        private readonly Db _db = new Db(); // גישה למסד

        public DataTable GetByStatus(string status) // שליפת בקשות לפי סטטוס
        {
            var cmd = new SqlCommand("SELECT r.*, e.FullName AS EmployeeName FROM Requests r JOIN Employees e ON e.Id=r.EmployeeId WHERE r.Status=@S ORDER BY r.CreatedAt DESC"); // שאילתא
            cmd.Parameters.AddWithValue("@S", status); // פרמטר סטטוס
            return _db.ExecQuery(cmd); // תוצאה
        }

        public int Insert(Guid employeeId, string type, DateTime fromDate, DateTime toDate, string reason) // יצירת בקשה
        {
            var cmd = new SqlCommand(@"INSERT INTO Requests (Id, EmployeeId, RequestType, FromDate, ToDate, Status, Reason)
                                       VALUES (NEWID(), @E, @T, @F, @To, N'Pending', @R)"); // INSERT
            cmd.Parameters.AddWithValue("@E", employeeId); // עובד
            cmd.Parameters.AddWithValue("@T", type ?? (object)DBNull.Value); // סוג בקשה
            cmd.Parameters.AddWithValue("@F", fromDate.Date); // מתאריך
            cmd.Parameters.AddWithValue("@To", toDate.Date); // עד תאריך
            cmd.Parameters.AddWithValue("@R", (object)reason ?? DBNull.Value); // סיבה
            return _db.ExecNonQuery(cmd); // ביצוע
        }

        public int UpdateStatus(Guid id, string status, Guid? reviewedBy) // עדכון סטטוס
        {
            var cmd = new SqlCommand(@"UPDATE Requests SET Status=@S, ReviewedBy=@By, ReviewedAt=SYSUTCDATETIME() WHERE Id=@Id"); // UPDATE
            cmd.Parameters.AddWithValue("@Id", id); // מזהה בקשה
            cmd.Parameters.AddWithValue("@S", status); // סטטוס חדש
            cmd.Parameters.AddWithValue("@By", (object)reviewedBy ?? DBNull.Value); // בודק
            return _db.ExecNonQuery(cmd); // ביצוע
        }
    }
}
