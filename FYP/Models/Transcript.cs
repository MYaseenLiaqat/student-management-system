using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP.Models
{
    public class Transcript
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public string Semester { get; set; }
        public string Batch { get; set; }
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Grade { get; set; }
    }
}