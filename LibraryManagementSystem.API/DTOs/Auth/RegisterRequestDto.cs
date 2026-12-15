
using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Validation;

namespace LibraryManagementSystem.API.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [NotWhiteSpace]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Full name must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [NotWhiteSpace]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254,
            ErrorMessage = "Email must not exceed 254 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [NotWhiteSpace]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be between 8 and 100 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare(nameof(Password),
            ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
