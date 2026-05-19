using System.ComponentModel.DataAnnotations;

namespace Klub_Finder.Models
{
    public class PasswordReset
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Paroolid ei kattu")]
        public string ConfirmPassword { get; set; }

        public string Token { get; set; } = string.Empty;
    }
}
