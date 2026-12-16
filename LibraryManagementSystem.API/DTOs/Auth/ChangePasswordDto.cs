using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Validation;

namespace LibraryManagementSystem.API.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Current password is required.")]
        [NotWhiteSpace]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required.")]
        [NotWhiteSpace]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "New password must be between 8 and 100 characters.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your new password.")]
        [Compare(nameof(NewPassword),
            ErrorMessage = "New passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
