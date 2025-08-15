using System; // טיפוסים בסיסיים
using System.Security.Cryptography; // ספרייה להצפנה/האשים
using System.Text; // המרת טקסט לבייטים
using System.Text.RegularExpressions; // אופציונלי לניקוי (לא חובה אבל נשאיר)

namespace ShiftDuty.Web.DAL // שם מרחב לדוגמה (שימוש חוזר ב-DAL/Utils)
{
    public static class AuthUtils // מחלקת עזר לאימות
    {
        public static string Sha256(string input) // פונקציה שמחזירה האש SHA256 בפורמט הקסדצימלי
        {
            using (var sha = SHA256.Create()) // יצירת אובייקט SHA256
            {
                byte[] data = Encoding.UTF8.GetBytes(input ?? ""); // המרת המחרוזת לבייטים (אם null -> ריק)
                byte[] hash = sha.ComputeHash(data); // חישוב ההאש
                var sb = new StringBuilder(hash.Length * 2); // בנאי מחרוזות לתוצאה
                for (int i = 0; i < hash.Length; i++) // מעבר על כל הבייטים
                {
                    sb.Append(hash[i].ToString("x2")); // הוספת ייצוג הקסדצימלי דו-ספרתי
                }
                return sb.ToString(); // החזרת ההאש כמחרוזת
            }
        }

        public static bool VerifyPassword(string plain, string storedHash) // בדיקת סיסמה מול ההאש שבמסד
        {
            string calc = Sha256(plain); // חישוב ההאש של הסיסמה שהוזנה
            return string.Equals(calc, storedHash ?? "", StringComparison.OrdinalIgnoreCase); // השוואה (לא רגישה לאותיות גדולות/קטנות)
        }
    }
}
