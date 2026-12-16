using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Validation;

namespace LibraryManagementSystem.API.DTOs.Auth
{
    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [NotWhiteSpace]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Full name must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20,
            ErrorMessage = "Phone number must not exceed 20 characters.")]
        public string? PhoneNumber { get; set; }

        [StringLength(500,
            ErrorMessage = "Address must not exceed 500 characters.")]
        public string? Address { get; set; }
    }
}
