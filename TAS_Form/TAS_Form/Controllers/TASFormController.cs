using System;
using System.Web.Mvc;
using TAS_Form.Models;
using Microsoft.AspNet.Identity;

namespace TAS_Form.Controllers
{
    [Authorize] // Only logged-in users can see these pages
    public class TASFormController : Controller
    {
        // GET: TASForm/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TASFormModel model)
        {
            if (ModelState.IsValid)
            {
                // Grab the current logged-in user's ID
                model.UserId = User.Identity.GetUserId();
                model.DateCreated = DateTime.Now;

                // TODO: Save to database logic
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }
    }
}