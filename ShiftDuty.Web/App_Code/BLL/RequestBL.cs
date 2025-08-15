using System; // Guid/DateTime
using System.Data; // DataTable
using ShiftDuty.Web.DAL; // DAL

namespace ShiftDuty.Web.BLL // BLL
{
    public class RequestBL // לוגיקה לבקשות עובדים
    {
        private readonly RequestDAL _dal = new RequestDAL(); // DAL
        private readonly AuditLogDAL _audit = new AuditLogDAL(); // לוג

        public DataTable ListByStatus(string status) // רשימה לפי סטטוס
        {
            return _dal.GetByStatus(status ?? "Pending"); // ברירת מחדל Pending
        }

        public void Create(Guid employeeId, string type, DateTime fromDate, DateTime toDate, string reason, Guid? byUser) // יצירת בקשה
        {
            if (employeeId == Guid.Empty) // עובד חובה
                throw new ArgumentException("יש לבחור עובד"); // חריגה
            if (string.IsNullOrWhiteSpace(type)) // סוג חובה
                throw new ArgumentException("יש לבחור סוג בקשה"); // חריגה
            if (toDate.Date < fromDate.Date) // בדיקת טווח תאריכים
                throw new ArgumentException("טווח תאריכים לא תקין"); // חריגה

            _dal.Insert(employeeId, type.Trim(), fromDate, toDate, reason); // יצירה
            _audit.Insert("Requests", null, "Create", byUser, "בקשת {type} לעובד {employeeId}"); // לוג
        }

        public void SetStatus(Guid requestId, string status, Guid? reviewer) // עדכון סטטוס
        {
            if (requestId == Guid.Empty) // בדיקה
                throw new ArgumentException("מזהה בקשה חסר"); // חריגה

            _dal.UpdateStatus(requestId, status, reviewer); // עדכון
            _audit.Insert("Requests", requestId.ToString(), "Status", reviewer, "עודכן סטטוס ל-{status}"); // לוג
        }
    }
}
