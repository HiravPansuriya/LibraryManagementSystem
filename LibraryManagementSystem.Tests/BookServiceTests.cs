using LibraryManagementSystem.API.DTOs.Books;
using LibraryManagementSystem.API.Models;
using LibraryManagementSystem.API.Services;
using Xunit;

namespace LibraryManagementSystem.Tests
{
    public class BookServiceTests
    {
        [Fact]
        public async Task CreateBookAsync_ThrowsOnDuplicateIsbn()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var service = new BookService(scope.Context);

            await service.CreateBookAsync(new CreateBookDto
            {
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ISBN = "978-0132350884",
                Category = "Software",
                TotalCopies = 3
            });

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CreateBookAsync(new CreateBookDto
                {
                    Title = "Duplicate ISBN",
                    Author = "Another Author",
                    ISBN = "978-0132350884",
                    Category = "Software",
                    TotalCopies = 1
                }));
        }

        [Fact]
        public async Task UpdateBookAsync_ThrowsWhenReducingTotalCopiesBelowIssuedCount()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var book = new Book
            {
                Title = "Domain-Driven Design",
                Author = "Eric Evans",
                ISBN = "978-0321125217",
                Category = "Architecture",
                TotalCopies = 5,
                AvailableCopies = 2
            };
            scope.Context.Books.Add(book);
            await scope.Context.SaveChangesAsync();

            var service = new BookService(scope.Context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.UpdateBookAsync(book.Id, new UpdateBookDto
                {
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    Category = book.Category,
                    TotalCopies = 2
                }));
        }

        [Fact]
        public async Task SearchBooksAsync_SortsByAuthor()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var service = new BookService(scope.Context);

            await service.CreateBookAsync(new CreateBookDto
            {
                Title = "Z Book",
                Author = "Zara Author",
                ISBN = "111",
                Category = "Fiction",
                TotalCopies = 2
            });
            await service.CreateBookAsync(new CreateBookDto
            {
                Title = "A Book",
                Author = "Aaron Author",
                ISBN = "222",
                Category = "Fiction",
                TotalCopies = 2
            });

            var results = await service.SearchBooksAsync(new BookSearchDto
            {
                SortBy = "author"
            });

            Assert.Equal(2, results.Count);
            Assert.Equal("Aaron Author", results[0].Author);
            Assert.Equal("Zara Author", results[1].Author);
        }
    }
}
