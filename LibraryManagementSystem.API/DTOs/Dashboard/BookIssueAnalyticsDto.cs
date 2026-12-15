
namespace LibraryManagementSystem.API.DTOs.Dashboard
{
    public class BookIssueAnalyticsDto
    {
        public int CurrentlyIssued { get; set; }

        public int Returned { get; set; }

        public int Overdue { get; set; }
    }
}
