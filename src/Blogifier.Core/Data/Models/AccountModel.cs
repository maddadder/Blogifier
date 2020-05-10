using System.ComponentModel.DataAnnotations;

namespace Blogifier.Core.Data.Models
{
    public class RegisterModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.[REDACTED-kv_secret])]
        public string [REDACTED-kv_secret] { get; set; }

        [Required]
        [Compare("[REDACTED-kv_secret]")]
        [DataType(DataType.[REDACTED-kv_secret])]
        public string Confirm[REDACTED-kv_secret] { get; set; }

        public bool SetAsAdmin { get; set; }
    }

    public class Change[REDACTED-kv_secret]Model
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Current password")]
        public string Old[REDACTED-kv_secret] { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 4)]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "New password")]
        public string New[REDACTED-kv_secret] { get; set; }

        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Confirm new password")]
        [Compare("New[REDACTED-kv_secret]", ErrorMessage = "The new password and confirmation password do not match.")]
        public string Confirm[REDACTED-kv_secret] { get; set; }
    }
}