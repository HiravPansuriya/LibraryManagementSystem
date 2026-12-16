namespace LibraryManagementSystem.API.DTOs.Books
{
    public class BookSearchDto
    {
        public string? SearchTerm { get; set; }

        public string? Category { get; set; }

        // Available, Unavailable or null (All)
        public string? Availability { get; set; }

        // title, author, newest, available
        public string? SortBy { get; set; }
    }
}