using System.Data; // DataTable
using ShiftDuty.Web.DAL; // DAL

namespace ShiftDuty.Web.BLL // BLL
{
    public class SettingsBL // לוגיקה להגדרות
    {
        private readonly SettingsDAL _dal = new SettingsDAL(); // DAL

        public DataTable List() // כל ההגדרות
        {
            return _dal.GetAll(); // DAL
        }

        public void Set(string key, string value) // שמירה/עדכון הגדרה
        {
            _dal.Set(key, value); // DAL
        }
    }
}
