using System; // Guid
using System.Data; // DataTable
using ShiftDuty.Web.DAL; // DAL

namespace ShiftDuty.Web.BLL // BLL
{
    public class UserBL // לוגיקה למשתמשים (Login)
    {
        private readonly UserDAL _dal = new UserDAL(); // DAL

        public DataTable Login(string userName, string passwordPlain) // התחברות בסיסית
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(passwordPlain)) // בדיקת קלט
                throw new ArgumentException("שם משתמש וסיסמה נדרשים"); // חריגה

            return _dal.Login(userName.Trim(), passwordPlain); // DAL (בפרודקשן להחליף ל-Hash)
        }
    }
}
