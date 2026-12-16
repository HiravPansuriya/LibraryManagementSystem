using LibraryManagementSystem.Web.Models.Books;

namespace LibraryManagementSystem.Web.Services
{
    public class BookApiService
    {
        private readonly AuthenticatedApiClient _apiClient;

        public BookApiService(AuthenticatedApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        // GET: All Books with search and filters.
        public async Task<List<BookDto>> GetBooksAsync(
            string? searchTerm = null,
            string? category = null,
            string? availability = null,
            string? sortBy = null)
        {
            var parameters = new List<string>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add(
                    $"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                parameters.Add(
                    $"category={Uri.EscapeDataString(category)}");
            }

            if (!string.IsNullOrWhiteSpace(availability))
            {
                parameters.Add(
                    $"availability={Uri.EscapeDataString(availability)}");
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                parameters.Add(
                    $"sortBy={Uri.EscapeDataString(sortBy)}");
            }

            var url = "api/books";

            if (parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            return await _apiClient.GetFromJsonAsync<List<BookDto>>(url)
                   ?? new List<BookDto>();
        }

        // GET: Book by ID.
        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid book ID.", nameof(id));

            return await _apiClient.GetFromJsonAsync<BookDto>(
                $"api/books/{id}");
        }

        // POST: Create Book.
        public async Task CreateBookAsync(BookFormModel book)
        {
            await _apiClient.PostAsJsonAsync("api/books", book);
        }

        // PUT: Update Book.
        public async Task UpdateBookAsync(
            int id,
            BookFormModel book)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid book ID.", nameof(id));

            await _apiClient.PutAsJsonAsync(
                $"api/books/{id}",
                book);
        }

        // DELETE: Delete Book.
        public async Task DeleteBookAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid book ID.", nameof(id));

            await _apiClient.DeleteAsync($"api/books/{id}");
        }
    }
}
