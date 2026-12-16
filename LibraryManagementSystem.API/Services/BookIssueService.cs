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


        // POST: Return Book
        public async Task<BookIssueResponseDto> ReturnBookAsync(int issueId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                // Step 1: Find Issue Record and Related Book/Member
                var bookIssue = await _context.BookIssues
                    .Include(i => i.Book)
                    .Include(i => i.Member)
                    .FirstOrDefaultAsync(i => i.Id == issueId);

                if(bookIssue == null)
                {
                    throw new KeyNotFoundException("Issue record not found.");
                }

                // Step 2: Check Issue Status
                if(bookIssue.Status != BookIssueStatus.Issued)
                {
                    throw new InvalidOperationException("This book has already been returned.");
                }

                // Step 3: Validate Book Availability Count
                if(bookIssue.Book.AvailableCopies >= bookIssue.Book.TotalCopies)
                {
                    throw new InvalidOperationException("Book availability cannot exceed total copies.");
                }

                // Step 4: Record Return Date
                bookIssue.ReturnedAtUtc = DateTime.UtcNow;

                // Step 5: Update Issue Status
                bookIssue.Status = BookIssueStatus.Returned;

                // Step 6: Increase Available Copies
                bookIssue.Book.AvailableCopies++;

                // Step 7: Save Changes
                await _context.SaveChangesAsync();

                // Step 8: Commit Transaction
                await transaction.CommitAsync();

                // Step 9: Return Updated Transaction
                return new BookIssueResponseDto
                {
                    Id = bookIssue.Id,

                    BookId = bookIssue.BookId,
                    BookTitle = bookIssue.Book.Title,
                    ISBN = bookIssue.Book.ISBN,

                    MemberId = bookIssue.MemberId,
                    MemberName = bookIssue.Member.FullName,
                    MemberEmail = bookIssue.Member.Email,

                    IssuedAtUtc = bookIssue.IssuedAtUtc,
                    DueDateUtc = bookIssue.DueDateUtc,
                    ReturnedAtUtc = bookIssue.ReturnedAtUtc,

                    Status = bookIssue.Status.ToString()
                };
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }

        public async Task<List<BookIssueResponseDto>> SearchIssuesAsync(BookIssueSearchDto filter)
        {
            var query = _context.BookIssues.AsNoTracking();

            // Search: Book Title, ISBN, Member Name, Email
            if(!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim();

                query = query.Where(i =>
                    i.Book.Title.Contains(term) ||
                    i.Book.ISBN.Contains(term) ||
                    i.Member.FullName.Contains(term) ||
                    i.Member.Email.Contains(term));
            }

            // Filter: Issue Status
            if(filter.Status.HasValue)
            {
                query = query.Where(i => i.Status == filter.Status.Value);
            }

            // Filter: Overdue / Not Overdue
            var now = DateTime.UtcNow;

            if(filter.IsOverdue == true)
            {
                query = query.Where(i =>
                    i.Status == BookIssueStatus.Issued &&
                    i.DueDateUtc < now);
            }
            else if(filter.IsOverdue == false)
            {
                query = query.Where(i =>
                    i.Status != BookIssueStatus.Issued ||
                    i.DueDateUtc >= now);
            }

            // Filter: Issue Date From
            if(filter.IssueFrom.HasValue)
            {
                var fromDate = filter.IssueFrom.Value.Date;

                query = query.Where(i => i.IssuedAtUtc >= fromDate);
            }

            // Filter: Issue Date To
            if(filter.IssueTo.HasValue)
            {
                var toDate = filter.IssueTo.Value.Date.AddDays(1);

                query = query.Where(i => i.IssuedAtUtc < toDate);
            }

            // Filter: Due Date From
            if(filter.DueFrom.HasValue)
            {
                var fromDate = filter.DueFrom.Value.Date;

                query = query.Where(i => i.DueDateUtc >= fromDate);
            }

            // Filter: Due Date To
            if(filter.DueTo.HasValue)
            {
                var toDate = filter.DueTo.Value.Date.AddDays(1);

                query = query.Where(i => i.DueDateUtc < toDate);
            }

            var orderedQuery = filter.SortBy?.Trim().ToLowerInvariant() switch
            {
                "duesoon" => query.OrderBy(i => i.DueDateUtc),
                "booktitle" => query.OrderBy(i => i.Book.Title).ThenByDescending(i => i.IssuedAtUtc),
                _ => query.OrderByDescending(i => i.IssuedAtUtc)
            };

            return await orderedQuery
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

    }
}
