
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class DashboardRecentActivitiesDto
    {
        public List<RecentBookDto> RecentBooks { get; set; }
            = new();

        public List<RecentMemberDto> RecentMembers { get; set; }
            = new();

        public List<RecentBookIssueDto> RecentBookIssues { get; set; }
            = new();
    }
}
