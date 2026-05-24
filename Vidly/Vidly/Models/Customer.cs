using System;
using System.ComponentModel.DataAnnotations;

namespace Vidly.Models
{
    public class Customer
    {
        // 🟢 FIX: Removed the 'constructor' typo to resolve the accessor compilation error
        public int Id { get; set; }

        [Required(ErrorMessage = "Please input the subscriber's full legal name statement.")]
        [StringLength(255)]
        [Display(Name = "Subscriber Name")]
        public string Name { get; set; }

        // 🟢 FIX: Added the missing Email definition property to resolve the binding error
        [Display(Name = "Email Address")]
        [EmailAddress(ErrorMessage = "Please provide a valid email format.")]
        [StringLength(255)]
        public string Email { get; set; }

        public bool IsSubscribedToNewsletter { get; set; }

        public MembershipType MembershipType { get; set; }

        [Display(Name = "Membership Plan Tier Selection")]
        [Required(ErrorMessage = "Operational system profiles require a valid Plan selection assignment.")]
        public byte MembershipTypeId { get; set; }

        [Display(Name = "Date of Birth")]
        public DateTime? Birthdate { get; set; }
    }
}