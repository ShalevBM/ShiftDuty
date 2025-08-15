using System.Data;
using System.Data.SqlClient;

namespace ShiftDuty.Web.DAL
{
    public class LocationDAL
    {
        private readonly Db _db = new Db();

        public DataTable GetAllActive()
        {
            var cmd = new SqlCommand();
            cmd.CommandText = "SELECT Id, Name FROM Locations WHERE IsActive = 1 ORDER BY Name";
            return _db.ExecQuery(cmd);
        }
    }
}
