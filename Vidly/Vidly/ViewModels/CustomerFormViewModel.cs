using System.Collections.Generic;
using Vidly.Models;

namespace Vidly.ViewModels
{
    public class CustomerFormViewModel
    {
        // This is for the list in the dropdown
        public IEnumerable<MembershipType> MembershipTypes { get; set; }

        // This is for the data being typed into the textboxes
        public Customer Customer { get; set; }
    }
}