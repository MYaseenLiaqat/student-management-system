using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Input;

namespace FYP.Models
{
    public class StudentDB
    {
        private string cs = "Data Source=DESKTOP-8CVLL5G;database=StudentMgmt;User Id=sa;Password=Passw0rd";

        // Method to get degree types from the database
        public List<Program> GetDegreeTypes()
        {
            List<Program> degrees = new List<Program>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT ProgramID, ProgramName FROM Programs";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    degrees.Add(new Program
                    {
                        ProgramID = Convert.ToInt32(rdr["ProgramID"]),
                        ProgramName = rdr["ProgramName"].ToString()
                    });
                }
            }

            return degrees;
        }
        public List<Course> GetCoursesByDegree(int programId)
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT CourseID, CourseName, CreditHours FROM Courses WHERE ProgramID = @ProgramID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ProgramID", programId); // Bind the program ID
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    courses.Add(new Course
                    {
                        CourseID = Convert.ToInt32(rdr["CourseID"]),
                        CourseName = rdr["CourseName"].ToString(),
                        CreditHours = Convert.ToInt32(rdr["CreditHours"])
                    });
                }
            }

            return courses;
        }
        public bool SaveStudentCourses(int studentId, int degreeId, List<int> courseIds)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    foreach (var courseId in courseIds)
                    {
                        // Create command to call the stored procedure
                        SqlCommand cmd = new SqlCommand("SaveStudentCourseSelection", con, transaction)
                        {
                            CommandType = CommandType.StoredProcedure
                        };

                        // Add parameters required by the stored procedure
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        cmd.Parameters.AddWithValue("@ProgramID", degreeId);
                        cmd.Parameters.AddWithValue("@CourseID", courseId);

                        // Execute the stored procedure
                        cmd.ExecuteNonQuery();
                    }

                    // Commit the transaction
                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    // Rollback the transaction in case of an error
                    transaction.Rollback();
                    return false;
                }
            }
        }
        public List<Course> GetStudentCourseDetails(int studentId)
        {
            List<Course> courseDetails = new List<Course>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("GetStudentCourseDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentID", studentId);

                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();

                    while (rdr.Read())
                    {
                        Course detail = new Course
                        {
                            CourseID = Convert.ToInt32(rdr["CourseID"]),
                            ProgramName = rdr["ProgramName"].ToString(),
                            CourseName = rdr["CourseName"].ToString(),

                            CreditHours = Convert.ToInt32(rdr["CreditHours"])
                        };
                        courseDetails.Add(detail);
                    }
                }
            }
            return courseDetails;
        }
        public List<Course> GetCoursesByPrograms(int programId)
        {
            var courses = new List<Course>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT CourseID, CourseName FROM Courses WHERE ProgramID = @ProgramId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProgramId", programId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseID = reader.GetInt32(0),
                            CourseName = reader.GetString(1)
                        });
                    }
                }
            }
            return courses;
        }
        public List<Course> GetCoursesByStudent(int studentId)
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT c.CourseID, c.CourseName, c.ProgramID, c.CreditHours, c.FeesPerCreditHour
                         FROM Courses c
                         INNER JOIN StudentCourses sc ON c.CourseID = sc.CourseID
                         WHERE sc.Std_ID = @Std_ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Std_ID", studentId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseID = reader.GetInt32(0),
                            CourseName = reader.GetString(1),
                            ProgramID = reader.GetInt32(2),
                            CreditHours = reader.GetInt32(3),
                            FeesPerCreditHour = reader.GetDecimal(4)
                        });
                    }
                }
            }

            return courses;
        }

        public async Task<string> GenerateChallan(int studentId, decimal totalFee, decimal societyFee, decimal medicalFee)
        {
            string challanNumber = string.Empty;

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("GenerateChallan", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Std_ID", studentId);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalFee);
                    cmd.Parameters.AddWithValue("@SocietyFee", societyFee);
                    cmd.Parameters.AddWithValue("@MedicalFee", medicalFee);

                    con.Open();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            if (reader["ChallanNumber"] != DBNull.Value) // Check for valid data
                            {
                                challanNumber = reader["ChallanNumber"].ToString();
                            }
                        }
                    }
                }
            }

            return challanNumber;
        }

        public DataTable FetchChallanDetailsByNumberAsync(string challanNumber)
        {
            DataTable challanData = new DataTable();

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("GetChallanDetailsByNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Ensure that challanNumber is not null and passed to the stored procedure
                if (!string.IsNullOrEmpty(challanNumber))
                {
                    cmd.Parameters.AddWithValue("@ChallanNumber", challanNumber);

                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    adp.Fill(challanData);
                }
            }

            return challanData;
        }
        public bool UpdateUserActiveStatusByEmail(string email, bool isActive)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UpdateUserActiveStatusByEmail", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@ActiveStatus", isActive);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0; // Returns true if at least one row is affected
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating ActiveStatus: " + ex.Message);
                return false;
            }
        }
        public Students GetStudentInfo(int stdId)
        {
            Students student = null;

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("GetStudentInfoByID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Std_ID", stdId);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            student = new Students
                            {
                                Std_ID = reader.GetInt32(reader.GetOrdinal("Std_ID")),
                                Std_Name = reader.GetString(reader.GetOrdinal("Std_Name")),
                                Batch = reader.GetString(reader.GetOrdinal("Batch")),
                                Semester = reader.GetString(reader.GetOrdinal("Semester"))                         

                            };
                        }
                    }
                }
            }
            return student;
        }
        public List<Result> GetResultsByStudentId(int studentId)
        {
            List<Result> results = new List<Result>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                using (SqlCommand command = new SqlCommand("GetStudentResults", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameter
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new Result
                            {
                                CourseID = Convert.ToInt32(reader["CourseID"]),
                                CourseName = reader["CourseName"].ToString(), 
                                Grade = reader["Grade"].ToString(),
                            });
                        }
                    }
                }
            }

            return results;
        }
        public List<Transcript> GetStudentTranscript(int studentId)
        {
            List<Transcript> transcripts = new List<Transcript>();

            using (SqlConnection connection = new SqlConnection(cs))
            {
                using (SqlCommand command = new SqlCommand("GetStudentTranscript", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transcripts.Add(new Transcript
                            {
                                StudentID = Convert.ToInt32(reader["Std_ID"]),
                                StudentName = reader["Std_Name"].ToString(),
                                Semester = reader["Semester"].ToString(),
                                Batch = reader["Batch"].ToString(),
                                CourseID = Convert.ToInt32(reader["CourseID"]),
                                CourseName = reader["CourseName"].ToString(),
                                Grade = reader["Grade"].ToString(),
                            });
                        }
                    }
                }
            }
            return transcripts;
        }

    }
} 