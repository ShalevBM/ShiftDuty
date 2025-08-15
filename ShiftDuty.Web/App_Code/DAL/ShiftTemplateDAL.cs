using System; // בסיס
using System.Data; // DataTable
using System.Data.SqlClient; // SqlCommand/SqlParameter

namespace ShiftDuty.Web.DAL // אותו namespace של Db.cs
{
    public class ShiftTemplateDAL // גישת נתונים לתבניות משמרת
    {
        private readonly Db _db = new Db(); // מחלקת חיבור למסד

        public DataTable GetAll() // כל התבניות
        {
            var cmd = new SqlCommand(); // יצירת פקודה
            cmd.CommandText =
                "SELECT Id, Name, StartTime, EndTime, " +
                " DurationHours, " + // ✅ שליפה מהעמודה המחושבת במסד
                " CONVERT(varchar(5), StartTime, 108) AS StartTimeStr, " + // שעה בפורמט טקסט
                " CONVERT(varchar(5), EndTime, 108) AS EndTimeStr, " + // שעה בפורמט טקסט
                " IsActive " +
                "FROM ShiftTemplates ORDER BY Name"; // מיון
            return _db.ExecQuery(cmd); // הרצה
        }

        public DataTable GetAllActive() // רק פעילים
        {
            var cmd = new SqlCommand(); // יצירת פקודה
            cmd.CommandText =
                "SELECT Id, Name, StartTime, EndTime, " +
                " DurationHours, " + // ✅ מהעמודה המחושבת
                " CONVERT(varchar(5), StartTime, 108) AS StartTimeStr, " +
                " CONVERT(varchar(5), EndTime, 108) AS EndTimeStr, " +
                " IsActive " +
                "FROM ShiftTemplates WHERE IsActive = 1 ORDER BY Name";
            return _db.ExecQuery(cmd); // הרצה
        }

        public DataTable GetById(string id) // לפי מזהה
        {
            var cmd = new SqlCommand(); // יצירת פקודה
            cmd.CommandText =
                "SELECT TOP 1 Id, Name, StartTime, EndTime, DurationHours, IsActive " + // ✅ כולל DurationHours
                "FROM ShiftTemplates WHERE Id=@Id";
            cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Guid.Parse(id); // פרמטר מזהה
            return _db.ExecQuery(cmd); // הרצה
        }

        public int Insert(string name, TimeSpan startTime, TimeSpan endTime, bool isActive) // הוספה
        {
            var cmd = new SqlCommand(); // יצירת פקודה
            cmd.CommandText =
                "INSERT INTO ShiftTemplates (Id, Name, StartTime, EndTime, IsActive) " + // ❌ בלי DurationHours
                "VALUES (@Id, @Name, @StartTime, @EndTime, @IsActive)";
            cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Guid.NewGuid(); // מזהה חדש
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name ?? ""; // שם
            cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime; // התחלה
            cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime; // סיום
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive; // פעיל
            return _db.ExecNonQuery(cmd); // ביצוע
        }

        public int Update(string id, string name, TimeSpan startTime, TimeSpan endTime, bool isActive) // עדכון
        {
            var cmd = new SqlCommand(); // יצירת פקודה
            cmd.CommandText =
                "UPDATE ShiftTemplates SET Name=@Name, StartTime=@StartTime, EndTime=@EndTime, IsActive=@IsActive " + // ❌ בלי DurationHours
                "WHERE Id=@Id";
            cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Guid.Parse(id); // מזהה
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name ?? ""; // שם
            cmd.Parameters.Add("@StartTime", SqlDbType.Time).Value = startTime; // התחלה
            cmd.Parameters.Add("@EndTime", SqlDbType.Time).Value = endTime; // סיום
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive; // פעיל
            return _db.ExecNonQuery(cmd); // ביצוע
        }

        public int Delete(string id) // מחיקה
        {
            var cmd = new SqlCommand(); // יצירת פקודה
            cmd.CommandText = "DELETE FROM ShiftTemplates WHERE Id=@Id"; // שאילתת מחיקה
            cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Guid.Parse(id); // פרמטר מזהה
            return _db.ExecNonQuery(cmd); // ביצוע
        }
    }
}
