using System;
using System.Linq;
using System.Web.Mvc;
using TARF_System.Models;

namespace TARF_System.Controllers
{
    public class TARController : Controller
    {
        TAR_FormEntities db = new TAR_FormEntities();
        CMIdentityDB_DevEntities db2 = new CMIdentityDB_DevEntities();

        // GET: TAR/Create
        public ActionResult Create()
        {
            // Protect page from unauthorized visitors
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // POST: TAR/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "WorkOrderNo,DateRequired")] TAR_Form tAR_Form)
        {
            if (ModelState.IsValid)
            {
                tAR_Form.UserID = Convert.ToInt32(Session["UserID"]);
                tAR_Form.RequestDate = DateTime.Now;

                db.TAR_Form.Add(tAR_Form);
                db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }

            return View(tAR_Form);
        }

        // GET: TAR/random
        public ActionResult random()
        {
            // Lock down the dashboard to authenticated sessions
            if (Session["FullName"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Fetch list of requests to populate our tracking table
            var requestsList = db.TAR_Form.OrderByDescending(r => r.RequestDate).ToList();

            // Set up our metric card calculations dynamically
            ViewBag.TotalRequests = requestsList.Count;
            ViewBag.NewOrdersCount = requestsList.Where(r => r.RequestDate >= DateTime.Today).Count();

            // Temporary hardcoded stats for visual completeness matching the template
            ViewBag.BounceRate = "53%";
            ViewBag.UserRegistrations = db.Users.Count();

            return View(requestsList);
        }
    }
}