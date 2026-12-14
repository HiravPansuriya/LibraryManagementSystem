using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Web.Models.BookIssues
{
    public class BookIssueFormModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a book.")]
        public int BookId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a member.")]
        public int MemberId { get; set; }
    }
}