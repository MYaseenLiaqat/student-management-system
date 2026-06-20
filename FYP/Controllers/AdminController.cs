using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FYP.Models;
using OfficeOpenXml;
using ExcelDataReader;



namespace FYP.Controllers
{
    public class AdminController : Controller
    {


        private AdminDB AdmDB = new AdminDB();
        public ActionResult studentRegistration()
        {
            return View();
        }
        public ActionResult teacherRegistration()
        {
            return View();
        }
        public ActionResult eduDetails()
        {
            return View();
        }
        public ActionResult courses()
        {
            return View();
        }

        public JsonResult RegisterStudent(Students std)
        {
            var response = new
            {
                Success = false,
                Message = "Registration failed."
            };

            try
            {

                bool isRegistered = AdmDB.RegisterStudents(std);

                if (isRegistered)
                {
                    response = new { Success = true, Message = "Registration Successful" };

                }
            }
            catch (Exception ex)
            {
                response = new
                {
                    Success = false,
                    Message = "An error occurred: " + ex.Message
                };
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegisterTeacher(Teachers teacher)
        {
            var response = new
            {
                Success = false,
                Message = "Registration failed."
            };

            try
            {
                bool isRegistered = AdmDB.RegisterTeachers(teacher);

                if (isRegistered)
                {
                    response = new { Success = true, Message = "Teacher Registration Successful" };
                }
            }
            catch (Exception ex)
            {
                response = new
                {
                    Success = false,
                    Message = "An error occurred: " + ex.Message
                };
            }
            return Json(response, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RegisterEduDetails(EduDetails edu)
        {
            var response = new
            {
                Success = false,
                Message = "Registration failed."
            };

            try
            {
                bool isRegistered = AdmDB.AddEduDetails(edu);

                if (isRegistered)
                {
                    response = new { Success = true, Message = "Data Added Successfully!" };
                }
            }
            catch (Exception ex)
            {
                response = new
                {
                    Success = false,
                    Message = "An error occurred: " + ex.Message
                };
            }
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetStudentDetails(string Std_ID)
        {
            Console.WriteLine("Received std_ID: " + Std_ID);

            try
            {
                var student = AdmDB.GetStudentById(Std_ID); // Assuming AdmDB.GetStudentById returns student data

                // Check if student is null
                if (student == null)
                {
                    Console.WriteLine("Student data is null.");
                    return Json(new { Success = false, Message = "Student not found." }, JsonRequestBehavior.AllowGet);
                }

                Console.WriteLine("Student data retrieved successfully.");
                return Json(new { Success = true, Data = student }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetStudentList()
        {
            try
            {
                DataTable students = AdmDB.GetAllStudents(); // Assuming this method returns a DataTable
                var studentList = new List<object>();  // Create a list to store the student details

                // Loop through the DataTable rows
                foreach (DataRow row in students.Rows)
                {
                    // Add each student's details to the list
                    studentList.Add(new
                    {
                        Std_ID = Convert.ToInt32(row["Std_ID"]),
                        Std_Name = row["Std_Name"].ToString()
                    });
                }

                return Json(studentList, JsonRequestBehavior.AllowGet);  // Return the list as JSON
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetProgramList()
        {
            try
            {
                DataTable programs = AdmDB.GetAllPrograms(); // Assuming this method returns a DataTable
                var programList = new List<object>();  // Create a list to store program details

                // Loop through the DataTable rows
                foreach (DataRow row in programs.Rows)
                {
                    // Add each program's details to the list
                    programList.Add(new
                    {
                        ProgramID = Convert.ToInt32(row["ProgramID"]),
                        ProgramName = row["ProgramName"].ToString()
                    });
                }

                return Json(programList, JsonRequestBehavior.AllowGet);  // Return the list as JSON
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult UploadExcelFile(HttpPostedFileBase excelFile)
        {
            if (excelFile != null && excelFile.ContentLength > 0)
            {
                using (var stream = excelFile.InputStream)
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true // This assumes your Excel file has a header row
                            }
                        });

                        // Loop through each table in the dataset
                        foreach (DataTable table in result.Tables)
                        {
                            // Loop through each row in the table
                            foreach (DataRow row in table.Rows)
                            {
                                var student = new Students
                                {
                                    Std_Cnic = row["Std_Cnic"].ToString(),
                                    Std_Name = row["Std_Name"].ToString(),
                                    Std_Surname = row["Std_Surname"] != DBNull.Value ? row["Std_Surname"].ToString() : null,
                                    Std_Guardian = row["Std_Guardian"] != DBNull.Value ? row["Std_Guardian"].ToString() : null,
                                    Std_Phone = row["Std_Phone"].ToString(),
                                    Std_Email = row["Std_Email"].ToString(),
                                    Std_Address = row["Std_Address"].ToString(),
                                    City = row["City"].ToString(),
                                    Std_DOB = row["Std_DOB"] != DBNull.Value ? row["Std_DOB"].ToString() : null,
                                    Gender = row["Gender"].ToString(),
                                    Degree = row["Degree"] != DBNull.Value ? row["Degree"].ToString() : null,
                                    Batch = row["Batch"] != DBNull.Value ? row["Batch"].ToString() : null,
                                    Semester = row["Semester"] != DBNull.Value ? row["Semester"].ToString() : null,
                                    Std_Status = row["Std_Status"] != DBNull.Value ? row["Std_Status"].ToString() : null,
                                };

                                // Call the InsertStudent method
                                AdmDB.InsertStudent(student);
                            }
                        }
                    }
                }

                return Json(new { Success = true, Message = "Excel file uploaded and data saved successfully!" });
            }

            return Json(new { Success = false, Message = "Please upload a valid Excel file." });
        }
       
        
        public ActionResult ManageCoursesPrograms()
        {
            var programs = AdmDB.GetPrograms(); // Fetch all programs for the dropdown
            ViewBag.Programs = programs; // Pass programs to the view using ViewBag
            return View();
        }

        // POST: Add new program
        public ActionResult AddProgram(string programName)
        {
            if (!string.IsNullOrEmpty(programName))
            {
                int programId = AdmDB.addProgram(programName); // Call the database to add the program
                return Json(new { programId = programId }); // Return the newly added ProgramID
            }
            return new HttpStatusCodeResult(400, "Invalid Program Name");
        }

        // POST: Add new course
        public ActionResult AddCourse(string courseName, int programId, int creditHours, decimal feesPerCreditHour)
        {
            // Log the input values for debugging
            System.Diagnostics.Debug.WriteLine($"Course Name: {courseName}, Program ID: {programId}, Credit Hours: {creditHours}, Fees Per Credit Hour: {feesPerCreditHour}");

            
                try
                {
                    AdmDB.addCourse(courseName, programId, creditHours, feesPerCreditHour); // Call the database to add the course
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error adding course: " + ex.Message);
                    return new HttpStatusCodeResult(500, "Error adding course: " + ex.Message);
                }
            
        }
        public JsonResult GetCourseProgramList()
        {
            try
            {
                DataTable coursesAndPrograms = AdmDB.GetCoursesWithPrograms();  // Assuming this method returns the correct data

                var courseProgramList = new List<object>();

                foreach (DataRow row in coursesAndPrograms.Rows)
                {
                    courseProgramList.Add(new
                    {
                        CourseID = Convert.ToInt32(row["CourseID"]),
                        CourseName = row["CourseName"].ToString(),
                        //ProgramID = Convert.ToInt32(row["ProgramID"]),
                        ProgramName = row["ProgramName"].ToString(),
                        CreditHours = Convert.ToInt32(row["CreditHours"]),
                        FeesPerCreditHour = Convert.ToDecimal(row["FeesPerCreditHour"]),
                        TotalFees = row["TotalFees"] != DBNull.Value ? Convert.ToDecimal(row["TotalFees"]) : (decimal?)null
                    });
                }

                return Json(courseProgramList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}