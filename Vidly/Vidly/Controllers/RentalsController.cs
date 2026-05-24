using System.Web.Mvc;

namespace Vidly.Controllers
{
    public class RentalsController : Controller
    {
        // GET: Rentals/New
        [Authorize]
        public ActionResult New()
        {
            // 🟢 Keep only ONE instance of this method to resolve the duplicate member error
            return View();
        }
    }
}