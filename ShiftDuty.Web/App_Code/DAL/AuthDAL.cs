using System; // טיפוסים בסיסיים
using System.Configuration; // קריאת ConnectionStrings
using System.Data; // טיפוסים לעבודה עם DB
using System.Data.SqlClient; // ADO.NET מול SQL Server
using ShiftDuty.Web.Models; // שימוש במודל UserModel

namespace ShiftDuty.Web.DAL // שכבת גישה לנתונים
{
    public class AuthDAL // מחלקה לאינטראקציה עם טבלת Users
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור מתוך web.config

        public UserModel GetActiveUserByUserName(string userName) // שליפת משתמש פעיל לפי שם משתמש
        {
            const string sql = @"
SELECT TOP 1
    Id, UserName, PasswordHash, DisplayName, IsAdmin, IsActive
FROM dbo.Users
WHERE UserName = @u AND IsActive = 1"; // שאילתה: רק משתמש פעיל

            using (var con = new SqlConnection(_connStr)) // יצירת חיבור למסד
            using (var cmd = new SqlCommand(sql, con)) // יצירת פקודת SQL
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = userName ?? ""; // העברת פרמטר שם משתמש
                con.Open(); // פתיחת חיבור
                using (var rd = cmd.ExecuteReader()) // הרצת קריאה
                {
                    if (!rd.Read()) // אם אין תוצאה
                    {
                        return null; // החזר null (לא נמצא)
                    }

                    var u = new UserModel(); // יצירת אובייקט משתמש
                    u.Id = rd.GetGuid(0); // העתקת Id
                    u.UserName = rd.GetString(1); // העתקת UserName
                    u.PasswordHash = rd.GetString(2); // העתקת PasswordHash
                    u.DisplayName = rd.IsDBNull(3) ? "" : rd.GetString(3); // אם ריק -> מחרוזת ריקה
                    u.IsAdmin = rd.GetBoolean(4); // האם אדמין
                    u.IsActive = rd.GetBoolean(5); // האם פעיל
                    return u; // החזרת המודל
                }
            }
        }
    }
}
