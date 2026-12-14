namespace LibraryManagementSystem.API.DTOs.Members
{
    public class MemberResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public DateTime MembershipDate { get; set; }

        public bool IsActive { get; set; }
    }
}