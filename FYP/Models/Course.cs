using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP.Models
{
    public class Course
    {
        public int Std_ID { get; set; }
        public int ProgramID { get; set; }
        public string ProgramName { get; set; }
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public int CreditHours { get; set; }
        public decimal FeesPerCreditHour { get; set; }
        public decimal TotalFees { get; set; }
    }
}