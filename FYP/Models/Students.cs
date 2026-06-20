using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP.Models
{
    public class Students
    {
        public int Std_ID { get; set; }
        public string Std_Cnic { get; set; }
        public string Std_Name { get; set; }
        public string Std_Surname { get; set; }
        public string Std_Guardian { get; set; }
        public string Std_Phone { get; set; }
        public string Std_Email { get; set; }
        public string Std_Address { get; set; }
        public string City { get; set; }
        public string Std_DOB { get; set; }
        public string Gender { get; set; }
        public string Degree { get; set; }
        public string Batch { get; set; }
        public string Semester { get; set; }
        public string Std_Status { get; set; }

    }
}