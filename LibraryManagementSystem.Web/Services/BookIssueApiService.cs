using System.Net.Http.Json;
using LibraryManagementSystem.Web.Models.BookIssues;

namespace LibraryManagementSystem.Web.Services
{
    public class BookIssueApiService
    {
        private readonly HttpClient _httpClient;

        public BookIssueApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("LibraryApi");
        }

        // GET: All Issues
        public async Task<List<BookIssueDto>> GetIssuesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<BookIssueDto>>("api/bookissues") ?? new List<BookIssueDto>();
        }

        // GET: Issue By ID
        public async Task<BookIssueDto?> GetIssueByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<BookIssueDto>($"api/bookissues/{id}");
        }

        // POST: Issue Book
        public async Task IssueBookAsync(BookIssueFormModel issue)
        {
            var response = await _httpClient.PostAsJsonAsync("api/bookissues", issue);

            response.EnsureSuccessStatusCode();
        }

        // POST: Return Book
        public async Task ReturnBookAsync(int issueId)
        {
            var response = await _httpClient.PostAsync($"api/bookissues/{issueId}/return", null);

            response.EnsureSuccessStatusCode();
        }
    }
}
