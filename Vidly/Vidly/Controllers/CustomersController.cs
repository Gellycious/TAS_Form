using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Vidly.Models;
using Vidly.ViewModels;

namespace Vidly.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController()
        {
            _context = new ApplicationDbContext();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }

        // GET: Customers
        [Authorize(Roles = "CanManageMovies")]
        public ActionResult Index()
        {
            var customers = _context.Customers.Include(c => c.MembershipType).ToList();
            return View(customers);
        }

        // 🎯 FIX 1: Explicit Details Profile View Route (Clicking a customer name)
        // GET: Customers/Details/{id}
        [Authorize(Roles = "CanManageMovies")]
        public ActionResult Details(int id)
        {
            var customer = _context.Customers
                .Include(c => c.MembershipType)
                .SingleOrDefault(c => c.Id == id);

            if (customer == null)
                return HttpNotFound();

            return View(customer); // Renders Details.cshtml with database values loaded
        }

        // 🎯 FIX 2: Explicit Creation View Route (Clicking the "New Customer" button)
        // GET: Customers/New
        [Authorize(Roles = "CanManageMovies")]
        public ActionResult New()
        {
            var membershipTypes = _context.MembershipTypes.ToList();
            var viewModel = new CustomerFormViewModel
            {
                Customer = new Customer(),
                MembershipTypes = membershipTypes
            };

            return View("CustomerForm", viewModel); // Renders a completely blank data entry form
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "CanManageMovies")]
        public ActionResult Save(CustomerFormViewModel viewModel)
        {
            // 1. If backend validation fails, reload the form with existing selections and error messages
            if (!ModelState.IsValid)
            {
                viewModel.MembershipTypes = _context.MembershipTypes.ToList();
                return View("CustomerForm", viewModel);
            }

            // 2. Creation Flow: If ID is 0, initialize a fresh database record row entry
            if (viewModel.Customer.Id == 0)
            {
                _context.Customers.Add(viewModel.Customer);
            }
            else // 3. Modification Flow: If ID exists, locate the record and track properties changes
            {
                var customerInDb = _context.Customers.SingleOrDefault(c => c.Id == viewModel.Customer.Id);

                if (customerInDb == null)
                    return HttpNotFound();

                // Explicit update tracking assignments
                customerInDb.Name = viewModel.Customer.Name;
                customerInDb.Birthdate = viewModel.Customer.Birthdate;
                customerInDb.MembershipTypeId = viewModel.Customer.MembershipTypeId;
                customerInDb.IsSubscribedToNewsletter = viewModel.Customer.IsSubscribedToNewsletter;
            }

            // 4. Commit all tracking statements directly down to the live SQL database tables
            _context.SaveChanges();

            // 5. Safely redirect the operator back to the central index records dashboard
            return RedirectToAction("Index", "Customers");
        }

        // 🟢 RESTORED: Edit Record View Route Setup
        [Authorize(Roles = "CanManageMovies")]
        public ActionResult Edit(int id)
        {
            var customer = _context.Customers.SingleOrDefault(c => c.Id == id);

            if (customer == null)
                return HttpNotFound();

            var viewModel = new CustomerFormViewModel
            {
                Customer = customer,
                MembershipTypes = _context.MembershipTypes.ToList()
            };

            return View("CustomerForm", viewModel);
        }
    }
}