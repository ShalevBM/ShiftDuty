using System; // טיפוסים בסיסיים
using System.Collections.Generic; // רשימות
using System.Configuration; // Web.config
using System.Data; // ADO.NET
using System.Data.SqlClient; // SQL Server
using System.Linq; // LINQ
using System.Web.Http; // Web API 2
using ShiftDuty.Api.Infrastructure; // ApiKeyAttribute, JsonExceptionFilter
using System.Runtime.Caching; // MemoryCache
using System.Net.Http; // HttpClient
using Newtonsoft.Json.Linq; // JObject/JArray

namespace ShiftDuty.Api.Controllers // מרחב שמות
{
    [ApiKey] // דרישת X-Api-Key
    [JsonExceptionFilter] // החזרת שגיאות JSON
    [RoutePrefix("api/holidays")] // בסיס כתובת
    public class HolidaysController : ApiController // בקר
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["ShiftDutyConn"].ConnectionString; // מחרוזת חיבור
        private static readonly ObjectCache _cache = MemoryCache.Default; // קאש תהליכי
        private const string CachePrefix = "holidays:"; // קידומת קאש

        // ה-resource_id שסיפקת (או מה-Web.config אם קיים שם)
        private readonly string _resourceId = ConfigurationManager.AppSettings["HolidaysIL_ResourceId"]
                                              ?? "67492cda-b36e-45f4-9ed1-0471af297e8b"; // ברירת מחדל

        // DTO פנימי לאובייקט חג
        public class HolidayDto
        {
            public Guid Id { get; set; } // GUID
            public string Country { get; set; } // "IL"
            public DateTime Date { get; set; } // תאריך החג (ניקח HolidayStart)
            public string LocalName { get; set; } // Name
            public string EnglishName { get; set; } // אין בעמודות – נשאיר null
            public bool IsPublic { get; set; } // לא קיים בעמודות – נקבע false כברירת מחדל
            public string Region { get; set; } // אין – נשאיר null
            public int Year { get; set; } // השנה מתוך Date
        }

        // GET /api/holidays?year=2025&country=IL&refresh=1
        [HttpGet, Route("")]
        public IHttpActionResult GetByYear(int year, string country = "IL", bool refresh = false) // שליפה לפי שנה
        {
            if (year < 1900 || year > 2100) return BadRequest("year out of range"); // ולידציה

            string cacheKey = $"{CachePrefix}{country}:{year}"; // מפתח קאש
            if (!refresh) // אם לא ביקשו רענון
            {
                var cached = _cache.Get(cacheKey) as List<HolidayDto>; // ניסיון קאש
                if (cached != null) return Ok(cached); // החזרה מהירה
            }

            EnsureHolidaysTable(); // ודא טבלה

            var list = LoadHolidaysFromDb(year, country); // נסה מה-DB
            if (list.Count == 0 || refresh) // אם אין או ריענון
            {
                var ext = FetchFromDataGov(country, year); // משיכה מ-data.gov.il לפי הסכמה שהבאת
                if (ext.Count > 0) // אם יש נתונים
                {
                    SaveHolidaysToDb(country, year, ext); // כתיבה למסד
                    list = LoadHolidaysFromDb(year, country); // שליפה מחדש
                }
                else
                {
                    list = new List<HolidayDto>(); // אין נתונים – נחזיר ריק
                }
            }

            _cache.Set(cacheKey, list, new CacheItemPolicy { AbsoluteExpiration = DateTimeOffset.Now.AddHours(12) }); // קאש

            return Ok(list); // החזרה
        }

        // GET /api/holidays/2025-10-03?country=IL
        [HttpGet, Route("{date:datetime}")]
        public IHttpActionResult GetByDate(DateTime date, string country = "IL") // שליפה לפי תאריך בודד
        {
            EnsureHolidaysTable(); // ודא טבלה
            var list = LoadHolidaysFromDb(date.Year, country) // שליפה לשנה
                .Where(h => h.Date.Date == date.Date) // סינון לתאריך
                .ToList(); // המרה לרשימה
            return Ok(list); // החזרה
        }

        // ---------- DB ----------

        private void EnsureHolidaysTable() // יצירת טבלה אם חסרה
        {
            using (var conn = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.Holidays') IS NULL
BEGIN
    CREATE TABLE dbo.Holidays
    (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Holidays PRIMARY KEY,
        Country NVARCHAR(10) NOT NULL,
        [Date] DATE NOT NULL,
        LocalName NVARCHAR(200) NULL,
        EnglishName NVARCHAR(200) NULL,
        IsPublic BIT NOT NULL CONSTRAINT DF_Holidays_IsPublic DEFAULT(0),
        Region NVARCHAR(50) NULL,
        [Year] INT NOT NULL
    );
    CREATE NONCLUSTERED INDEX IX_Holidays_CountryYear ON dbo.Holidays(Country, [Year]);
    CREATE NONCLUSTERED INDEX IX_Holidays_Date ON dbo.Holidays([Date]);
END
", conn))
            {
                conn.Open(); // פתיחה
                cmd.ExecuteNonQuery(); // ביצוע
            }
        }

        private List<HolidayDto> LoadHolidaysFromDb(int year, string country) // שליפה מה-DB
        {
            var list = new List<HolidayDto>(); // תוצאות
            using (var conn = new SqlConnection(_connStr)) // חיבור
            using (var cmd = new SqlCommand(@"
SELECT Id, Country, [Date], LocalName, EnglishName, IsPublic, Region, [Year]
FROM dbo.Holidays
WHERE Country = @country AND [Year] = @year
ORDER BY [Date] ASC
", conn))
            {
                cmd.Parameters.AddWithValue("@country", country); // פרמטר מדינה
                cmd.Parameters.AddWithValue("@year", year); // פרמטר שנה
                conn.Open(); // פתיחה
                using (var rdr = cmd.ExecuteReader()) // קורא
                {
                    while (rdr.Read()) // מעבר על שורות
                    {
                        list.Add(new HolidayDto // מיפוי
                        {
                            Id = rdr.GetGuid(0), // Id
                            Country = rdr.GetString(1), // Country
                            Date = rdr.GetDateTime(2), // Date
                            LocalName = rdr.IsDBNull(3) ? null : rdr.GetString(3), // LocalName
                            EnglishName = rdr.IsDBNull(4) ? null : rdr.GetString(4), // EnglishName
                            IsPublic = rdr.GetBoolean(5), // IsPublic
                            Region = rdr.IsDBNull(6) ? null : rdr.GetString(6), // Region
                            Year = rdr.GetInt32(7) // Year
                        });
                    }
                }
            }
            return list; // החזרה
        }

        private void SaveHolidaysToDb(string country, int year, List<HolidayDto> items) // כתיבה ל-DB
        {
            using (var conn = new SqlConnection(_connStr)) // חיבור
            {
                conn.Open(); // פתיחה

                using (var del = new SqlCommand(@"DELETE FROM dbo.Holidays WHERE Country = @country AND [Year] = @year;", conn)) // ניקוי שנה קיימת
                {
                    del.Parameters.AddWithValue("@country", country); // מדינה
                    del.Parameters.AddWithValue("@year", year); // שנה
                    del.ExecuteNonQuery(); // מחיקה
                }

                foreach (var h in items) // הוספה
                {
                    using (var ins = new SqlCommand(@"
INSERT INTO dbo.Holidays (Id, Country, [Date], LocalName, EnglishName, IsPublic, Region, [Year])
VALUES (@Id, @Country, @Date, @LocalName, @EnglishName, @IsPublic, @Region, @Year);
", conn))
                    {
                        ins.Parameters.AddWithValue("@Id", h.Id == Guid.Empty ? Guid.NewGuid() : h.Id); // Id
                        ins.Parameters.AddWithValue("@Country", country); // Country
                        ins.Parameters.AddWithValue("@Date", h.Date.Date); // Date
                        ins.Parameters.AddWithValue("@LocalName", (object)h.LocalName ?? DBNull.Value); // LocalName
                        ins.Parameters.AddWithValue("@EnglishName", (object)h.EnglishName ?? DBNull.Value); // EnglishName
                        ins.Parameters.AddWithValue("@IsPublic", h.IsPublic); // IsPublic
                        ins.Parameters.AddWithValue("@Region", (object)h.Region ?? DBNull.Value); // Region
                        ins.Parameters.AddWithValue("@Year", year); // Year
                        ins.ExecuteNonQuery(); // ביצוע
                    }
                }
            }
        }

        // ---------- משיכה מ-data.gov.il לפי העמודות שסיפקת ----------

        private List<HolidayDto> FetchFromDataGov(string country, int year) // טעינה מהמאגר הממשלתי
        {
            var results = new List<HolidayDto>(); // רשימת תוצאות
            var baseUrl = "https://data.gov.il/api/3/action/datastore_search"; // CKAN Datastore
            int limit = 1000; // גודל עמוד
            int offset = 0; // נקודת התחלה
            bool more = true; // דגל עימוד

            using (var http = new HttpClient()) // HttpClient
            {
                http.Timeout = TimeSpan.FromSeconds(25); // טיים-אאוט

                while (more) // עימוד מלא – בלי q
                {
                    var url = $"{baseUrl}?resource_id={_resourceId}&limit={limit}&offset={offset}"; // בקשת עמוד
                    var resp = http.GetAsync(url).Result; // GET סינכרוני
                    if (!resp.IsSuccessStatusCode) break; // יציאה אם כשל

                    var json = resp.Content.ReadAsStringAsync().Result; // JSON
                    var root = JObject.Parse(json); // Parse
                    var ok = root.Value<bool?>("success") ?? false; // הצלחה?
                    if (!ok) break; // יציאה

                    var result = root["result"] as JObject; // תוצאה
                    var records = result?["records"] as JArray; // רשומות
                    int count = records?.Count ?? 0; // כמה בעמוד

                    if (count == 0) break; // אין עוד

                    foreach (var rec in records) // כל רשומה
                    {
                        // *** מיפוי לפי הסכמה שלך ***
                        string name = GetString(rec, "Name"); // שם החג
                        string shortDesc = GetString(rec, "ShortDescription"); // תיאור קצר (לא חובה)
                        // HebrewDate קיים אך לא נחוץ לנו לחישוב תאריכים
                        DateTime? start = ParseDateString(GetString(rec, "HolidayStart")); // תאריך התחלה (מחרוזת)
                        DateTime? end = ParseDateString(GetString(rec, "HolidayEnds")); // תאריך סיום (מחרוזת)

                        // בחר תאריך מייצג: אם יש התחלה – נשתמש בה; אחרת ננסה סיום
                        DateTime date = DateTime.MinValue; // ברירת מחדל
                        if (start.HasValue) date = start.Value.Date; else if (end.HasValue) date = end.Value.Date; // בחירה

                        // אם אין בכלל תאריך או שהשנה לא מתאימה – דלג לוגית (בלי מילת continue)
                        bool take = (date != DateTime.MinValue && date.Year == year); // האם רלוונטי
                        if (take) // רק אם רלוונטי
                        {
                            var dto = new HolidayDto // בניית DTO
                            {
                                Id = Guid.NewGuid(), // GUID
                                Country = country, // קוד מדינה
                                Date = date, // תאריך
                                LocalName = string.IsNullOrWhiteSpace(name) ? shortDesc : name, // שם (fallback ל-ShortDescription)
                                EnglishName = null, // אין עמודה באנגלית
                                IsPublic = false, // אין אינדיקציה בעמודות – נשאיר false
                                Region = null, // אין
                                Year = date.Year // שנה
                            };
                            results.Add(dto); // הוספה
                        }
                    }

                    offset += count; // קידום עמוד
                    var total = result?.Value<int?>("total") ?? 0; // סך הכל
                    if (total > 0) more = offset < total; else more = count == limit; // האם להמשיך
                }
            }

            // מיון לפי תאריך
            return results.OrderBy(h => h.Date).ToList(); // החזרה
        }

        // ---------- עזרי Parsing ----------

        private static string GetString(JToken rec, params string[] keys) // קבלת מחרוזת משדה ראשון שקיים
        {
            foreach (var k in keys)
            {
                var v = rec?[k];
                if (v != null && v.Type != JTokenType.Null)
                {
                    var s = v.ToString().Trim();
                    if (s.Length > 0) return s;
                }
            }
            return null;
        }

        private static DateTime? ParseDateString(string s) // המרת מחרוזת תאריך (כמו "2025-10-03" או "03/10/2025")
        {
            if (string.IsNullOrWhiteSpace(s)) return null; // אין ערך
            // ננסה Parse רגיל – CKAN בדרך כלל מחזיר מחרוזת ISO/תאריך קריא
            DateTime dt;
            if (DateTime.TryParse(s, out dt)) return dt; // הצלחה
            // נסה גם פורמט yyyy-MM-dd באופן מפורש
            if (DateTime.TryParseExact(s, new[] { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out dt))
                return dt; // הצלחה
            return null; // לא הומר
        }
    }
}
