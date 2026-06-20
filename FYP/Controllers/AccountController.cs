using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using FYP.Models;
namespace FYP.Controllers
{
    public class AccountController : Controller
    {
        LoginDB DB = new LoginDB();
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }
        //    public JsonResult registerUser(LoginUser login)
        //    {
        //        var response = new
        //        {
        //            Success = false,
        //            Message = "Registration failed."
        //        };

        //        try
        //        {
        //            //bool isRegistered = DB.UserLogin(login);

        //            if (isRegistered)
        //            {
        //                response = new
        //                {
        //                    Success = true,
        //                    Message = "User registered successfully!",


        //                };
        //            }
        //            else
        //            {
        //                response = new
        //                {
        //                    Success = false,
        //                    Message = "Registration failed. Please try again."
        //                };
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            response = new
        //            {
        //                Success = false,
        //                Message = "An error occurred: " + ex.Message
        //            };
        //        }

        //        return Json(response, JsonRequestBehavior.AllowGet);
        //    }


        //}
    }
}