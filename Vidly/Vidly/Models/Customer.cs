using System;
using System.ComponentModel.DataAnnotations;

namespace Vidly.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Display(Name = "Subscribed to Newsletter?")]
        public bool IsSubscribedToNewsletter { get; set; }

        public MembershipType MembershipType { get; set; }

        [Display(Name = "Membership Type")] // Changes label from "MembershipTypeId" to "Membership Type"
        public byte MembershipTypeId { get; set; }

        [Display(Name = "Date of Birth")] // Changes label to "Date of Birth"
        public DateTime? Birthdate { get; set; }
    }
}