using System; // Guid/DateTime
using System.Data; // DataTable
using ShiftDuty.Web.DAL; // שימוש ב-DAL

namespace ShiftDuty.Web.BLL // שכבת BLL
{
    public class EmployeeBL // לוגיקה עסקית לעובדים
    {
        private readonly EmployeeDAL _dal = new EmployeeDAL(); // DAL לעובדים
        private readonly AuditLogDAL _audit = new AuditLogDAL(); // לוג

        public DataTable ListAll() // החזרת כל העובדים
        {
            return _dal.GetAll(); // העברה ישירה ל-DAL
        }

        public DataTable Get(Guid id) // עובד בודד
        {
            return _dal.GetById(id); // DAL
        }

        public void Create(string fullName, string phone, string email, Guid? departmentId, Guid? roleId, DateTime? hireDate, bool isActive, string notes, Guid? byUser) // יצירה עם ולידציה
        {
            if (string.IsNullOrWhiteSpace(fullName)) // בדיקת שם חובה
                throw new ArgumentException("שם מלא חובה"); // זריקת שגיאה עסקית

            _dal.Insert(fullName.Trim(), phone, email, departmentId, roleId, hireDate, isActive, notes); // יצירה ב-DAL
            _audit.Insert("Employees", null, "Create", byUser, "נוצר עובד: {fullName}"); // כתיבת לוג
        }

        public void Update(Guid id, string fullName, string phone, string email, Guid? departmentId, Guid? roleId, DateTime? hireDate, bool isActive, string notes, Guid? byUser) // עדכון עם בדיקות
        {
            if (id == Guid.Empty) // בדיקת מזהה
                throw new ArgumentException("מזהה לא תקין"); // חריגה

            if (string.IsNullOrWhiteSpace(fullName)) // בדיקת שדה חובה
                throw new ArgumentException("שם מלא חובה"); // חריגה

            _dal.Update(id, fullName.Trim(), phone, email, departmentId, roleId, hireDate, isActive, notes); // עדכון ב-DAL
            _audit.Insert("Employees", id.ToString(), "Update", byUser, "עודכן עובד: {fullName}"); // לוג
        }

        public void Delete(Guid id, Guid? byUser) // מחיקה
        {
            if (id == Guid.Empty) // בדיקת מזהה
                throw new ArgumentException("מזהה לא תקין"); // חריגה

            _dal.Delete(id); // מחיקת עובד
            _audit.Insert("Employees", id.ToString(), "Delete", byUser, "נמחק עובד"); // לוג
        }
    }
}
