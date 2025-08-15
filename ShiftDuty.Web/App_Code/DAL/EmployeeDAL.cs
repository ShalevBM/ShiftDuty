using System; // Guid/DateTime
using System.Data; // DataTable
using System.Data.SqlClient; // SqlCommand/SqlParameter

namespace ShiftDuty.Web.DAL // אותו namespace
{
    public class EmployeeDAL // מחלקת DAL עבור טבלת Employees
    {
        private readonly Db _db = new Db(); // מופע מחלקת Db לעבודה מול מסד הנתונים

        public DataTable GetAll() // שליפת כל העובדים
        {
            var cmd = new SqlCommand("SELECT e.*, d.Name AS DepartmentName, r.Name AS RoleName FROM Employees e LEFT JOIN Departments d ON d.Id=e.DepartmentId LEFT JOIN Roles r ON r.Id=e.RoleId ORDER BY e.FullName"); // שאילתת SELECT עם הצטרפות
            return _db.ExecQuery(cmd); // החזרת התוצאה כטבלה
        }

        public DataTable GetById(Guid id) // שליפת עובד לפי מזהה
        {
            var cmd = new SqlCommand("SELECT * FROM Employees WHERE Id=@Id"); // שאילתת בחירה לפי Id
            cmd.Parameters.AddWithValue("@Id", id); // פרמטר מאובטח ל-Id
            return _db.ExecQuery(cmd); // החזרת הטבלה (שורה בודדת צפויה)
        }

        public int Insert(string fullName, string phone, string email, Guid? departmentId, Guid? roleId, DateTime? hireDate, bool isActive, string notes) // הוספת עובד חדש
        {
            var cmd = new SqlCommand(@"INSERT INTO Employees
                (Id, FullName, Phone, Email, DepartmentId, RoleId, HireDate, IsActive, Notes)
                VALUES (NEWID(), @FullName, @Phone, @Email, @DepartmentId, @RoleId, @HireDate, @IsActive, @Notes)"); // שאילתת INSERT עם NEWID

            cmd.Parameters.AddWithValue("@FullName", (object)fullName ?? DBNull.Value); // שם מלא
            cmd.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value); // טלפון
            cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value); // אימייל
            cmd.Parameters.AddWithValue("@DepartmentId", (object)departmentId ?? DBNull.Value); // מחלקה (nullable)
            cmd.Parameters.AddWithValue("@RoleId", (object)roleId ?? DBNull.Value); // תפקיד (nullable)
            cmd.Parameters.AddWithValue("@HireDate", (object)hireDate ?? DBNull.Value); // תאריך תחילה (nullable)
            cmd.Parameters.AddWithValue("@IsActive", isActive); // האם פעיל
            cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value); // הערות

            return _db.ExecNonQuery(cmd); // הרצת השורה והחזרת מספר שורות
        }

        public int Update(Guid id, string fullName, string phone, string email, Guid? departmentId, Guid? roleId, DateTime? hireDate, bool isActive, string notes) // עדכון עובד
        {
            var cmd = new SqlCommand(@"UPDATE Employees
                SET FullName=@FullName, Phone=@Phone, Email=@Email, DepartmentId=@DepartmentId, RoleId=@RoleId, HireDate=@HireDate, IsActive=@IsActive, Notes=@Notes
                WHERE Id=@Id"); // שאילתת UPDATE לפי Id

            cmd.Parameters.AddWithValue("@Id", id); // פרמטר מזהה
            cmd.Parameters.AddWithValue("@FullName", (object)fullName ?? DBNull.Value); // שם מלא
            cmd.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value); // טלפון
            cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value); // אימייל
            cmd.Parameters.AddWithValue("@DepartmentId", (object)departmentId ?? DBNull.Value); // מחלקה
            cmd.Parameters.AddWithValue("@RoleId", (object)roleId ?? DBNull.Value); // תפקיד
            cmd.Parameters.AddWithValue("@HireDate", (object)hireDate ?? DBNull.Value); // תחילה
            cmd.Parameters.AddWithValue("@IsActive", isActive); // פעיל
            cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value); // הערות

            return _db.ExecNonQuery(cmd); // ביצוע העדכון
        }

        public int Delete(Guid id) // מחיקת עובד
        {
            var cmd = new SqlCommand("DELETE FROM Employees WHERE Id=@Id"); // שאילתת DELETE
            cmd.Parameters.AddWithValue("@Id", id); // פרמטר מזהה
            return _db.ExecNonQuery(cmd); // החזרת מספר שורות שנמחקו
        }
    }
}
