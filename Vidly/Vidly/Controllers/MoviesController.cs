using System.Collections.Generic;
using System.Web.Mvc;
using Vidly.Models; // Ensure this matches your project namespace

namespace Vidly.Controllers
{
    public class MoviesController : Controller
    {
        // GET: Movies
        public ViewResult Index()
        {
            var movies = GetMovies();

            return View(movies);
        }

        private IEnumerable<Movie> GetMovies()
        {
            return new List<Movie>
            {
                new Movie { Id = 1, Name = "Shrek" },
                new Movie { Id = 2, Name = "Wall-e" },
                new Movie { Id = 3, Name = "How to train your dragon" },
                new Movie { Id = 4, Name = "The Incredibles" }
            };
        }
    }
}