using System; // שימוש בסיסי
using System.Data; // כדי להחזיר DataTable
using ShiftDuty.Web.DAL; // שימוש בשכבת ה-DAL

namespace ShiftDuty.Web.BLL // שכבת BLL (ככה קראת במחלקות אחרות)
{
    public class ShiftTemplateBL // לוגיקה עסקית לתבניות משמרת
    {
        private readonly ShiftTemplateDAL _dal = new ShiftTemplateDAL(); // מופע DAL פנימי

        public DataTable ListAll() // רשימת כל התבניות
        {
            return _dal.GetAll(); // קריאה לשכבת הנתונים
        }

        public DataTable ListActive() // רשימת תבניות פעילות
        {
            return _dal.GetAllActive(); // ✅ עכשיו קיימת ב-DAL
        }

        public DataTable Get(string id) // שליפה לפי מזהה
        {
            return _dal.GetById(id); // DAL
        }

        public int Create(string name, TimeSpan start, TimeSpan end, bool isActive) // יצירה
        {
            // אפשר להוסיף כאן ולידציות עסקיות (למשל end > start)
            return _dal.Insert(name, start, end, isActive); // DAL
        }
        public System.Data.DataTable GetList() // עטיפה לשם האחיד שבו משתמש הדף
        {
            // אם יש לך כבר GetAll()/SelectAll() – קרא אליה כאן:
            return _dal.GetAll(); // החלף לשם המתודה שקיימת אצלך בפועל
        }

        public int Update(string id, string name, TimeSpan start, TimeSpan end, bool isActive) // עדכון
        {
            return _dal.Update(id, name, start, end, isActive); // DAL
        }

        public int Delete(string id) // מחיקה
        {
            return _dal.Delete(id); // DAL
        }
    }
}
