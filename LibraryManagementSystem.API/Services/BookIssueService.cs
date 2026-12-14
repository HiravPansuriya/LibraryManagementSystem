using System.Data;
using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.DTOs.BookIssues;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
using LibraryManagementSystem.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Services
{
    public class BookIssueService : IBookIssueService
    {
        private readonly LibraryDbContext _context;

        private const int BorrowingPeriodDays = 14;

        public BookIssueService(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: All Issue Records
        public async Task<List<BookIssueResponseDto>> GetAllIssuesAsync()
        {
            return await _context.BookIssues
                .AsNoTracking()
                .OrderByDescending(i => i.IssuedAtUtc)
                .Select(i => new BookIssueResponseDto
                {
                    Id = i.Id,

                    BookId = i.BookId,
                    BookTitle = i.Book.Title,
                    ISBN = i.Book.ISBN,

                    MemberId = i.MemberId,
                    MemberName = i.Member.FullName,
                    MemberEmail = i.Member.Email,

                    IssuedAtUtc = i.IssuedAtUtc,
                    DueDateUtc = i.DueDateUtc,
                    ReturnedAtUtc = i.ReturnedAtUtc,

                    Status = i.Status.ToString()
                })
                .ToListAsync();
        }

        // GET: Issue By ID
        public async Task<BookIssueResponseDto?> GetIssueByIdAsync(int id)
        {
            return await _context.BookIssues
                .AsNoTracking()
                .Where(i => i.Id == id)
                .Select(i => new BookIssueResponseDto
                {
                    Id = i.Id,

                    BookId = i.BookId,
                    BookTitle = i.Book.Title,
                    ISBN = i.Book.ISBN,

                    MemberId = i.MemberId,
                    MemberName = i.Member.FullName,
                    MemberEmail = i.Member.Email,

                    IssuedAtUtc = i.IssuedAtUtc,
                    DueDateUtc = i.DueDateUtc,
                    ReturnedAtUtc = i.ReturnedAtUtc,

                    Status = i.Status.ToString()
                })
                .FirstOrDefaultAsync();
        }

        // POST: Issue Book
        public async Task<BookIssueResponseDto> IssueBookAsync(CreateBookIssueDto dto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // Step 1: Find Member
                var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                if(member == null)
                {
                    throw new KeyNotFoundException("Member not found.");
                }

                // Step 2: Validate Member Status
                if(!member.IsActive)
                {
                    throw new InvalidOperationException("Inactive members cannot borrow books.");
                }

                // Step 3: Find Book
                var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == dto.BookId);

                if(book == null)
                {
                    throw new KeyNotFoundException("Book not found.");
                }

                // Step 4: Check Book Availability
                if(book.AvailableCopies <= 0)
                {
                    throw new InvalidOperationException("No copies of this book are currently available.");
                }

                // Step 5: Prepare Issue Transaction
                var issuedAt = DateTime.UtcNow;

                var bookIssue = new BookIssue
                {
                    BookId = book.Id,
                    MemberId = member.Id,

                    IssuedAtUtc = issuedAt,

                    DueDateUtc = issuedAt.AddDays(
                        BorrowingPeriodDays),

                    ReturnedAtUtc = null,

                    Status = BookIssueStatus.Issued
                };

                // Step 6: Update Available Copies
                book.AvailableCopies--;

                // Step 7: Save Issue Record
                _context.BookIssues.Add(bookIssue);

                await _context.SaveChangesAsync();

                // Step 8: Commit Transaction
                await transaction.CommitAsync();

                // Step 9: Return Response
                return new BookIssueResponseDto
                {
                    Id = bookIssue.Id,

                    BookId = book.Id,
                    BookTitle = book.Title,
                    ISBN = book.ISBN,

                    MemberId = member.Id,
                    MemberName = member.FullName,
                    MemberEmail = member.Email,

                    IssuedAtUtc = bookIssue.IssuedAtUtc,
                    DueDateUtc = bookIssue.DueDateUtc,
                    ReturnedAtUtc = null,

                    Status = bookIssue.Status.ToString()
                };
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }
    }
}
