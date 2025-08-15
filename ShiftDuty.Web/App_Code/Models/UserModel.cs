using System; // שימוש בטיפוסים בסיסיים

namespace ShiftDuty.Web.Models // מרחב שמות למודלים (התאם לשם הפרויקט)
{
    public class UserModel // מחלקה שמייצגת משתמש
    {
        public Guid Id { get; set; } // מזהה משתמש מטיפוס GUID
        public string UserName { get; set; } // שם משתמש (ייחודי)
        public string PasswordHash { get; set; } // האש של הסיסמה (SHA256 בדוגמה)
        public string DisplayName { get; set; } // שם לתצוגה (לא חובה)
        public bool IsAdmin { get; set; } // האם המשתמש מנהל
        public bool IsActive { get; set; } // האם המשתמש פעיל
    }
}
