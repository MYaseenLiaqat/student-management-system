using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP.Models
{
    public class Teachers
    {
        public string Teacher_Name { get; set; }  // Teacher's first name
        public string Teacher_Cnic { get; set; }  // Teacher's CNIC number
        public string Teacher_Surname { get; set; }  // Teacher's surname
        public string Teacher_Phone { get; set; }  // Teacher's phone number
        public string Teacher_Email { get; set; }  // Teacher's email address
        public string Teacher_Address { get; set; }  // Teacher's address
        public string City { get; set; }  // City where the teacher lives
        public string Gender { get; set; }  // Teacher's gender (Male, Female, Other)
        public string Teacher_Qualification { get; set; }  // Teacher's qualifications
        public string Teacher_Major { get; set; }  // Teacher's major field of study
        public DateTime Hire_Date { get; set; }  // Date when the teacher was hired
        public int Experience { get; set; }
    }
}