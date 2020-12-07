using System.ComponentModel.DataAnnotations;

namespace Blogifier.Shared
{
	public class LoginModel
	{
		[Required]
		[EmailAddress]
		public string Email { get; set; }
		[Required]
		[DataType(DataType.[REDACTED-kv_secret])]
		public string [REDACTED-kv_secret] { get; set; }
	}
}
