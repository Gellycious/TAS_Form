using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Vidly.Models;
using Vidly.ViewModels;

namespace Vidly.Controllers
{
    public class CustomersController : Controller
    {
        private ApplicationDbContext _context;

        public CustomersController()
        {
            _context = new ApplicationDbContext();
        }

        protected override void Dispose(bool disposing)
        {
            _context.Dispose();
        }

        public ActionResult New()
        {
            var membershipTypes = _context.MembershipTypes.ToList();
            var viewModel = new CustomerFormViewModel
            {
                Customer = new Customer(),
                MembershipTypes = membershipTypes
            };

            // THIS LINE IS KEY: It tells the 'New' action to use the 'CustomerForm' file
            return View("CustomerForm", viewModel);
        }

        public ViewResult Index()
        {
            var customers = _context.Customers.Include(c => c.MembershipType).ToList();
            return View(customers);
        }

        public ActionResult Details(int? id) // Added the '?' here
        {
            if (!id.HasValue)
                return HttpNotFound(); // Or return RedirectToAction("Index");

            var customer = _context.Customers.Include(c => c.MembershipType).SingleOrDefault(c => c.Id == id);

            if (customer == null)
                return HttpNotFound();

            return View(customer);
        }

        // handles the ACTUAL SAVING when the button is clicked
        [HttpPost]
        public ActionResult Save(CustomerFormViewModel viewModel)
        {
            if (viewModel.Customer.Id == 0)
            {
                // NEW CUSTOMER: Add them to the context
                _context.Customers.Add(viewModel.Customer);
            } 
            else
            {
                // EXISTING CUSTOMER: Update them
                var customerInDb = _context.Customers.Single(c => c.Id == viewModel.Customer.Id);

                customerInDb.Name = viewModel.Customer.Name;
                customerInDb.Birthdate = viewModel.Customer.Birthdate;
                customerInDb.MembershipTypeId = viewModel.Customer.MembershipTypeId;
                customerInDb.IsSubscribedToNewsletter = viewModel.Customer.IsSubscribedToNewsletter;
            } 

            _context.SaveChanges();

            return RedirectToAction("Index", "Customers");
        }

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

        public ActionResult Delete(int id)
        {
            // 1. Find the customer in the database
            var customerInDb = _context.Customers.SingleOrDefault(c => c.Id == id);

            // 2. If for some reason they don't exist, return 404
            if (customerInDb == null)
                return HttpNotFound();

            // 3. Mark the customer as deleted in memory
            _context.Customers.Remove(customerInDb);

            // 4. Update the actual SQL database
            _context.SaveChanges();

            // 5. Send the user back to the updated list
            return RedirectToAction("Index", "Customers");
        }

    }
}