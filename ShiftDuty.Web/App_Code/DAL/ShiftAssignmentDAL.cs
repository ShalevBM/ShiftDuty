using System; // טיפוסים בסיסיים
using System.Data; // עבודה עם DataTable
using System.Data.SqlClient; // ADO.NET לחיבור/פקודות SQL
using System.Configuration; // קריאת Connection String מתוך web.config
using ShiftDuty.Web.Models; // שימוש במודל ShiftAssignment

namespace ShiftDuty.Web.DAL // שכבת הגישה למסד הנתונים
{
    public class ShiftAssignmentDAL // מחלקת DAL לשיבוצים
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור למסד

        // בדיקה חד-פעמית (לפי מסד) אם העמודה AssignedBy היא GUID
        private bool AssignedByIsUniqueidentifier()
        {
            const string sql = "SELECT DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='ShiftAssignments' AND COLUMN_NAME='AssignedBy'";
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                object o = cmd.ExecuteScalar();
                string t = o == null ? null : o.ToString();
                return string.Equals(t, "uniqueidentifier", StringComparison.OrdinalIgnoreCase);
            }
        }

        public DataTable GetList() // שליפת רשימת שיבוצים לתצוגה (גריד)
        {
            string sql = @"
IF OBJECT_ID('dbo.v_AssignmentsDetailed') IS NOT NULL
BEGIN
    SELECT 
        AssignmentId  AS Id,           -- מזהה שיבוץ (מאלסים ל-Id שה-UI מצפה)
        ShiftId,                        -- מזהה משמרת
        EmployeeId,                     -- מזהה עובד
        FullName      AS EmployeeName,  -- שם עובד
        ShiftDate,                      -- תאריך משמרת
        TemplateName,                   -- שם תבנית
        StartTime,                      -- שעת התחלה
        EndTime,                        -- שעת סיום
        LocationName,                   -- שם מיקום (אם קיים)
        AssignmentNotes AS Notes,       -- הערות שיבוץ (אליאס אחיד ל-Notes)
        AssignedBy,                     -- מי שיבץ
        AssignedAt     AS AssignedOn    -- זמן שיבוץ (אליאס כדי לשמור תאימות ב-UI)
    FROM dbo.v_AssignmentsDetailed
    ORDER BY ShiftDate DESC, EmployeeName; -- מיון לפי תאריך ואז עובד
END
ELSE
BEGIN
    SELECT 
        sa.Id,                          -- מזהה שיבוץ
        sa.ShiftId,                     -- מזהה משמרת
        sa.EmployeeId,                  -- מזהה עובד
        e.FullName AS EmployeeName,     -- שם עובד
        s.ShiftDate,                    -- תאריך משמרת
        st.Name    AS TemplateName,     -- שם תבנית
        st.StartTime,                   -- שעת התחלה
        st.EndTime,                     -- שעת סיום
        l.Name     AS LocationName,     -- שם מיקום (אם קיים)
        sa.Notes,                       -- הערות
        sa.AssignedBy,                  -- מי שיבץ
        sa.AssignedAt AS AssignedOn     -- זמן שיבוץ (אליאס ל-AssignedOn)
    FROM dbo.ShiftAssignments sa
    INNER JOIN dbo.Shifts s          ON sa.ShiftId   = s.Id   -- צירוף משמרת
    INNER JOIN dbo.Employees e       ON sa.EmployeeId = e.Id  -- צירוף עובד
    INNER JOIN dbo.ShiftTemplates st ON s.TemplateId  = st.Id -- צירוף תבנית
    LEFT  JOIN dbo.Locations l       ON s.LocationId  = l.Id  -- צירוף מיקום (אופציונלי)
    ORDER BY s.ShiftDate DESC, e.FullName;                    -- מיון
END"; // סוף SQL

            using (var con = new SqlConnection(_connStr)) // פתיחת חיבור לפי המחרוזת
            using (var da = new SqlDataAdapter(sql, con)) // דאפטר לשליפה לתוך DataTable
            {
                var dt = new DataTable(); // יצירת טבלה בזיכרון
                da.Fill(dt); // מילוי הטבלה מתוצאות השאילתה
                return dt; // החזרת הטבלה לשכבה הקוראת
            }
        }

        public DataTable GetById(Guid id) // שליפת שיבוץ בודד לפי מזהה לעריכה
        {
            string sql = @"
IF OBJECT_ID('dbo.v_AssignmentsDetailed') IS NOT NULL
BEGIN
    SELECT 
        AssignmentId AS Id,             -- מזהה שיבוץ
        ShiftId,                         -- מזהה משמרת
        EmployeeId,                      -- מזהה עובד
        AssignmentNotes AS Notes,        -- הערות
        AssignedBy,                      -- מי שיבץ
        AssignedAt   AS AssignedOn       -- זמן שיבוץ (אליאס ל-AssignedOn)
    FROM dbo.v_AssignmentsDetailed
    WHERE AssignmentId = @Id;           -- סינון לפי מזהה
END
ELSE
BEGIN
    SELECT Id, ShiftId, EmployeeId, Notes, AssignedBy, AssignedAt AS AssignedOn -- שדות מהטבלה הישירה
    FROM dbo.ShiftAssignments
    WHERE Id = @Id;                      -- סינון לפי מזהה
END"; // סוף SQL

            using (var con = new SqlConnection(_connStr)) // פתיחת חיבור
            using (var cmd = new SqlCommand(sql, con)) // יצירת פקודת SQL עם פרמטר
            using (var da = new SqlDataAdapter(cmd)) // דאפטר לשליפה
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id; // פרמטר מזהה
                var dt = new DataTable(); // יצירת טבלה בזיכרון
                da.Fill(dt); // מילוי התוצאות
                return dt; // החזרה למעלה
            }
        }

        public int Insert(ShiftAssignment a) // מחזיר 1 אם הוסף, 0 אם כבר קיים, ‎-1 לשגיאה לא צפויה
        {
            // SQL שמכניס רק אם לא קיימת רשומה עם אותו (ShiftId, EmployeeId)
            string sql = @"
IF NOT EXISTS (
    SELECT 1
    FROM dbo.ShiftAssignments
    WHERE ShiftId = @ShiftId AND EmployeeId = @EmployeeId
)
BEGIN
    INSERT INTO dbo.ShiftAssignments
        (Id, ShiftId, EmployeeId, Notes, AssignedBy, AssignedAt)
    VALUES
        (@Id, @ShiftId, @EmployeeId, @Notes, @AssignedBy, @AssignedAt);
    SELECT 1; -- בוצעה הוספה
END
ELSE
BEGIN
    SELECT 0; -- כבר קיים, לא הוספנו
END";

            using (var con = new SqlConnection(_connStr)) // יצירת חיבור למסד
            using (var cmd = new SqlCommand(sql, con))    // בניית פקודת SQL
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = a.Id;               // מזהה רשומה
                cmd.Parameters.Add("@ShiftId", SqlDbType.UniqueIdentifier).Value = a.ShiftId;     // מזהה משמרת
                cmd.Parameters.Add("@EmployeeId", SqlDbType.UniqueIdentifier).Value = a.EmployeeId; // מזהה עובד

                // Notes (ללא null-propagation)
                if (string.IsNullOrWhiteSpace(a.Notes))
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = DBNull.Value;   // NULL
                else
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = a.Notes.Trim();  // ערך

                // AssignedBy כ‑NVARCHAR(100) בהוספה (ללא null-propagation)
                if (string.IsNullOrWhiteSpace(a.AssignedBy))
                    cmd.Parameters.Add("@AssignedBy", SqlDbType.NVarChar, 100).Value = DBNull.Value; // NULL
                else
                    cmd.Parameters.Add("@AssignedBy", SqlDbType.NVarChar, 100).Value = a.AssignedBy.Trim(); // ערך

                cmd.Parameters.Add("@AssignedAt", SqlDbType.DateTime).Value = a.AssignedAt;       // תאריך שיבוץ

                con.Open(); // פתיחת חיבור
                try
                {
                    object resultObj = cmd.ExecuteScalar();                       // 1/0 מה‑SQL
                    int result = (resultObj == null) ? -1 : Convert.ToInt32(resultObj); // המרה בטוחה
                    return result;                                                // החזרת סטטוס
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2601 || ex.Number == 2627) return 0;         // כפילות – חזרה 0
                    throw;                                                        // אחרות – להרים חריגה
                }
            }
        }

        public int Update(ShiftAssignment a) // 1 עודכן, 0 כפילות, -1 לא נמצא
        {
            string sql = @"
IF NOT EXISTS (
    SELECT 1
    FROM dbo.ShiftAssignments
    WHERE ShiftId = @ShiftId
      AND EmployeeId = @EmployeeId
      AND Id <> @Id
)
BEGIN
    UPDATE dbo.ShiftAssignments
    SET
        ShiftId    = @ShiftId,
        EmployeeId = @EmployeeId,
        Notes      = @Notes,
        AssignedBy = @AssignedBy,
        AssignedAt = @AssignedAt
    WHERE Id = @Id;

    SELECT CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE -1 END; -- 1=עודכן, -1=Id לא נמצא
END
ELSE
BEGIN
    SELECT 0; -- קיימת רשומה אחרת עם אותו (ShiftId,EmployeeId)
END";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = a.Id;
                cmd.Parameters.Add("@ShiftId", SqlDbType.UniqueIdentifier).Value = a.ShiftId;
                cmd.Parameters.Add("@EmployeeId", SqlDbType.UniqueIdentifier).Value = a.EmployeeId;

                // Notes
                if (string.IsNullOrWhiteSpace(a.Notes))
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, -1).Value = DBNull.Value;
                else
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, -1).Value = a.Notes.Trim();

                // AssignedBy – תמיכה ב‑GUID או טקסט לפי סכימה בפועל
                if (AssignedByIsUniqueidentifier())
                {
                    Guid g;
                    if (Guid.TryParse(a.AssignedBy, out g))
                        cmd.Parameters.Add("@AssignedBy", SqlDbType.UniqueIdentifier).Value = g;
                    else
                        cmd.Parameters.Add("@AssignedBy", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(a.AssignedBy))
                        cmd.Parameters.Add("@AssignedBy", SqlDbType.NVarChar, 100).Value = DBNull.Value;
                    else
                        cmd.Parameters.Add("@AssignedBy", SqlDbType.NVarChar, 100).Value = a.AssignedBy.Trim();
                }

                cmd.Parameters.Add("@AssignedAt", SqlDbType.DateTime).Value = a.AssignedAt;

                con.Open();
                object resultObj = cmd.ExecuteScalar();                // קבלת 1/0/-1
                return (resultObj == null) ? -1 : Convert.ToInt32(resultObj);
            }
        }

        public void Delete(Guid id) // מחיקת שיבוץ לפי מזהה
        {
            const string sql = @"DELETE FROM dbo.ShiftAssignments WHERE Id = @Id";

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = id;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
