using System; // Guid
using System.Data.SqlClient; // SqlCommand

namespace ShiftDuty.Web.DAL // namespace עקבי
{
    public class AuditLogDAL // DAL ללוג פעולות
    {
        private readonly Db _db = new Db(); // גישה למסד

        public int Insert(string entityName, string entityId, string action, Guid? performedBy, string details) // כתיבת לוג
        {
            var cmd = new SqlCommand(@"INSERT INTO AuditLogs (EntityName, EntityId, Action, PerformedBy, Details)
                                       VALUES (@EName, @EId, @Act, @By, @Det)"); // INSERT
            cmd.Parameters.AddWithValue("@EName", entityName ?? (object)DBNull.Value); // שם ישות
            cmd.Parameters.AddWithValue("@EId", (object)entityId ?? DBNull.Value); // מזהה ישות טקסטואלי
            cmd.Parameters.AddWithValue("@Act", action ?? (object)DBNull.Value); // פעולה
            cmd.Parameters.AddWithValue("@By", (object)performedBy ?? DBNull.Value); // מבצע
            cmd.Parameters.AddWithValue("@Det", (object)details ?? DBNull.Value); // פרטים
            return _db.ExecNonQuery(cmd); // ביצוע
        }
    }
}
