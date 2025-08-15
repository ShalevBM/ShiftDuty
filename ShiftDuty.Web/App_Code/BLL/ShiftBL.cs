using System;                  // טיפוסים בסיסיים
using System.Data;             // שימוש ב-DataTable
using ShiftDuty.Web.DAL;       // גישה ל-DAL
using ShiftDuty.Web.Models;    // מודל Shift

namespace ShiftDuty.Web.BLL     // שכבת לוגיקה עסקית
{
    public class ShiftBL        // מחלקת BLL למשמרות
    {
        private readonly ShiftDAL _dal = new ShiftDAL(); // יצירת DAL פנימי

        public DataTable GetList() // החזרת רשימת משמרות
        {
            return _dal.GetList(); // קריאה ל-DAL
        }

        public DataTable GetById(Guid id) // שליפה לפי מזהה
        {
            return _dal.GetById(id); // קריאה ל-DAL
        }

        public void Insert(Shift s) // הוספת משמרת
        {
            _dal.Insert(s); // קריאה ל-DAL
        }

        public void Update(Shift s) // עדכון משמרת
        {
            _dal.Update(s); // קריאה ל-DAL
        }

        public void Delete(Guid id) // מחיקת משמרת
        {
            _dal.Delete(id); // קריאה ל-DAL
        }
    }
}
