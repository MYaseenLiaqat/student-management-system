using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace FYP.Models
{
    public class AdminDB
    {
        private string cs = "Data Source=DESKTOP-8CVLL5G;database=StudentMgmt;User Id=sa;Password=Passw0rd";


        public bool RegisterStudents(Students std)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("InsertStudent", con)) // Your stored procedure name
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@Std_Cnic", std.Std_Cnic);
                        com.Parameters.AddWithValue("@Std_Name", std.Std_Name);
                        com.Parameters.AddWithValue("@Std_Surname", std.Std_Surname);
                        com.Parameters.AddWithValue("@Std_Guardian", std.Std_Guardian);
                        com.Parameters.AddWithValue("@Std_Phone", std.Std_Phone);
                        com.Parameters.AddWithValue("@Std_Email", std.Std_Email);
                        com.Parameters.AddWithValue("@Std_Address", std.Std_Address);
                        com.Parameters.AddWithValue("@City", std.City);
                        com.Parameters.AddWithValue("@Std_DOB", std.Std_DOB);
                        com.Parameters.AddWithValue("@Gender", std.Gender);
                        com.Parameters.AddWithValue("@Degree", std.Degree);
                        com.Parameters.AddWithValue("@Batch", std.Batch);
                        com.Parameters.AddWithValue("@Semester", std.Semester);
                        com.Parameters.AddWithValue("@Std_Status", std.Std_Status);



                        com.ExecuteNonQuery(); // Execute the command and get the number of rows affected
                        con.Close();

                        return true; // Returns true if at least 1 row was affected
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);  // Log error for debugging
                return false; // Return false if an exception occurs
            }
        }
        public bool RegisterTeachers(Teachers teacher)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))  // Assuming 'cs' is your connection string
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("InsertTeacher", con)) // Your stored procedure name for teachers
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@Teacher_Name", teacher.Teacher_Name);
                        com.Parameters.AddWithValue("@Teacher_Cnic", teacher.Teacher_Cnic);
                        com.Parameters.AddWithValue("@Teacher_Surname", teacher.Teacher_Surname);
                        com.Parameters.AddWithValue("@Teacher_Phone", teacher.Teacher_Phone);
                        com.Parameters.AddWithValue("@Teacher_Email", teacher.Teacher_Email);
                        com.Parameters.AddWithValue("@Teacher_Address", teacher.Teacher_Address);
                        com.Parameters.AddWithValue("@City", teacher.City);
                        com.Parameters.AddWithValue("@Gender", teacher.Gender);
                        com.Parameters.AddWithValue("@Teacher_Qualification", teacher.Teacher_Qualification);
                        com.Parameters.AddWithValue("@Teacher_Major", teacher.Teacher_Major);
                        com.Parameters.AddWithValue("@Hire_Date", teacher.Hire_Date);
                        com.Parameters.AddWithValue("@Experience", teacher.Experience);

                        com.ExecuteNonQuery(); // Execute the command
                        con.Close();

                        return true; // Return true if the insertion is successful

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);  // Log the error
                return false; // Return false if any exception occurs
            }
        }
        public bool AddEduDetails(EduDetails edu)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))  // Assuming 'cs' is your connection string
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("InsertEducation", con)) // Your stored procedure for educational details
                    {
                        com.CommandType = CommandType.StoredProcedure;

                        // Add parameters to the command
                        com.Parameters.AddWithValue("@std_ID", edu.std_ID);
                        com.Parameters.AddWithValue("@Qualification", edu.Qualification);
                        com.Parameters.AddWithValue("@Major", edu.Group);
                        com.Parameters.AddWithValue("@Year", edu.Year_ID);
                        com.Parameters.AddWithValue("@Institute", edu.Institute);
                        com.Parameters.AddWithValue("@Percentage", edu.Percentage);

                        com.ExecuteNonQuery(); // Execute the command
                        con.Close();

                        return true; // Return true if the insertion is successful
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);  // Log the error for debugging
                return false; // Return false if any exception occurs
            }
        }
        public List<Students> GetStudentById(string Std_ID)
        {
            List<Students> studentList = new List<Students>();
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("GetStudentbyID", con))
                    {
                        com.CommandType = CommandType.StoredProcedure;
                        com.Parameters.AddWithValue("@std_ID", Std_ID);

                        using (SqlDataReader rdr = com.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                studentList.Add(new Students
                                {
                                    Std_ID = Convert.ToInt32(rdr["Std_ID"]),
                                    Std_Cnic = rdr["Std_Cnic"].ToString(),
                                    Std_Name = rdr["Std_Name"].ToString(),
                                    Std_Surname = rdr["Std_Surname"].ToString(),
                                    Std_Guardian = rdr["Std_Guardian"].ToString(),
                                    Std_Phone = rdr["Std_Phone"].ToString(), // Assuming Std_Phone is an int in your class
                                    Std_Email = rdr["Std_Email"].ToString(),
                                    Std_Address = rdr["Std_Address"].ToString(),
                                    City = rdr["City"].ToString(),
                                    Std_DOB = rdr["Std_DOB"].ToString(),
                                    Gender = rdr["Gender"].ToString(),
                                    Degree = rdr["Degree"].ToString(),
                                    Batch = rdr["Batch"].ToString(),
                                    Semester = rdr["Semester"].ToString(),
                                    Std_Status = rdr["Std_Status"].ToString()
                                });
                            }
                        }
                    }
                    con.Close();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return studentList;
        }


        public DataTable GetAllStudents()
        {
            DataTable students = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("GetAllStudents", con))
                    {
                        com.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                        {
                            adapter.Fill(students);
                        }
                    }
                    con.Close();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); // Handle or log the exception
            }

            return students;
        }
        public DataTable GetAllPrograms()
        {
            DataTable programs = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("GetAllPrograms", con))
                    {
                        com.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                        {
                            adapter.Fill(programs);
                        }
                    }
                    con.Close();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); // Handle or log the exception
            }

            return programs;
        }
        public void InsertStudent(Students student)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("InsertStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Use null-coalescing operator to avoid DB NULLs
                    cmd.Parameters.AddWithValue("@Std_Cnic", student.Std_Cnic);
                    cmd.Parameters.AddWithValue("@Std_Name", student.Std_Name);
                    cmd.Parameters.AddWithValue("@Std_Surname", (object)student.Std_Surname ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Std_Guardian", (object)student.Std_Guardian ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Std_Phone", student.Std_Phone);
                    cmd.Parameters.AddWithValue("@Std_Email", student.Std_Email);
                    cmd.Parameters.AddWithValue("@Std_Address", student.Std_Address);
                    cmd.Parameters.AddWithValue("@City", student.City);
                    cmd.Parameters.AddWithValue("@Std_DOB", (object)student.Std_DOB ?? DBNull.Value); // Keep as string or change to DateTime
                    cmd.Parameters.AddWithValue("@Gender", student.Gender);
                    cmd.Parameters.AddWithValue("@Degree", (object)student.Degree ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Batch", (object)student.Batch ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Semester", (object)student.Semester ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Std_Status", (object)student.Std_Status ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
        }
        public List<Program> GetPrograms()
        {
            List<Program> programs = new List<Program>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT ProgramID, ProgramName FROM Programs";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        programs.Add(new Program
                        {
                            ProgramID = reader.GetInt32(0),
                            ProgramName = reader.GetString(1)
                        });
                    }
                    con.Close();

                }
            }

            return programs;
        }

        // Method to add a new program using stored procedure
        public int addProgram(string programName)
        {
            int programId;

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("AddProgram", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProgramName", programName);

                    con.Open();
                    programId = Convert.ToInt32(cmd.ExecuteScalar()); // Returns the new
                                                                                         con.Close();

                }
            }

            return programId;
        }

        // Method to add a new course using stored procedure
        public void addCourse(string courseName, int programId, int creditHours, decimal feesPerCreditHour)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("addcourse", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                   cmd.Parameters.AddWithValue("@CourseName", courseName);
                    cmd.Parameters.AddWithValue("@ProgramID", programId);
                    cmd.Parameters.AddWithValue("@CreditHours", creditHours);
                    cmd.Parameters.AddWithValue("@FeesPerCreditHour", feesPerCreditHour);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }
        public DataTable GetCoursesWithPrograms()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("GetCoursesWithPrograms", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception (log it or display a message)
                        Console.WriteLine(ex.Message);
                    }
                }
            }

            return dt;
        }


    }
}