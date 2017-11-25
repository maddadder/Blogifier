using Blogifier.Core.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace Blogifier.Models.AccountViewModels
{
    public class Change[REDACTED-kv_secret]ViewModel : AdminBaseModel
    {
        [Required]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Current password")]
        public string Old[REDACTED-kv_secret] { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "New password")]
        public string New[REDACTED-kv_secret] { get; set; }

        [DataType(DataType.[REDACTED-kv_secret])]
        [Display(Name = "Confirm new password")]
        [Compare("New[REDACTED-kv_secret]", ErrorMessage = "The new password and confirmation password do not match.")]
        public string Confirm[REDACTED-kv_secret] { get; set; }

        public string StatusMessage { get; set; }
    }
}
