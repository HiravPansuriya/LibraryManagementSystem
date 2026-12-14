namespace LibraryManagementSystem.API.DTOs.BookIssues
{
    public class BookIssueResponseDto
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int MemberId { get; set; }

        public string MemberName { get; set; } = string.Empty;

        public string MemberEmail { get; set; } = string.Empty;

        public DateTime IssuedAtUtc { get; set; }

        public DateTime DueDateUtc { get; set; }

        public DateTime? ReturnedAtUtc { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}