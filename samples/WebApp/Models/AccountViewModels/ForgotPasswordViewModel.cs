using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp.Models.AccountViewModels
{
    public class Forgot[REDACTED-kv_secret]ViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
