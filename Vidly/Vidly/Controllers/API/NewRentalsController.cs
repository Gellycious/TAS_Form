using System;
using System.Linq;
using System.Web.Http;
using Vidly.Dtos;
using Vidly.Models;

namespace Vidly.Controllers.Api
{
    public class NewRentalsController : ApiController
    {
        private ApplicationDbContext _context;

        public NewRentalsController()
        {
            _context = new ApplicationDbContext();
        }

        [HttpPost]
        public IHttpActionResult CreateNewRentals(NewRentalDto newRental)
        {
            if (newRental.MovieIds == null || !newRental.MovieIds.Any())
                return BadRequest("No Movie IDs have been provided.");

            var distinctMovieIds = newRental.MovieIds.Distinct().ToList();

            var customer = _context.Customers.SingleOrDefault(c => c.Id == newRental.CustomerId);
            if (customer == null)
                return BadRequest("CustomerId is not valid.");

            var movies = _context.Movies.Where(m => distinctMovieIds.Contains(m.Id)).ToList();

            foreach (var movie in movies)
            {
                // ✅ CORRECT GUARDRAIL: Only block the transaction if it's ALREADY 0 or negative
                if (movie.NumberInStock <= 0)
                    return BadRequest($"{movie.Name} is already out of stock.");

                // This safely reduces 1 down to 0 in the database
                movie.NumberInStock--;

                var rental = new Rental
                {
                    Customer = customer,
                    Movie = movie,
                    DateRented = DateTime.Now
                };

                _context.Rentals.Add(rental);
            }

            try
            {
                _context.SaveChanges();
                return Ok();
            }
            // ✅ THE RIGHT WAY: Catch the exception structurally without assigning an unused variable name
            // ✅ FIXED: Simply remove the transaction line if you aren't tracking manual SQL scopes
            catch (System.Exception)
            {
                // Simply clear out the broken line and return a clean server error
                return BadRequest("An unexpected database error occurred while finalizing the rental transaction.");
            }
        }
    }
}