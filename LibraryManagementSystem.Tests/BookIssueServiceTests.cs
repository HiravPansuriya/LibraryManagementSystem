using LibraryManagementSystem.API.DTOs.BookIssues;
using LibraryManagementSystem.API.Models;
using LibraryManagementSystem.API.Services;
using Xunit;

namespace LibraryManagementSystem.Tests
{
    public class BookIssueServiceTests
    {
        [Fact]
        public async Task IssueAndReturnBook_UpdatesAvailableCopiesAndStatus()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var book = new Book
            {
                Title = "Pragmatic Programmer",
                Author = "Andy Hunt",
                ISBN = "978-0135957059",
                Category = "Software",
                TotalCopies = 2,
                AvailableCopies = 2
            };
            var member = new Member
            {
                FullName = "Jane Doe",
                Email = "jane@example.com",
                IsActive = true
            };
            scope.Context.Books.Add(book);
            scope.Context.Members.Add(member);
            await scope.Context.SaveChangesAsync();

            var service = new BookIssueService(scope.Context);

            var issued = await service.IssueBookAsync(new CreateBookIssueDto
            {
                BookId = book.Id,
                MemberId = member.Id
            });

            Assert.Equal("Issued", issued.Status);
            Assert.Equal(1, (await scope.Context.Books.FindAsync(book.Id))!.AvailableCopies);

            var returned = await service.ReturnBookAsync(issued.Id);

            Assert.Equal("Returned", returned.Status);
            Assert.NotNull(returned.ReturnedAtUtc);
            Assert.Equal(2, (await scope.Context.Books.FindAsync(book.Id))!.AvailableCopies);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ReturnBookAsync(issued.Id));
        }

        [Fact]
        public async Task IssueBookAsync_ThrowsWhenMemberIsInactive()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var book = new Book
            {
                Title = "Refactoring",
                Author = "Martin Fowler",
                ISBN = "978-0134757599",
                Category = "Software",
                TotalCopies = 1,
                AvailableCopies = 1
            };
            var member = new Member
            {
                FullName = "Inactive Member",
                Email = "inactive@example.com",
                IsActive = false
            };
            scope.Context.Books.Add(book);
            scope.Context.Members.Add(member);
            await scope.Context.SaveChangesAsync();

            var service = new BookIssueService(scope.Context);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.IssueBookAsync(new CreateBookIssueDto
                {
                    BookId = book.Id,
                    MemberId = member.Id
                }));
        }
    }
}
