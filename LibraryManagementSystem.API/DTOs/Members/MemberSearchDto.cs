namespace LibraryManagementSystem.API.DTOs.Members
{
    public class MemberSearchDto
    {
        public string? SearchTerm { get; set; }

        // true = Active, false = Inactive, null = All
        public bool? IsActive { get; set; }

        public DateTime? MembershipFrom { get; set; }

        public DateTime? MembershipTo { get; set; }

        // name, newest, oldest
        public string? SortBy { get; set; }
    }
}