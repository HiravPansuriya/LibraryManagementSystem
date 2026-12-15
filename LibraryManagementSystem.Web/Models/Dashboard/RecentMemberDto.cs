
namespace LibraryManagementSystem.Web.Models.Dashboard
{
    public class RecentMemberDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime MembershipDate { get; set; }

        public bool IsActive { get; set; }
    }
}
