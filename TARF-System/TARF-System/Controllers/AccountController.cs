using Microsoft.AspNet.Identity.Owin;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security; // Crucial for FormsAuthentication
using TARF_System.Models;

namespace TARF_System.Controllers
{
    public class AccountController : Controller
    {
        private CMIdentityDB_DevEntities db2 = new CMIdentityDB_DevEntities();

        // GET: Account/Login
        [AllowAnonymous]
        public ActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("random", "TAR");
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnurl)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var username = model.Email;

                    // 1. Resolve CMId mapping to find the actual identity Email address
                    var emailMapping = db2.AspNetUsers.FirstOrDefault(x => x.CMId == model.Email);
                    if (emailMapping != null)
                    {
                        username = emailMapping.Email;
                    }

                    // 2. Fetch the target active user record
                    var activeUser = db2.AspNetUsers.FirstOrDefault(x => x.Email == username);

                    if (activeUser == null)
                    {
                        ModelState.AddModelError("", "Invalid Login Attempt: User record not found in database.");
                        return View(model);
                    }

                    // 3. Safeguard Status Verification Check
                    if (activeUser.CM_status == true)
                    {
                        ModelState.AddModelError("", "Credential Error. Please Contact ITS (Account Deactivated).");
                        return View(model);
                    }

                    // 4. Fire up the password engine verification pipeline
                    var result = await SignInManager.PasswordSignInAsync(username, model.Password, model.RememberMe, shouldLockout: false);

                    switch (result)
                    {
                        case SignInStatus.Success:
                            // 🌟 FIX: Issue official authentication ticket voucher to the browser
                            FormsAuthentication.SetAuthCookie(username, model.RememberMe);

                            // 🌟 FIX: Hydrate Session memory states so layout blocks load without breaking
                            Session["UserID"] = activeUser.Id;
                            Session["FullName"] = !string.IsNullOrEmpty(activeUser.UserName) ? activeUser.UserName : username;

                            // Check if your user schema contains a specific role property, otherwise default to standard
                            Session["Role"] = "Authorized User";

                            // Route to target URL or default directly to the new visual dashboard
                            if (!string.IsNullOrEmpty(returnurl) && Url.IsLocalUrl(returnurl))
                            {
                                return RedirectToLocal(returnurl);
                            }
                            return RedirectToAction("random", "TAR");

                        case SignInStatus.LockedOut:
                            return View("Lockout");

                        case SignInStatus.RequiresVerification:
                            return RedirectToAction("SendCode", new { ReturnUrl = returnurl, RememberMe = model.RememberMe });

                        case SignInStatus.Failure:
                        default:
                            ModelState.AddModelError("", "Invalid login attempt. Password verification rejected.");
                            return View(model);
                    }
                }
                catch (Exception ex)
                {
                    string technicalDetails = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError("", $"⚠️ System Exception Encountered: {technicalDetails}");
                    System.Diagnostics.Debug.WriteLine($"[LOGIN EXCEPTION]: {ex.ToString()}");
                }
            }

            // If we got this far, something validation-related failed; redisplay form.
            return View(model);
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (!String.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("random", "TAR");
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db2.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}