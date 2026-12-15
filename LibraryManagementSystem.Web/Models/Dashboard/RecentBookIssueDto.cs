
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class RecentBookIssueDto
    {
        public int Id { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        public string MemberName { get; set; } = string.Empty;

        public DateTime IssuedAtUtc { get; set; }

        public DateTime DueDateUtc { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
