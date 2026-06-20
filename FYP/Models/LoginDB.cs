using FYP.Models;
using System.Data.SqlClient;
using System.Data;
using System;
using System.Diagnostics; // Import for Debug logging

public class LoginDB
{
    private string cs = "Data Source=DESKTOP-8CVLL5G;database=StudentMgmt;User Id=sa;Password=Passw0rd";
    // Method to register a new user
    public bool RegisterUsers(LoginUser login)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand("registerUser", con)) // Your stored procedure name
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Email", login.Email);
                    com.Parameters.AddWithValue("@Password", login.Password);
                    com.Parameters.AddWithValue("@Role", login.Role);


                     com.ExecuteNonQuery(); // Execute the command and get the number of rows affected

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
    //public (bool Success, string Role) UserLogin(LoginUser log)
    //{
    //    try
    //    {
    //        using (SqlConnection con = new SqlConnection(cs))
    //        {
    //            con.Open();
    //            using (SqlCommand com = new SqlCommand("AuthenticateUser", con))
    //            {
    //                com.CommandType = CommandType.StoredProcedure;
    //                com.Parameters.AddWithValue("@Email", log.Email);
    //                com.Parameters.AddWithValue("@Password", log.Password);

    //                using (SqlDataReader reader = com.ExecuteReader())
    //                {
    //                    if (reader.Read())  // Read a single row if user exists
    //                    {
    //                        string role = reader["rol"].ToString();
    //                        return (true, role);  // Return success and role
    //                    }
    //                    else
    //                    {
    //                        return (false, null);
    //                    }
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine("Error: " + ex.Message);
    //        return (false, null);
    //    }
    //}
    public (bool Success, string Role) UserLogin(LoginUser log)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand com = new SqlCommand("AuthenticateUser", con))
                {
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Email", log.Email);
                    com.Parameters.AddWithValue("@Password", log.Password);

                    using (SqlDataReader reader = com.ExecuteReader())
                    {
                        if (reader.Read()) // Read a single row if user exists
                        {
                            string role = reader["rol"].ToString(); // Retrieve the user's role
                            return (true, role); // Return success and role
                        }
                        else
                        {
                            return (false, null);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return (false, null);
        }
    }

    private void SetUserActiveStatus(string email, bool isActive, SqlConnection con)
    {
        using (SqlCommand updateCommand = new SqlCommand("UPDATE tbl_Login SET ActiveStatus = @ActiveStatus WHERE Email = @Email", con))
        {
            updateCommand.Parameters.AddWithValue("@ActiveStatus", isActive ? 1 : 0);
            updateCommand.Parameters.AddWithValue("@Email", email);
            updateCommand.ExecuteNonQuery();
        }
    }

}
