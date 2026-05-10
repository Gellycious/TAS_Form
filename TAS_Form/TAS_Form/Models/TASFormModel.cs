using System;
using System.ComponentModel.DataAnnotations;

namespace TAS_Form.Models
{
    public class TASFormModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Task Name")]
        public string TaskName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateCreated { get; set; }

        public string Description { get; set; }

        public string UserId { get; set; } // Links to the logged-in user
    }
}