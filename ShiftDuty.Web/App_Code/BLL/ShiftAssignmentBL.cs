using System; // טיפוסים בסיסיים
using System.Data; // עבודה עם DataTable
using ShiftDuty.Web.DAL; // גישה ל-DAL
using ShiftDuty.Web.Models; // מודלים

namespace ShiftDuty.Web.BLL // שכבת BL
{
    public class ShiftAssignmentBL // לוגיקה לשיבוצים
    {
        private readonly ShiftAssignmentDAL _dal = new ShiftAssignmentDAL(); // יצירת מופע DAL לשימוש פנימי

        public DataTable GetList() // שליפת רשימה לתצוגה
        {
            return _dal.GetList(); // העברת הקריאה ל-DAL והחזרת התוצאה כפי שהיא
        }

        public DataTable GetById(Guid id) // שליפה לפי מזהה
        {
            return _dal.GetById(id); // העברת הקריאה ל-DAL והחזרת התוצאה כפי שהיא
        }

        public int Insert(ShiftAssignment a) // 1=הוסף, 0=כבר קיים (כפילות), ‎-1=שגיאה/לא צפוי
        {
            if (a == null) return -1; // הגנה: אם האובייקט ריק – החזר קוד שגיאה
            if (a.Id == Guid.Empty) a.Id = Guid.NewGuid(); // אם אין Id בעת הוספה – צור חדש
            if (a.AssignedAt == default(DateTime)) a.AssignedAt = DateTime.Now; // ודא זמן שיבוץ תקין
            return _dal.Insert(a); // העברת הביצוע ל-DAL והחזרת הסטטוס
        }

        public int Update(ShiftAssignment a) // 1=עודכן, 0=כפילות מול רשומה אחרת, ‎-1=Id לא נמצא/שגיאה
        {
            if (a == null) return -1; // הגנה: אובייקט ריק
            if (a.Id == Guid.Empty) return -1; // אין היגיון לעדכן בלי מזהה – החזר ‎-1
            if (a.AssignedAt == default(DateTime)) a.AssignedAt = DateTime.Now; // ודא זמן שיבוץ תקין
            return _dal.Update(a); // העברת הביצוע ל-DAL והחזרת הסטטוס כפי שהתקבל
        }

        public void Delete(Guid id) // מחיקה לפי מזהה
        {
            _dal.Delete(id); // העברת הביצוע ל-DAL (אין ערך החזרה)
        }
    }
}
