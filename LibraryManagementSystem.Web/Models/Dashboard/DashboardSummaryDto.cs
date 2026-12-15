
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalBookTitles { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }

        public int ActiveMembers { get; set; }

        public int CurrentlyIssued { get; set; }

        public int OverdueBooks { get; set; }

        public DateTime GeneratedAtUtc { get; set; }
    }
}
