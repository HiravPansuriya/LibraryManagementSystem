using System.Net.Http.Json;
using LibraryManagementSystem.Web.Models.Books;

namespace LibraryManagementSystem.Web.Services
{
    public class BookApiService
    {
        private readonly HttpClient _httpClient;

        public BookApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("LibraryApi");
        }

        // GET: All Books
        public async Task<List<BookDto>> GetBooksAsync(string? searchTerm = null, string? category = null, string? availability = null)
        {
            var parameters = new List<string>();

            if(!string.IsNullOrWhiteSpace(searchTerm))
            {
                parameters.Add($"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
            }

            if(!string.IsNullOrWhiteSpace(category))
            {
                parameters.Add($"category={Uri.EscapeDataString(category)}");
            }

            if(!string.IsNullOrWhiteSpace(availability))
            {
                parameters.Add($"availability={Uri.EscapeDataString(availability)}");
            }

            var url = "api/books";

            if(parameters.Count > 0)
            {
                url += "?" + string.Join("&", parameters);
            }

            return await _httpClient.GetFromJsonAsync<List<BookDto>>(url) ?? new List<BookDto>();
        }

        // GET: Book By ID
        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<BookDto>($"api/books/{id}");
        }

        // POST: Create Book
        public async Task CreateBookAsync(BookFormModel book)
        {
            var response = await _httpClient.PostAsJsonAsync("api/books", book);

            response.EnsureSuccessStatusCode();
        }

        // PUT: Update Book
        public async Task UpdateBookAsync(int id, BookFormModel book)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/books/{id}", book);

            response.EnsureSuccessStatusCode();
        }

        // DELETE: Delete Book
        public async Task DeleteBookAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/books/{id}");

            response.EnsureSuccessStatusCode();
        }
    }
}