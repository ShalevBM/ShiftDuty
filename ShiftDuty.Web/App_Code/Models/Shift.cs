using System; // שימוש בתאריכים ו-GUID

namespace ShiftDuty.Web.Models // חייב להתאים ל-using ביתר הקבצים
{
    public class Shift // מודל משמרת
    {
        public Guid Id { get; set; } // מזהה ייחודי
        public Guid TemplateId { get; set; } // FK לתבנית
        public DateTime ShiftDate { get; set; } // תאריך המשמרת (יום)
        public Guid? LocationId { get; set; } // מיקום (אופציונלי)
        public string Notes { get; set; } // הערות
        public bool IsActive { get; set; } // סטטוס פעיל
    }
}
