using System; // בסיס
using System.Data; // DataTable
using System.Data.SqlClient; // SqlCommand

namespace ShiftDuty.Web.DAL // namespace עקבי
{
    public class UserDAL // DAL למשתמשי מערכת
    {
        private readonly Db _db = new Db(); // גישה למסד

        public DataTable Login(string userName, string passwordPlain) // התחברות בסיסית (דמו)
        {
            var cmd = new SqlCommand("SELECT TOP 1 * FROM Users WHERE UserName=@U AND PasswordHash=@P AND IsActive=1"); // בדיקת משתמש/סיסמה
            cmd.Parameters.AddWithValue("@U", userName); // שם משתמש
            cmd.Parameters.AddWithValue("@P", passwordPlain); // סיסמה (בפועל יש לבצע Hash)
            return _db.ExecQuery(cmd); // החזרת תוצאה (ריקה/שורה)
        }
    }
}
