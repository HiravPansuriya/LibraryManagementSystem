using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.API.Models.Enums;

namespace LibraryManagementSystem.API.Models
{
    public class BookIssue
    {
        public int Id { get; set; }

        [Required]
        public int BookId { get; set; }

        public Book Book { get; set; } = null!;

        [Required]
        public int MemberId { get; set; }

        public Member Member { get; set; } = null!;

        public DateTime IssuedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime DueDateUtc { get; set; }

        public DateTime? ReturnedAtUtc { get; set; }

        public BookIssueStatus Status { get; set; } = BookIssueStatus.Issued;
    }
}