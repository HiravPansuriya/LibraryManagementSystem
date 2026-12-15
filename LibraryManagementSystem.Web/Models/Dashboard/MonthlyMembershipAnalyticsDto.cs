
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class MonthlyMembershipAnalyticsDto
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public string MonthName { get; set; } = string.Empty;

        public int TotalRegistrations { get; set; }
    }
}
