using System;
using System.Collections.Generic;
using Vidly.Models;

namespace Vidly.ViewModels
{
    public class MovieFormViewModel
    {
        public IEnumerable<Genre> Genres { get; set; }
        public Movie Movie { get; set; }

        // Dynamic title configuration for the View header
        public string Title
        {
            get
            {
                return Movie != null && Movie.Id != 0 ? "Edit Movie" : "New Movie";
            }
        }

        // Fix for New() and Edit(): The 0-argument default constructor
        public MovieFormViewModel()
        {
        }

        // Fix for Save(): The 1-argument constructor
        public MovieFormViewModel(Movie movie)
        {
            Movie = movie;
        }
    }
}