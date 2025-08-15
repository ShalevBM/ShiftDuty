using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShiftDuty.Web.Models
{
    public class Employee
    {
        public Guid Id { get; set; }          // GUID במקום int
        public string FullName { get; set; }  // שם מלא
        public string Email { get; set; }     // מייל
        public string Phone { get; set; }     // טלפון
        public string Role { get; set; }      // תפקיד
        public DateTime? HireDate { get; set; } // תאריך התחלה (יכול להיות NULL)
        public bool Active { get; set; }      // פעיל (שם שדה שונה מ-IsActive)
    }
}