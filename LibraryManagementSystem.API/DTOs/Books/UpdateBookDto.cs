
using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Validation;

namespace LibraryManagementSystem.API.DTOs.Books
{
    public class UpdateBookDto
    {
        [Required(ErrorMessage = "Book title is required.")]
        [NotWhiteSpace]
        [StringLength(200, MinimumLength = 1,
            ErrorMessage = "Book title must not exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author name is required.")]
        [NotWhiteSpace]
        [StringLength(150, MinimumLength = 1,
            ErrorMessage = "Author name must not exceed 150 characters.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required.")]
        [NotWhiteSpace]
        [StringLength(20, MinimumLength = 1,
            ErrorMessage = "ISBN must not exceed 20 characters.")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [NotWhiteSpace]
        [StringLength(100, MinimumLength = 1,
            ErrorMessage = "Category must not exceed 100 characters.")]
        public string Category { get; set; } = string.Empty;

        [StringLength(1000,
            ErrorMessage = "Description must not exceed 1000 characters.")]
        public string? Description { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Total copies must be at least 1.")]
        public int TotalCopies { get; set; }
    }
}
