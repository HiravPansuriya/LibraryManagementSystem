
using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Validation;

namespace LibraryManagementSystem.API.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [NotWhiteSpace]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254,
            ErrorMessage = "Email must not exceed 254 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [NotWhiteSpace]
        [StringLength(100,
            ErrorMessage = "Password must not exceed 100 characters.")]
        public string Password { get; set; } = string.Empty;
    }
}
