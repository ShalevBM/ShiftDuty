using System; // טיפוסים בסיסיים

namespace ShiftDuty.Web.Models // מרחב שמות הפרויקט
{
    public class ShiftAssignment // מודל לשיבוץ
    {
        public Guid Id { get; set; }            // מזהה שיבוץ GUID
        public Guid ShiftId { get; set; }       // מזהה משמרת (FK)
        public Guid EmployeeId { get; set; }    // מזהה עובד (FK)
        public string Notes { get; set; }       // הערות (יכול להיות null)
        public string AssignedBy { get; set; }  // מי שיבץ (יכול להיות null)
        public DateTime AssignedAt { get; set; }// זמן השיבוץ (עמודה במסד: AssignedAt)

        // אליאס לשמירת תאימות לקוד שקורא AssignedOn
        public DateTime AssignedOn              // קריאה/כתיבה דרך AssignedAt
        {
            get { return AssignedAt; }          // get רגיל (ללא =>)
            set { AssignedAt = value; }         // set רגיל (ללא =>)
        }
    }
}
