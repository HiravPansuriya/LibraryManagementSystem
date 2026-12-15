namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class MemberDashboardDto
    {
        public string MemberName { get; set; } = string.Empty;

        public int TotalBookTitles { get; set; }

        public int AvailableCopies { get; set; }

        public int CurrentlyIssued { get; set; }

        public int OverdueBooks { get; set; }

        public int ReturnedBooks { get; set; }

        public DateTime GeneratedAtUtc { get; set; }

        public List<MemberDashboardIssueDto> MyBookIssues { get; set; } = new();
    }

    public class MemberDashboardIssueDto
    {
        public int IssueId { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public DateTime IssuedAtUtc { get; set; }

        public DateTime DueDateUtc { get; set; }

        public DateTime? ReturnedAtUtc { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool IsOverdue { get; set; }
    }
}