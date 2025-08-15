using System; // בסיס
using System.Data; // DataTable
using System.Data.SqlClient; // SqlCommand

namespace ShiftDuty.Web.DAL // namespace עקבי
{
    public class SettingsDAL // DAL להגדרות
    {
        private readonly Db _db = new Db(); // גישה למסד

        public DataTable GetAll() // שליפת כל ההגדרות
        {
            var cmd = new SqlCommand("SELECT * FROM Settings ORDER BY [Key]"); // SELECT
            return _db.ExecQuery(cmd); // תוצאה
        }

        public int Set(string key, string value) // שמירה/עדכון של מפתח-ערך
        {
            var cmd = new SqlCommand(@"
                IF EXISTS(SELECT 1 FROM Settings WHERE [Key]=@K)
                    UPDATE Settings SET [Value]=@V, UpdatedAt=SYSUTCDATETIME() WHERE [Key]=@K
                ELSE
                    INSERT INTO Settings([Key],[Value]) VALUES (@K,@V)"); // UPSERT לוגי

            cmd.Parameters.AddWithValue("@K", key); // מפתח
            cmd.Parameters.AddWithValue("@V", (object)value ?? DBNull.Value); // ערך
            return _db.ExecNonQuery(cmd); // ביצוע
        }
    }
}
