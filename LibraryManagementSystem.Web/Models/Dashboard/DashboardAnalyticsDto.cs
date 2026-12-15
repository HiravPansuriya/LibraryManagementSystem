
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class DashboardAnalyticsDto
    {
        public List<BookCategoryAnalyticsDto> BookCategories { get; set; }
            = new();

        public BookIssueAnalyticsDto IssueStatistics { get; set; }
            = new();

        public List<MonthlyMembershipAnalyticsDto> MonthlyMemberships { get; set; }
            = new();
    }
}
