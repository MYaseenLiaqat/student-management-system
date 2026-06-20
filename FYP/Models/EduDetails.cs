using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP.Models
{
    public class EduDetails
    {
        public int std_ID { get; set; }           // Unique ID for the student
        public string Qualification { get; set; }     // Student's qualification (e.g., Bachelor, Master)
        public string Group { get; set; }             // Group or stream (e.g., Science, Arts, Commerce)
        public int Year_ID { get; set; }              // Year of graduation or passing
        public string Institute { get; set; }         // Name of the institute where the student studied
        public decimal Percentage { get; set; }
    }
}