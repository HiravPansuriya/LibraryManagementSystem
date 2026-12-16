using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.DTOs.Books;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: All Books
        public async Task<List<BookResponseDto>> GetAllBooksAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .Select(b => new BookResponseDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    Category = b.Category,
                    Description = b.Description,
                    TotalCopies = b.TotalCopies,
                    AvailableCopies = b.AvailableCopies,
                    CreatedAtUtc = b.CreatedAtUtc
                })
                .ToListAsync();
        }

        // GET: Book By ID
        public async Task<BookResponseDto?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new BookResponseDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    Category = b.Category,
                    Description = b.Description,
                    TotalCopies = b.TotalCopies,
                    AvailableCopies = b.AvailableCopies,
                    CreatedAtUtc = b.CreatedAtUtc
                })
                .FirstOrDefaultAsync();
        }

        // POST: Create Book
        public async Task<BookResponseDto> CreateBookAsync(CreateBookDto dto)
        {
            var normalizedIsbn = dto.ISBN.Trim();

            bool isbnExists = await _context.Books.AnyAsync(b => b.ISBN == normalizedIsbn);

            if(isbnExists)
            {
                throw new InvalidOperationException("A book with this ISBN already exists.");
            }

            var book = new Book
            {
                Title = dto.Title.Trim(),
                Author = dto.Author.Trim(),
                ISBN = normalizedIsbn,
                Category = dto.Category.Trim(),
                Description = dto.Description?.Trim(),
                TotalCopies = dto.TotalCopies,
                AvailableCopies = dto.TotalCopies,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            return MapToResponse(book);
        }

        // PUT: Update Book
        public async Task<BookResponseDto?> UpdateBookAsync(int id, UpdateBookDto dto)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);

            if(book == null)
            {
                return null;
            }

            var normalizedIsbn = dto.ISBN.Trim();

            bool isbnExists = await _context.Books
                .AnyAsync(b =>
                    b.ISBN == normalizedIsbn &&
                    b.Id != id);

            if(isbnExists)
            {
                throw new InvalidOperationException("Another book already uses this ISBN.");
            }

            // Calculate currently issued copies.
            int issuedCopies = book.TotalCopies - book.AvailableCopies;

            // Do not reduce total below issued copies.
            if(dto.TotalCopies < issuedCopies)
            {
                throw new InvalidOperationException($"Total copies cannot be less than " + $"{issuedCopies} because those copies are issued.");
            }

            book.Title = dto.Title.Trim();
            book.Author = dto.Author.Trim();
            book.ISBN = normalizedIsbn;
            book.Category = dto.Category.Trim();
            book.Description = dto.Description?.Trim();

            book.TotalCopies = dto.TotalCopies;

            // Preserve the number of currently issued copies.
            book.AvailableCopies = dto.TotalCopies - issuedCopies;

            await _context.SaveChangesAsync();

            return MapToResponse(book);
        }

        // DELETE: Delete Book (throws on conflict)
        public async Task<bool> DeleteBookAsync(int id)
        {
            var result = await TryDeleteBookAsync(id);

            if (result.StatusCode == StatusCodes.Status404NotFound)
            {
                return false;
            }

            if (!result.Success)
            {
                throw new InvalidOperationException(result.ErrorMessage);
            }

            return true;
        }

        // DELETE: Delete Book without throwing on business-rule conflict
        public async Task<(bool Success, int StatusCode, string? ErrorMessage)> TryDeleteBookAsync(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return (false, StatusCodes.Status404NotFound, "Book not found.");
            }

            bool hasIssueHistory = await _context.BookIssues.AnyAsync(i => i.BookId == id);

            if (hasIssueHistory)
            {
                return (
                    false,
                    StatusCodes.Status409Conflict,
                    "This book cannot be deleted because it has issue history or is currently issued.");
            }

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return (true, StatusCodes.Status200OK, null);
        }

        public async Task<List<BookResponseDto>> SearchBooksAsync(BookSearchDto filter)
        {
            var query = _context.Books.AsNoTracking();

            // Search: Title, Author, ISBN, Category
            if(!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim();

                query = query.Where(b =>
                    b.Title.Contains(term) ||
                    b.Author.Contains(term) ||
                    b.ISBN.Contains(term) ||
                    b.Category.Contains(term));
            }

            // Filter: Category
            if(!string.IsNullOrWhiteSpace(filter.Category))
            {
                var category = filter.Category.Trim();

                query = query.Where(b =>
                    b.Category == category);
            }

            // Filter: Availability
            if(string.Equals(filter.Availability, "Available", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(b => b.AvailableCopies > 0);
            }
            else if(string.Equals(filter.Availability, "Unavailable", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(b => b.AvailableCopies <= 0);
            }

            var orderedQuery = filter.SortBy?.Trim().ToLowerInvariant() switch
            {
                "author" => query.OrderBy(b => b.Author).ThenBy(b => b.Title),
                "newest" => query.OrderByDescending(b => b.CreatedAtUtc),
                "available" => query.OrderByDescending(b => b.AvailableCopies).ThenBy(b => b.Title),
                _ => query.OrderBy(b => b.Title)
            };

            return await orderedQuery
                .Select(b => new BookResponseDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    Category = b.Category,
                    Description = b.Description,
                    TotalCopies = b.TotalCopies,
                    AvailableCopies = b.AvailableCopies,
                    CreatedAtUtc = b.CreatedAtUtc
                })
                .ToListAsync();
        }

        // Entity to DTO Mapping
        private static BookResponseDto MapToResponse(Book book)
        {
            return new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                Category = book.Category,
                Description = book.Description,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies,
                CreatedAtUtc = book.CreatedAtUtc
            };
        }
    }
}
