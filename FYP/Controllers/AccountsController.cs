using FYP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FYP.Controllers
{
    public class AccountsController : Controller
    {
        // GET: Accounts
        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }


        private LoginDB DB = new LoginDB();

        public JsonResult RegisterUser(LoginUser login)
        {
            var response = new
            {
                Success = false,
                Message = "Registration failed."
            };

            try
            {

                bool isRegistered = DB.RegisterUsers(login);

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
        //public JsonResult Verify(LoginUser log)
        //{
        //    var (success, role) = DB.UserLogin(log);

        //    if (success)
        //    {
        //        // Derive StudentID from email
        //        var studentId = log.Email.Split('@')[0]; // Trim the ID from the email

        //        // Store StudentID and Role in the session for later use
        //        Session["StudentID"] = studentId;
        //        Session["Role"] = role;

        //        return Json(new { Success = true, Role = role });
        //    }
        //    else
        //    {
        //        return Json(new { Success = false, Message = "Invalid email or password" });
        //    }
        //}
        public JsonResult Verify(LoginUser log)
        {
            // Attempt login and retrieve role
            var (success, role) = DB.UserLogin(log);

            if (success)
            {
                // Derive StudentID from email
                var studentId = log.Email.Split('@')[0]; // Trim the ID from the email

                // Store StudentID and Role in the session for later use
                Session["UserEmail"] = log.Email;
                Session["StudentID"] = studentId;
                Session["Role"] = role;

                return Json(new { Success = true, Role = role });
            }
            else
            {
                return Json(new { Success = false, Message = "Invalid email or password" });
            }
        }

    }
}