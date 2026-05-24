using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;   


namespace TARF_System.Models
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Email or CMID")]
        public string Email { get; set; }
        public string CMid { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
        //[Required(ErrorMessage = "Username is required.")]
        //[Display(Name = "Username")]
        //public string Username { get; set; }

        //[Required(ErrorMessage = "Password is required.")]
        //[DataType(DataType.Password)]
        //[Display(Name = "Password")]
        //public string Password { get; set; }

        //[Display(Name = "Remember me?")]
        //public bool RememberMe { get; set; }
    }
}