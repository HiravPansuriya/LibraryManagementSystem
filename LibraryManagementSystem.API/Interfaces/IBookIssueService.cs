using LibraryManagementSystem.API.DTOs.BookIssues;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IBookIssueService
    {
        Task<List<BookIssueResponseDto>> GetAllIssuesAsync();

        Task<BookIssueResponseDto?> GetIssueByIdAsync(int id);

        Task<BookIssueResponseDto> IssueBookAsync(CreateBookIssueDto dto);

        Task<BookIssueResponseDto> ReturnBookAsync(int issueId);

        Task<List<BookIssueResponseDto>> SearchIssuesAsync(BookIssueSearchDto filter);
    }
}
