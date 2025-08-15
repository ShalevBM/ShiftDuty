using System; // שימוש בסוגים בסיסיים
using System.Configuration; // קריאת מחרוזת חיבור מ-Web.config
using System.Data; // DataTable/CommandType
using System.Data.SqlClient; // SqlConnection/SqlCommand/SqlDataAdapter

namespace ShiftDuty.Web.DAL // מרחב שמות תואם לפרויקט
{
    public class Db // מחלקת עזר לחיבור למסד ולביצוע פקודות
    {
        private readonly string _connStr; // שדה לשמירת מחרוזת החיבור

        public Db() // בנאי המחלקה
        {
            _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // קריאת מחרוזת החיבור מהגדרות
        }

        public SqlConnection Open() // פתיחת החיבור והחזרתו
        {
            var conn = new SqlConnection(_connStr); // יצירת אובייקט חיבור עם המחרוזת
            conn.Open(); // פתיחת החיבור בפועל
            return conn; // החזרת החיבור לשימוש החיצוני
        }

        public int ExecNonQuery(SqlCommand cmd) // להרצת INSERT/UPDATE/DELETE
        {
            using (var conn = Open()) // פתיחת חיבור בהקשר using לסגירה אוטומטית
            {
                cmd.Connection = conn; // הצמדת החיבור לפקודה
                return cmd.ExecuteNonQuery(); // הרצת הפקודה והחזרת מספר שורות שהושפעו
            }
        }

        public object ExecScalar(SqlCommand cmd) // להרצת שאילתא שמחזירה ערך יחיד
        {
            using (var conn = Open()) // פתיחת חיבור
            {
                cmd.Connection = conn; // הצמדת החיבור לפקודה
                return cmd.ExecuteScalar(); // החזרת הערך הראשון בעמודה הראשונה
            }
        }

        public DataTable ExecQuery(SqlCommand cmd) // להרצת SELECT והחזרת טבלה
        {
            using (var conn = Open()) // פתיחת חיבור
            {
                cmd.Connection = conn; // הצמדת חיבור לפקודה
                using (var da = new SqlDataAdapter(cmd)) // DataAdapter למילוי טבלה
                {
                    var dt = new DataTable(); // טבלה ריקה לתוצאה
                    da.Fill(dt); // מילוי הטבלה מהשאילתא
                    return dt; // החזרת הטבלה למתקשר
                }
            }
        }
    }
}
