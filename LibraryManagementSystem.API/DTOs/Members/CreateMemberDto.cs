
using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Validation;

namespace LibraryManagementSystem.API.DTOs.Members
{
    public class CreateMemberDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [NotWhiteSpace]
        [StringLength(150, MinimumLength = 2,
            ErrorMessage = "Full name must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254,
            ErrorMessage = "Email must not exceed 254 characters.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(20,
            ErrorMessage = "Phone number must not exceed 20 characters.")]
        public string? PhoneNumber { get; set; }

        [StringLength(500,
            ErrorMessage = "Address must not exceed 500 characters.")]
        public string? Address { get; set; }
    }
}
