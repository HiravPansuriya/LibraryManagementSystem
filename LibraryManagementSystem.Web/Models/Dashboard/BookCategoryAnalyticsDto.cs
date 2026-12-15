
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class BookCategoryAnalyticsDto
    {
        public string Category { get; set; } = string.Empty;

        public int TotalBookTitles { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }
    }
}
