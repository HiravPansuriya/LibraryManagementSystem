using LibraryManagementSystem.API.DTOs.Books;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IBookService
    {
        Task<List<BookResponseDto>> GetAllBooksAsync();

        Task<BookResponseDto?> GetBookByIdAsync(int id);

        Task<BookResponseDto> CreateBookAsync(CreateBookDto dto);

        Task<BookResponseDto?> UpdateBookAsync(int id, UpdateBookDto dto);

        Task<bool> DeleteBookAsync(int id);

        Task<(bool Success, int StatusCode, string? ErrorMessage)> TryDeleteBookAsync(int id);

        Task<List<BookResponseDto>> SearchBooksAsync(BookSearchDto filter);
    }
}
