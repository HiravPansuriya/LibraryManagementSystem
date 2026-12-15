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
        public async Task<List<BookIssueDto>> GetIssuesAsync(
            string? searchTerm = null, string? status = null, bool? isOverdue = null,
            DateTime? issueFrom = null, DateTime? issueTo = null, DateTime? dueFrom = null, DateTime? dueTo = null)
        {
            var parameters = new List<string>();

            if(!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add($"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
            }

            if(!string.IsNullOrWhiteSpace(status))
            {
                parameters.Add($"status={Uri.EscapeDataString(status)}");
            }

            if(isOverdue.HasValue)
            {
                parameters.Add($"isOverdue={isOverdue.Value.ToString().ToLowerInvariant()}");
            }

            if(issueFrom.HasValue)
            {
                parameters.Add($"issueFrom={issueFrom.Value:yyyy-MM-dd}");
            }

            if(issueTo.HasValue)
            {
                parameters.Add($"issueTo={issueTo.Value:yyyy-MM-dd}");
            }

            if(dueFrom.HasValue)
            {
                parameters.Add($"dueFrom={dueFrom.Value:yyyy-MM-dd}");
            }

            if(dueTo.HasValue)
            {
                parameters.Add($"dueTo={dueTo.Value:yyyy-MM-dd}");
            }

            var url = "api/bookissues";

            if(parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            return await _httpClient.GetFromJsonAsync<List<BookIssueDto>>(url) ?? new List<BookIssueDto>();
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
