using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using legacymvcpractice.Models; // this line at the top

namespace legacymvcpractice.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        public ActionResult ProfilePage()
        {
            // Create the data
            var currentUser = new User
            {
                Username = "Admin_User",
                Role = "Administrator",
                LastLogin = DateTime.Now.ToLongDateString()
            };

            // Pass the model to the view
            return View(currentUser);
        }
    }
}