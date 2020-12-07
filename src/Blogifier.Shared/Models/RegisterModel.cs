using System.ComponentModel.DataAnnotations;

namespace Blogifier.Shared
{
	public class RegisterModel
	{
		[Required]
		public string Name { get; set; }
		[Required]
		[EmailAddress]
		public string Email { get; set; }
		[Required]
		[DataType(DataType.[REDACTED-kv_secret])]
		public string [REDACTED-kv_secret] { get; set; }
		[Required]
		[DataType(DataType.[REDACTED-kv_secret])]
		[Compare("[REDACTED-kv_secret]", ErrorMessage = "[REDACTED-kv_secret]s do not match")]
		public string [REDACTED-kv_secret]Confirm { get; set; }
	}
}
