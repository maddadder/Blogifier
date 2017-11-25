using System.ComponentModel.DataAnnotations;

namespace Blogifier.Models.AccountViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.[REDACTED-kv_secret])]
        public string [REDACTED-kv_secret] { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
