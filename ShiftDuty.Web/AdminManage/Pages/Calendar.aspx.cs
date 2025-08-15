using System; // טיפוסים ותאריכים
using System.Configuration; // קריאת קונפיג
using System.Data; // DataTable/SqlDbType/AsEnumerable
using System.Data.SqlClient; // ADO.NET (פולבק)
using System.Text; // StringBuilder לבניית HTML
using ShiftDuty.Web.Security; // בקרת גישה
using System.Net.Http; // HttpClient
using Newtonsoft.Json.Linq; // JObject/JArray
using System.Linq; // LINQ על DataTable
using System.Globalization; // פורמטי תאריך

namespace ShiftDuty.Web.AdminManage.Pages // חייב להתאים ל-Inherits
{
    public partial class Calendar : System.Web.UI.Page // דף לוח שנה
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור DB

        protected void Page_Load(object sender, EventArgs e) // טעינת דף
        {
            Auth.RequireLogin(this); // רק משתמש מחובר

            if (!IsPostBack) // טעינה ראשונה בלבד
            {
                DateTime now = DateTime.Today; // היום
                DateTime first = new DateTime(now.Year, now.Month, 1); // 1 בחודש
                hfYear.Value = first.Year.ToString(); // שנה בשדה חבוי
                hfMonth.Value = first.Month.ToString(); // חודש בשדה חבוי

                BindEmployees(); // DDL עובדים
                BindLocations(); // DDL מיקומים
                BindCalendar();  // בניית לוח + חגים
            }
        }

        private void BindEmployees() // טעינת עובדים
        {
            string sql = "SELECT Id, FullName FROM dbo.Employees ORDER BY FullName";
            var dt = new DataTable();
            using (var con = new SqlConnection(_connStr))
            using (var da = new SqlDataAdapter(sql, con))
            { da.Fill(dt); }

            ddlEmployee.DataSource = dt;
            ddlEmployee.DataTextField = "FullName";
            ddlEmployee.DataValueField = "Id";
            ddlEmployee.DataBind();
            ddlEmployee.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- כל העובדים --", ""));
        }

        private void BindLocations() // טעינת מיקומים
        {
            string sql = @"
IF OBJECT_ID('dbo.Locations') IS NOT NULL
    SELECT Id, Name FROM dbo.Locations ORDER BY Name
ELSE
    SELECT CAST(NULL AS UNIQUEIDENTIFIER) AS Id, CAST(N'' AS NVARCHAR(100)) AS Name WHERE 1=0";

            var dt = new DataTable();
            using (var con = new SqlConnection(_connStr))
            using (var da = new SqlDataAdapter(sql, con))
            { da.Fill(dt); }

            ddlLocation.DataSource = dt;
            ddlLocation.DataTextField = "Name";
            ddlLocation.DataValueField = "Id";
            ddlLocation.DataBind();
            ddlLocation.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- כל המיקומים --", ""));
        }

        private void BindCalendar() // בניית הלוח לחודש + הזרקת חגים לתאים
        {
            try
            {
                int year = Convert.ToInt32(hfYear.Value);
                int month = Convert.ToInt32(hfMonth.Value);
                DateTime firstOfMonth = new DateTime(year, month, 1);
                DateTime firstNextMonth = firstOfMonth.AddMonths(1);

                lblMonthTitle.Text = firstOfMonth.ToString("MMMM yyyy", new CultureInfo("he-IL"));

                Guid? empId = null; Guid tmp;
                if (!string.IsNullOrEmpty(ddlEmployee.SelectedValue) && Guid.TryParse(ddlEmployee.SelectedValue, out tmp))
                    empId = tmp;

                Guid? locId = null;
                if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && Guid.TryParse(ddlLocation.SelectedValue, out tmp))
                    locId = tmp;

                // חגים לכל השנה (תמיד, בלי קשר לחודש)
                DataTable holidays = GetHolidaysViaApi(firstOfMonth.Year);

                // שיבוצים (API עם פולבק ל-DB)
                DataTable dtApi = GetAssignmentsViaApi(firstOfMonth, firstNextMonth, empId, locId);
                int apiCount = dtApi?.Rows.Count ?? 0;
                DataTable dt = (apiCount > 0) ? dtApi : GetAssignmentsFromDb(firstOfMonth, firstNextMonth, empId, locId);

                // בניית לוח עם חגים משולבים בתאים
                string html = BuildMonthTable(firstOfMonth, dt ?? new DataTable(), holidays ?? new DataTable());

                phCalendar.Controls.Clear();
                phCalendar.Controls.Add(new System.Web.UI.LiteralControl(html));

                if (apiCount > 0) ShowMsg($"נטענו {apiCount} שיבוצים מה‑API.", "success");
                else if ((dt?.Rows.Count ?? 0) > 0) ShowMsg($"ה‑API החזיר 0, נטענו {dt.Rows.Count} שיבוצים מה‑DB.", "warning");
                else ShowMsg("אין שיבוצים בטווח החודש הנוכחי.", "info");
            }
            catch (Exception ex)
            {
                ShowMsg("שגיאה בבניית הלוח: " + ex.Message, "danger");
            }
        }

        // =================== API: חגים ===================

        private DataTable CreateHolidaysSchema() // סכימת טבלת חגים
        {
            var dt = new DataTable();
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("LocalName", typeof(string));
            return dt;
        }

        private DataTable GetHolidaysViaApi(int year) // כל חודי השנה (ללא תלות בחודש)
        {
            var dt = CreateHolidaysSchema();

            string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "http://localhost:56160";
            string apiKey = ConfigurationManager.AppSettings["ApiKey"] ?? "super-secret-key-CHANGE-ME";

            var uriBuilder = new UriBuilder(new Uri(new Uri(baseUrl.TrimEnd('/')), "/api/holidays"));
            var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);
            qs["year"] = year.ToString();
            qs["country"] = "IL";
            uriBuilder.Query = qs.ToString();

            try
            {
                using (var http = new HttpClient())
                {
                    http.Timeout = TimeSpan.FromSeconds(20);
                    http.DefaultRequestHeaders.TryAddWithoutValidation("X-Api-Key", apiKey);

                    var resp = http.GetAsync(uriBuilder.Uri).Result;
                    if (!resp.IsSuccessStatusCode) return dt;

                    var json = resp.Content.ReadAsStringAsync().Result;
                    if (string.IsNullOrWhiteSpace(json)) return dt;

                    JToken root;
                    try { root = JToken.Parse(json); } catch { return dt; }

                    JArray items = root as JArray;
                    if (items == null && root is JObject obj)
                        items = (obj["items"] as JArray) ?? (obj["data"] as JArray) ?? (obj["results"] as JArray);

                    if (items == null) return dt;

                    foreach (var it in items)
                    {
                        var row = dt.NewRow();

                        DateTime d;
                        var dateTok = it["date"] ?? it["Date"];
                        if (dateTok != null && TryParseApiDate(dateTok.ToString(), out d))
                            row["Date"] = d.Date;
                        else
                            row["Date"] = DBNull.Value;

                        row["Name"] = it["name"]?.ToString() ?? it["Name"]?.ToString() ?? "";
                        row["LocalName"] = it["localName"]?.ToString() ?? it["LocalName"]?.ToString() ?? "";

                        dt.Rows.Add(row);
                    }
                }
            }
            catch { return dt; }

            return dt;
        }

        // =================== API: שיבוצים ===================

        private DataTable GetAssignmentsViaApi(DateTime from, DateTime to, Guid? employeeId, Guid? locationId)
        {
            var dt = CreateAssignmentsSchema();

            string baseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "http://localhost:56160";
            string apiKey = ConfigurationManager.AppSettings["ApiKey"] ?? "super-secret-key-CHANGE-ME";

            string fromStr = from.ToString("yyyy-MM-dd");
            string toStr = to.ToString("yyyy-MM-dd");

            var uriBuilder = new UriBuilder(new Uri(new Uri(baseUrl.TrimEnd('/')), "/api/assignments"));
            var qs = System.Web.HttpUtility.ParseQueryString(string.Empty);
            qs["from"] = fromStr;
            qs["to"] = toStr;
            if (employeeId.HasValue) qs["employeeId"] = employeeId.Value.ToString();
            if (locationId.HasValue) qs["locationId"] = locationId.Value.ToString();
            uriBuilder.Query = qs.ToString();

            try
            {
                using (var http = new HttpClient())
                {
                    http.Timeout = TimeSpan.FromSeconds(20);
                    http.DefaultRequestHeaders.TryAddWithoutValidation("X-Api-Key", apiKey);

                    var resp = http.GetAsync(uriBuilder.Uri).Result;
                    if (!resp.IsSuccessStatusCode) return dt;

                    var json = resp.Content.ReadAsStringAsync().Result;
                    if (string.IsNullOrWhiteSpace(json)) return dt;

                    JToken root;
                    try { root = JToken.Parse(json); } catch { return dt; }

                    JArray items = root as JArray;
                    if (items == null && root is JObject obj)
                        items = (obj["items"] as JArray) ?? (obj["data"] as JArray) ?? (obj["results"] as JArray);

                    if (items == null) return dt;

                    foreach (var it in items)
                    {
                        var row = dt.NewRow();

                        Guid gid;
                        row["AssignmentId"] = Guid.TryParse(it["AssignmentId"]?.ToString(), out gid) ? (object)gid : Guid.Empty;

                        DateTime shiftDate = default(DateTime);
                        var dateTok = it["ShiftDate"] ?? it["Date"];
                        if (dateTok != null && TryParseApiDate(dateTok.ToString(), out shiftDate))
                            row["ShiftDate"] = shiftDate.Date;
                        else
                            row["ShiftDate"] = DBNull.Value;

                        row["StartTime"] = ParseTimeToTimeSpan(it["StartTime"]?.ToString()) ?? (object)DBNull.Value;
                        row["EndTime"] = ParseTimeToTimeSpan(it["EndTime"]?.ToString()) ?? (object)DBNull.Value;

                        row["EmployeeName"] = it["EmployeeName"]?.ToString() ?? "";
                        Guid empGuid; row["EmployeeId"] = Guid.TryParse(it["EmployeeId"]?.ToString(), out empGuid) ? (object)empGuid : DBNull.Value;

                        row["TemplateName"] = it["TemplateName"]?.ToString() ?? "";

                        row["LocationName"] = it["LocationName"]?.ToString() ?? "";
                        Guid locGuid; row["LocationId"] = Guid.TryParse(it["LocationId"]?.ToString(), out locGuid) ? (object)locGuid : DBNull.Value;

                        dt.Rows.Add(row);
                    }
                }
            }
            catch { return dt; }

            return dt;
        }

        private DataTable CreateAssignmentsSchema() // סכימת טבלת שיבוצים
        {
            var dt = new DataTable();
            dt.Columns.Add("AssignmentId", typeof(Guid));
            dt.Columns.Add("ShiftDate", typeof(DateTime));
            dt.Columns.Add("StartTime", typeof(TimeSpan));
            dt.Columns.Add("EndTime", typeof(TimeSpan));
            dt.Columns.Add("EmployeeName", typeof(string));
            dt.Columns.Add("EmployeeId", typeof(Guid));
            dt.Columns.Add("TemplateName", typeof(string));
            dt.Columns.Add("LocationName", typeof(string));
            dt.Columns.Add("LocationId", typeof(Guid));
            return dt;
        }

        private TimeSpan? ParseTimeToTimeSpan(string s) // המרת מחרוזת לשעת TimeSpan
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            TimeSpan ts; if (TimeSpan.TryParse(s, out ts)) return ts;
            DateTime dt; if (DateTime.TryParse(s, out dt)) return dt.TimeOfDay;
            return null;
        }

        // ======== עזר לפרסינג תאריכים (משותף לחגים ולשיבוצים) ========

        private bool TryParseApiDate(string s, out DateTime dt) // ISO/epoch
        {
            dt = default(DateTime);
            if (string.IsNullOrWhiteSpace(s)) return false;

            if (TryParseEpoch(s, out dt)) return true;

            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dt)) return true;
            if (DateTime.TryParse(s, new CultureInfo("he-IL"), DateTimeStyles.AssumeLocal, out dt)) return true;

            string[] formats = {
                "yyyy-MM-dd",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-ddTHH:mm:ssZ",
                "yyyy-MM-ddTHH:mm:ss.fff",
                "yyyy-MM-ddTHH:mm:ss.fffZ"
            };
            return DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dt);
        }

        private bool TryParseEpoch(string s, out DateTime dt) // epoch sec/ms
        {
            dt = default(DateTime);
            long n; if (!long.TryParse(s, out n)) return false;

            if (n > 100000000000) dt = DateTimeOffset.FromUnixTimeMilliseconds(n).LocalDateTime; // ms
            else if (n > 1000000000) dt = DateTimeOffset.FromUnixTimeSeconds(n).LocalDateTime;   // sec
            else return false;

            return true;
        }

        // =================== DB (Fallback) ===================

        private bool ViewExists(string schemaDotName)
        {
            const string sql = "SELECT CASE WHEN OBJECT_ID(@v,'V') IS NULL THEN 0 ELSE 1 END";
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@v", SqlDbType.NVarChar, 256).Value = schemaDotName;
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        private bool ViewHasColumn(string schemaDotName, string columnName)
        {
            const string sql = @"
SELECT CASE WHEN EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(@v,'V') AND name = @col
) THEN 1 ELSE 0 END";
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@v", SqlDbType.NVarChar, 256).Value = schemaDotName;
                cmd.Parameters.Add("@col", SqlDbType.NVarChar, 128).Value = columnName;
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        private DataTable GetAssignmentsFromDb(DateTime from, DateTime to, Guid? employeeId, Guid? locationId)
        {
            var dt = new DataTable();
            string sql;

            bool viewExists = ViewExists("dbo.v_AssignmentsDetailed");
            bool viewHasLocationId = viewExists && ViewHasColumn("dbo.v_AssignmentsDetailed", "LocationId");

            if (viewExists && viewHasLocationId)
            {
                sql = @"
SELECT 
    AssignmentId,
    ShiftDate,
    StartTime,
    EndTime,
    FullName     AS EmployeeName,
    EmployeeId,
    TemplateName,
    LocationName,
    LocationId
FROM dbo.v_AssignmentsDetailed
WHERE ShiftDate >= @From AND ShiftDate < @To
  AND (@EmployeeId IS NULL OR EmployeeId = @EmployeeId)
  AND (@LocationId IS NULL OR LocationId  = @LocationId)
ORDER BY ShiftDate, StartTime, EmployeeName;";
            }
            else if (viewExists)
            {
                sql = @"
SELECT 
    AssignmentId,
    ShiftDate,
    StartTime,
    EndTime,
    FullName     AS EmployeeName,
    EmployeeId,
    TemplateName,
    LocationName,
    CAST(NULL AS UNIQUEIDENTIFIER) AS LocationId
FROM dbo.v_AssignmentsDetailed
WHERE ShiftDate >= @From AND ShiftDate < @To
  AND (@EmployeeId IS NULL OR EmployeeId = @EmployeeId)
ORDER BY ShiftDate, StartTime, EmployeeName;";
            }
            else
            {
                sql = @"
SELECT 
    sa.Id        AS AssignmentId,
    s.ShiftDate  AS ShiftDate,
    st.StartTime AS StartTime,
    st.EndTime   AS EndTime,
    e.FullName   AS EmployeeName,
    e.Id         AS EmployeeId,
    st.Name      AS TemplateName,
    l.Name       AS LocationName,
    s.LocationId AS LocationId
FROM dbo.ShiftAssignments sa
INNER JOIN dbo.Shifts s          ON sa.ShiftId = s.Id
INNER JOIN dbo.Employees e       ON sa.EmployeeId = e.Id
INNER JOIN dbo.ShiftTemplates st ON s.TemplateId = st.Id
LEFT  JOIN dbo.Locations l       ON s.LocationId = l.Id
WHERE s.ShiftDate >= @From AND s.ShiftDate < @To
  AND (@EmployeeId IS NULL OR sa.EmployeeId = @EmployeeId)
  AND (@LocationId IS NULL OR s.LocationId = @LocationId)
ORDER BY s.ShiftDate, st.StartTime, e.FullName;";
            }

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@From", SqlDbType.Date).Value = from.Date;
                cmd.Parameters.Add("@To", SqlDbType.Date).Value = to.Date;

                if (employeeId.HasValue) cmd.Parameters.Add("@EmployeeId", SqlDbType.UniqueIdentifier).Value = employeeId.Value;
                else cmd.Parameters.Add("@EmployeeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;

                if (locationId.HasValue) cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId.Value;
                else cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;

                da.Fill(dt);
            }

            return dt;
        }

        // =================== UI ===================

        private static string AsTimeHHmm(object val)
        {
            if (val == null || val == DBNull.Value) return "";
            if (val is TimeSpan ts) return ts.ToString(@"hh\:mm");
            if (val is DateTime dt) return dt.ToString("HH:mm");
            if (TimeSpan.TryParse(val.ToString(), out var ts2)) return ts2.ToString(@"hh\:mm");
            if (DateTime.TryParse(val.ToString(), out var dt2)) return dt2.ToString("HH:mm");
            return "";
        }

        private string BuildMonthTable(DateTime firstOfMonth, DataTable dt, DataTable holidays) // לוח + חגים בתאים
        {
            int daysInMonth = DateTime.DaysInMonth(firstOfMonth.Year, firstOfMonth.Month);
            DateTime lastOfMonth = new DateTime(firstOfMonth.Year, firstOfMonth.Month, daysInMonth);

            int offsetToSunday = (int)firstOfMonth.DayOfWeek; // Sunday=0
            DateTime gridStart = firstOfMonth.AddDays(-offsetToSunday);

            int offsetToSaturday = 6 - (int)lastOfMonth.DayOfWeek;
            DateTime gridEnd = lastOfMonth.AddDays(offsetToSaturday);

            // Lookup מהיר של חגים לפי תאריך (Date.Date)
            var holidayLookup = (holidays ?? new DataTable()).AsEnumerable()
                .Where(r => !r.IsNull("Date"))
                .GroupBy(r => r.Field<DateTime>("Date").Date)
                .ToDictionary(g => g.Key, g => g.ToList());

            var sb = new StringBuilder();

            sb.Append("<table class='table table-bordered table-sm calendar'>");
            sb.Append("<thead><tr>");
            sb.Append("<th class='text-center'>א'</th>");
            sb.Append("<th class='text-center'>ב'</th>");
            sb.Append("<th class='text-center'>ג'</th>");
            sb.Append("<th class='text-center'>ד'</th>");
            sb.Append("<th class='text-center'>ה'</th>");
            sb.Append("<th class='text-center'>ו'</th>");
            sb.Append("<th class='text-center'>ש'</th>");
            sb.Append("</tr></thead><tbody>");

            bool hasDate = dt.Columns.Contains("ShiftDate");
            bool hasStart = dt.Columns.Contains("StartTime");
            bool hasEnd = dt.Columns.Contains("EndTime");

            DateTime d = gridStart;
            while (d <= gridEnd)
            {
                sb.Append("<tr>");
                for (int col = 0; col < 7; col++)
                {
                    bool inMonth = (d.Month == firstOfMonth.Month);
                    string tdClass = inMonth ? "" : "bg-light";

                    sb.Append("<td class='" + tdClass + "' style='vertical-align: top;'>");
                    sb.Append("<div class='d-flex justify-content-between'>");
                    sb.Append("<strong>" + d.Day + "</strong>");
                    sb.Append("</div>");

                    // חגים — תמיד, גם מחוץ לחודש
                    if (holidayLookup.TryGetValue(d.Date, out var dayHolidays))
                    {
                        foreach (var hr in dayHolidays)
                        {
                            string name = Server.HtmlEncode(Convert.ToString(hr["Name"]));
                            string local = Server.HtmlEncode(Convert.ToString(hr["LocalName"]));
                            string display = string.IsNullOrEmpty(local) ? name : (name + " (" + local + ")");
                            sb.Append("<div class='badge badge-warning d-block text-left mb-1'>🎉 " + display + "</div>");
                        }
                    }

                    // שיבוצים — רק לימי החודש הנוכחי
                    if (inMonth && hasDate)
                    {
                        DateTime dayStart = d.Date;
                        DateTime dayEnd = d.Date.AddDays(1);

                        var dayRows = dt.AsEnumerable()
                                        .Where(r => !r.IsNull("ShiftDate") &&
                                                    r.Field<DateTime>("ShiftDate").Date >= dayStart &&
                                                    r.Field<DateTime>("ShiftDate").Date < dayEnd)
                                        .OrderBy(r => (hasStart && !r.IsNull("StartTime")) ? r.Field<TimeSpan>("StartTime") : TimeSpan.Zero)
                                        .ThenBy(r => r.Field<string>("EmployeeName") ?? "")
                                        .ToList();

                        if (dayRows.Count == 0)
                        {
                            sb.Append("<div class='text-muted small'>אין שיבוצים</div>");
                        }
                        else
                        {
                            foreach (var r in dayRows)
                            {
                                string emp = Convert.ToString(r["EmployeeName"]);
                                string tpl = Convert.ToString(r["TemplateName"]);
                                string loc = Convert.ToString(r["LocationName"]);
                                string start = hasStart ? AsTimeHHmm(r["StartTime"]) : "";
                                string end = hasEnd ? AsTimeHHmm(r["EndTime"]) : "";

                                sb.Append("<div class='badge badge-info d-block text-left mb-1' style='white-space: normal;'>");
                                sb.Append("<div><strong>" + Server.HtmlEncode(emp) + "</strong></div>");
                                sb.Append("<div class='small'>" + Server.HtmlEncode(tpl) + " " + start + "-" + end + "</div>");
                                if (!string.IsNullOrEmpty(loc))
                                    sb.Append("<div class='small text-muted'>" + Server.HtmlEncode(loc) + "</div>");
                                sb.Append("</div>");
                            }
                        }
                    }

                    sb.Append("</td>");
                    d = d.AddDays(1);
                }
                sb.Append("</tr>");
            }

            sb.Append("</tbody></table>");
            return sb.ToString();
        }

        // === ניווט/סינון ===
        protected void btnPrev_Click(object sender, EventArgs e)
        {
            int year = Convert.ToInt32(hfYear.Value);
            int month = Convert.ToInt32(hfMonth.Value);
            DateTime first = new DateTime(year, month, 1).AddMonths(-1);
            hfYear.Value = first.Year.ToString();
            hfMonth.Value = first.Month.ToString();
            BindCalendar();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            int year = Convert.ToInt32(hfYear.Value);
            int month = Convert.ToInt32(hfMonth.Value);
            DateTime first = new DateTime(year, month, 1).AddMonths(1);
            hfYear.Value = first.Year.ToString();
            hfMonth.Value = first.Month.ToString();
            BindCalendar();
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            BindCalendar();
        }

        private void ShowMsg(string text, string type)
        {
            lblMsg.Text = "<div class='alert alert-" + type + " mb-3'>" +
                          Server.HtmlEncode(text) + "</div>";
        }
    }
}
