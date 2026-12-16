
using LibraryManagementSystem.Web.Models.BookIssues;

namespace LibraryManagementSystem.Web.Services
{
    public class BookIssueApiService
    {
        private readonly AuthenticatedApiClient _apiClient;

        public BookIssueApiService(AuthenticatedApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        // GET: All Book Issues with search and filters.
        public async Task<List<BookIssueDto>> GetIssuesAsync(
            string? searchTerm = null,
            string? status = null,
            bool? isOverdue = null,
            DateTime? issueFrom = null,
            DateTime? issueTo = null,
            DateTime? dueFrom = null,
            DateTime? dueTo = null,
            string? sortBy = null)
        {
            var parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add(
                    $"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                parameters.Add(
                    $"status={Uri.EscapeDataString(status)}");
            }

            if (isOverdue.HasValue)
            {
                parameters.Add(
                    $"isOverdue={isOverdue.Value.ToString().ToLowerInvariant()}");
            }

            if (issueFrom.HasValue)
            {
                parameters.Add(
                    $"issueFrom={issueFrom.Value:yyyy-MM-dd}");
            }

            if (issueTo.HasValue)
            {
                parameters.Add(
                    $"issueTo={issueTo.Value:yyyy-MM-dd}");
            }

            if (dueFrom.HasValue)
            {
                parameters.Add(
                    $"dueFrom={dueFrom.Value:yyyy-MM-dd}");
            }

            if (dueTo.HasValue)
            {
                parameters.Add(
                    $"dueTo={dueTo.Value:yyyy-MM-dd}");
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                parameters.Add(
                    $"sortBy={Uri.EscapeDataString(sortBy)}");
            }

            var url = "api/bookissues";

            if (parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            return await _apiClient.GetFromJsonAsync<List<BookIssueDto>>(url)
                   ?? new List<BookIssueDto>();
        }

        // GET: Book Issue by ID.
        public async Task<BookIssueDto?> GetIssueByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid issue ID.", nameof(id));

            return await _apiClient.GetFromJsonAsync<BookIssueDto>(
                $"api/bookissues/{id}");
        }

        // POST: Issue Book.
        public async Task IssueBookAsync(BookIssueFormModel issue)
        {
            await _apiClient.PostAsJsonAsync(
                "api/bookissues",
                issue);
        }


        // POST: Return Book.
        public async Task ReturnBookAsync(int issueId)
        {
            if (issueId <= 0)
                throw new ArgumentException("Invalid issue ID.", nameof(issueId));

            await _apiClient.PostAsync(
                $"api/bookissues/{issueId}/return");
        }

    }
}
