
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.API.DTOs.BookIssues
{
    public class CreateBookIssueDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid book.")]
        public int BookId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid member.")]
        public int MemberId { get; set; }
    }
}
