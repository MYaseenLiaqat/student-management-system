using FYP.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Data;
using Antlr.Runtime;


namespace FYP.Controllers
{
    public class StdDashboardController : Controller
    {
        StudentDB stdDB = new StudentDB();
        AdminDB AdmDB = new AdminDB();
        public ActionResult Courses()
        {
            return View();
        }
        public ActionResult Transcript()
        {
            return View();
        }
        public ActionResult Results()
        {
            return View();
        }
        
        public ActionResult StdHome()
        {
            return View();
        }
        public ActionResult Fee()
        {
            return View();
        }

        public JsonResult GetDegreeTypes()
        {
            var degrees = stdDB.GetDegreeTypes();
            return Json(degrees, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Logout()
        {
            try
            {
                // Retrieve Email from session
                var email = Session["UserEmail"] as string;

                if (!string.IsNullOrEmpty(email))
                {
                    // Update ActiveStatus to 0 in the database using Email
                    bool updateStatusSuccess = stdDB.UpdateUserActiveStatusByEmail(email, false);

                    // Clear session if update is successful
                    if (updateStatusSuccess)
                    {
                        Session.Clear();
                        Session.Abandon();
                        return Json(new { success = true, message = "User logged out successfully." });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Failed to update ActiveStatus." });
                    }
                }
                else
                {
                    return Json(new { success = false, message = "User not found in session." });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during logout: " + ex.Message);
                return Json(new { success = false, message = "An error occurred during logout." });
            }
        }

        public ActionResult StudentDashboard()
        {
            var degrees = stdDB.GetDegreeTypes();

            // Check if degrees are successfully retrieved
            if (degrees != null && degrees.Count > 0)
            {
                ViewBag.Degrees = degrees; // Assign the degree list to the ViewBag
            }
            else
            {
                ViewBag.Degrees = new List<Program>(); // Fallback to an empty list
            }

            return View();
        }
        public JsonResult GetCoursesByDegree(int programId)
        {
            var courses = stdDB.GetCoursesByDegree(programId); // Fetch courses for the selected degree
            return Json(courses);
        }
        public JsonResult SubmitSelectedCourses(int degreeId, string selectedCourses)
        {
            // Retrieve student ID from session as a string
            string studentId = Session["StudentID"] as string;

            // Check if studentId is available and parse it to an integer
            if (!string.IsNullOrEmpty(studentId) && int.TryParse(studentId, out int parsedStudentId))
            {
                // Split the course IDs into a list of integers
                var courseIds = selectedCourses.Split(',').Select(int.Parse).ToList();

                // Save the selected courses to the database
                bool isSuccess = stdDB.SaveStudentCourses(parsedStudentId, degreeId, courseIds);

                if (isSuccess)
                {
                    return Json(new { success = true, message = "Courses successfully submitted!" });
                }
                else
                {
                    return Json(new { success = false, message = "Error saving courses." });
                }
            }
            else
            {
                // Handle case where student ID is not in session or invalid
                return Json(new { success = false, message = "Student ID not found in session. Please log in again." });
            }
        }


        // Example method to generate a unique student ID (replace this with actual logic)
       

        public JsonResult GetStudentCourses()
        {
            // Retrieve student ID from session as string
            string studentId = Session["StudentID"] as string;

            // Check if studentId is available and not empty in the session
            if (!string.IsNullOrEmpty(studentId))
            {
                // Convert studentId to an integer before passing it to GetStudentCourseDetails
                int parsedStudentId;
                if (int.TryParse(studentId, out parsedStudentId))
                {
                    var courseDetails = stdDB.GetStudentCourseDetails(parsedStudentId);

                    if (courseDetails != null && courseDetails.Any())
                    {
                        return Json(new { success = true, coursesRegistered = courseDetails, message = "Courses retrieved successfully!" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { success = false, message = "No courses found for this student." });
                    }
                }
                else
                {
                    return Json(new { success = false, message = "Invalid student ID format." });
                }
            }
            else
            {
                // Session does not contain a student ID, so return an error response
                return Json(new { success = false, message = "Student ID not found in session. Please log in again." });
            }
        }



        public JsonResult GetCoursesByProgram(int programId)
        {
            var courses = stdDB.GetCoursesByPrograms(programId);
            return Json(courses, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CalculateFees(int studentId)
        {
            var selectedCourses = stdDB.GetCoursesByStudent(studentId); // Fetch the courses selected by the student

            List<Course> courseFees = new List<Course>();
            decimal totalFees = 0;

            foreach (var course in selectedCourses)
            {
                decimal courseTotalFee = course.CreditHours * course.FeesPerCreditHour;
                courseFees.Add(new Course
                {
                    CourseName = course.CourseName,
                    TotalFees = courseTotalFee
                });
                totalFees += courseTotalFee;
            }

            // Add additional fixed charges (e.g., society, medical)
            decimal societyFee = 1000;
            decimal medicalFee = 500;
            totalFees += societyFee + medicalFee;

            return Json(new { courseFees, totalFees, societyFee, medicalFee });
        }
        public async Task<ActionResult> GenerateChallanAsync(int studentId, decimal totalFee)
        {
            // Static fees
            decimal societyFee = 1000; // Static Society Fee
            decimal medicalFee = 500;  // Static Medical Fee

            try
            {
                // Generate the challan using the provided data
                string challanNumber = await stdDB.GenerateChallan(studentId, totalFee, societyFee, medicalFee);

                return Json(new { challanNumber });
            }
            catch (Exception ex)
            {
                // Handle errors here
                Debug.WriteLine("Error in GenerateChallanAsync: " + ex.Message);
                return RedirectToAction("Error", new { message = "Failed to generate challan." });
            }
        }


    // Action method to get the student ID from session
    public JsonResult GetStudentID()
    {
        // Retrieve StudentID from the session
        var studentId = Session["StudentID"] as string;

        if (string.IsNullOrEmpty(studentId))
        {
            return Json(new { Success = false, Message = "Student ID not found." }, JsonRequestBehavior.AllowGet);
        }

        return Json(new { Success = true, StudentID = studentId }, JsonRequestBehavior.AllowGet);
    }

        // Action method to load the student dashboard view





        //public ActionResult GenerateChallanReport(string challanNumber)
        //{
        //    // Check for null or empty challanNumber
        //    if (string.IsNullOrEmpty(challanNumber))
        //    {
        //        // You might want to handle this differently instead of throwing an exception
        //        // Redirect to an error page or show a message
        //        return RedirectToAction("Error", new { message = "Challan number cannot be null or empty." });
        //    }

        //    // Fetch challan details using the challan number
        //    DataTable challanData = stdDB.FetchChallanDetailsByNumberAsync(challanNumber);

        //    // Check if the data is valid
        //    if (challanData == null || challanData.Rows.Count == 0)
        //    {
        //        // Redirect to an error page or show a message
        //        return RedirectToAction("Error", new { message = $"No challan data found for the challan number: {challanNumber}" });
        //    }

        //    // Redirect to the challan.aspx page with the challan number
        //    return Redirect($"~/Challan.aspx?challanNumber={challanNumber}");
        //}

        public JsonResult GetStudentInfo()
        {
            int stdId = Convert.ToInt32(Session["StudentID"]); // Retrieve Std_ID from session
            var student = stdDB.GetStudentInfo(stdId);

            if (student != null)
            {
                return Json(student, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { error = "Student not found" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetStudentResults()
        {
            // Retrieve StudentID from the session
            int studentId = Convert.ToInt32(Session["StudentID"]);

            // Fetch results from the repository
            var results = stdDB.GetResultsByStudentId(studentId);

            // Return results as JSON
            return Json(results, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStudentTranscript()
        {
            // Check if Student ID exists in session
            if (Session["StudentID"] == null)
            {
                return Json(new { error = "Session expired. Please log in again." }, JsonRequestBehavior.AllowGet);
            }

            int studentId = Convert.ToInt32(Session["StudentID"]); // Get Student ID from session

            var transcript = stdDB.GetStudentTranscript(studentId);
            return Json(transcript, JsonRequestBehavior.AllowGet);
        }


    }
}