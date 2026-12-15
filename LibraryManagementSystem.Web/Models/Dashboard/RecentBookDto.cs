
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class RecentBookDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }
    }
}
