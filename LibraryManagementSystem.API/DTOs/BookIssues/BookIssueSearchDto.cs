using LibraryManagementSystem.API.Models.Enums;

namespace LibraryManagementSystem.API.DTOs.BookIssues
{
    public class BookIssueSearchDto
    {
        public string? SearchTerm { get; set; }

        public BookIssueStatus? Status { get; set; }

        // true = Overdue, false = Not Overdue, null = All
        public bool? IsOverdue { get; set; }

        public DateTime? IssueFrom { get; set; }

        public DateTime? IssueTo { get; set; }

        public DateTime? DueFrom { get; set; }

        public DateTime? DueTo { get; set; }

        // newest, dueSoon, bookTitle
        public string? SortBy { get; set; }
    }
}