using System; // טיפוסים בסיסיים
using System.Data; // עבודה עם DataTable
using System.Data.SqlClient; // ADO.NET ל-SQL Server
using System.Configuration; // קריאת מחרוזת חיבור
using ShiftDuty.Web.Models; // שימוש במודל Shift

namespace ShiftDuty.Web.DAL // שכבת גישה לנתונים
{
    public class ShiftDAL // מחלקה לטיפול ב-SQL עבור משמרות
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // קריאת מחרוזת חיבור מה-Web.config

        public DataTable GetList() // שליפת רשימת משמרות לתצוגה
        {
            // נשתמש ב-View אם קיים v_ShiftsWithTemplate, אחרת נעשה JOIN ידני
            string sql =
@"
IF OBJECT_ID('dbo.v_ShiftsWithTemplate') IS NOT NULL
    SELECT s.Id, s.ShiftDate, s.TemplateId, st.Name AS TemplateName, st.StartTime, st.EndTime, s.LocationId, l.Name AS LocationName, s.Notes, s.IsActive
    FROM dbo.Shifts s
    INNER JOIN dbo.ShiftTemplates st ON s.TemplateId = st.Id
    LEFT JOIN dbo.Locations l ON s.LocationId = l.Id
ORDER BY s.ShiftDate DESC
";
            using (var con = new SqlConnection(_connStr)) // פתיחת חיבור
            using (var da = new SqlDataAdapter(sql, con)) // מתאם לשליפת נתונים
            {
                var dt = new DataTable(); // טבלה לזיכרון
                da.Fill(dt); // מילוי הטבלה בנתונים
                return dt; // החזרת התוצאה
            }
        }

        public DataTable GetById(Guid id) // שליפה לפי מזהה למשך עריכה/צפייה
        {
            string sql = @"SELECT Id, TemplateId, ShiftDate, LocationId, Notes, IsActive FROM dbo.Shifts WHERE Id=@Id"; // שאילתת שליפה
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            using (var da = new SqlDataAdapter(cmd)) // מתאם
            {
                cmd.Parameters.AddWithValue("@Id", id); // פרמטר מזהה
                var dt = new DataTable(); // טבלה ריקה
                da.Fill(dt); // מילוי התוצאה
                return dt; // החזרה
            }
        }

        public void Insert(Shift s) // הוספת משמרת חדשה
        {
            string sql = @"INSERT INTO dbo.Shifts (Id, TemplateId, ShiftDate, LocationId, Notes, IsActive) 
                           VALUES (@Id, @TemplateId, @ShiftDate, @LocationId, @Notes, @IsActive)"; // שאילתת הוספה
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.AddWithValue("@Id", s.Id); // מזהה חדש
                cmd.Parameters.AddWithValue("@TemplateId", s.TemplateId); // תבנית
                cmd.Parameters.AddWithValue("@ShiftDate", s.ShiftDate.Date); // תאריך ללא שעה
                cmd.Parameters.AddWithValue("@LocationId", (object)s.LocationId ?? DBNull.Value); // מיקום אופציונלי
                cmd.Parameters.AddWithValue("@Notes", (object)s.Notes ?? DBNull.Value); // הערות אופציונלי
                cmd.Parameters.AddWithValue("@IsActive", s.IsActive); // סטטוס
                con.Open(); // פתיחת חיבור
                cmd.ExecuteNonQuery(); // הרצה ללא החזרת נתונים
            }
        }

        public void Update(Shift s) // עדכון משמרת קיימת
        {
            string sql = @"UPDATE dbo.Shifts 
                           SET TemplateId=@TemplateId, ShiftDate=@ShiftDate, LocationId=@LocationId, Notes=@Notes, IsActive=@IsActive
                           WHERE Id=@Id"; // שאילתת עדכון
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.AddWithValue("@Id", s.Id); // פרמטר מזהה
                cmd.Parameters.AddWithValue("@TemplateId", s.TemplateId); // פרמטר תבנית
                cmd.Parameters.AddWithValue("@ShiftDate", s.ShiftDate.Date); // פרמטר תאריך
                cmd.Parameters.AddWithValue("@LocationId", (object)s.LocationId ?? DBNull.Value); // פרמטר מיקום
                cmd.Parameters.AddWithValue("@Notes", (object)s.Notes ?? DBNull.Value); // פרמטר הערות
                cmd.Parameters.AddWithValue("@IsActive", s.IsActive); // פרמטר סטטוס
                con.Open(); // פתיחת חיבור
                cmd.ExecuteNonQuery(); // ביצוע
            }
        }

        public void Delete(Guid id) // מחיקה רכה/קשה (כאן – קשה)
        {
            string sql = @"DELETE FROM dbo.Shifts WHERE Id=@Id"; // שאילתת מחיקה
            using (var con = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(sql, con)) // פקודה
            {
                cmd.Parameters.AddWithValue("@Id", id); // פרמטר מזהה
                con.Open(); // פתיחת חיבור
                cmd.ExecuteNonQuery(); // ביצוע
            }
        }
    }
}
