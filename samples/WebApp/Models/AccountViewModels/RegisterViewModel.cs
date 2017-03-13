using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp.Models.AccountViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "[REDACTED-kv_secret]")]
        public string [REDACTED-kv_secret] { get; set; }

        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Confirm password")]
        [Compare("[REDACTED-kv_secret]", ErrorMessage = "The password and confirmation password do not match.")]
        public string Confirm[REDACTED-kv_secret] { get; set; }
    }
}
