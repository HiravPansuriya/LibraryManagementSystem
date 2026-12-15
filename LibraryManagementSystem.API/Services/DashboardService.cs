
using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.DTOs.Dashboard;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly LibraryDbContext _context;

        public DashboardService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var now = DateTime.UtcNow;

            var totalBookTitles = await _context.Books.CountAsync();

            var totalCopies = await _context.Books
                .Select(book => (int?)book.TotalCopies)
                .SumAsync() ?? 0;

            var availableCopies = await _context.Books
                .Select(book => (int?)book.AvailableCopies)
                .SumAsync() ?? 0;

            var activeMembers = await _context.Members
                .CountAsync(member => member.IsActive);

            var currentlyIssued = await _context.BookIssues
                .CountAsync(issue =>
                    issue.Status == BookIssueStatus.Issued);

            var overdueBooks = await _context.BookIssues
                .CountAsync(issue =>
                    issue.Status == BookIssueStatus.Issued &&
                    issue.DueDateUtc < now);

            return new DashboardSummaryDto
            {
                TotalBookTitles = totalBookTitles,
                TotalCopies = totalCopies,
                AvailableCopies = availableCopies,
                ActiveMembers = activeMembers,
                CurrentlyIssued = currentlyIssued,
                OverdueBooks = overdueBooks,
                GeneratedAtUtc = now
            };
        }

        public async Task<DashboardAnalyticsDto> GetAnalyticsAsync()
        {
            var now = DateTime.UtcNow;

            // 1. Book Category Distribution

            var bookCategories = await _context.Books
                .AsNoTracking()
                .GroupBy(book => book.Category)
                .Select(group => new BookCategoryAnalyticsDto
                {
                    Category = group.Key,
                    TotalBookTitles = group.Count(),
                    TotalCopies = group.Sum(book => book.TotalCopies),
                    AvailableCopies = group.Sum(book => book.AvailableCopies)
                })
                .OrderBy(item => item.Category)
                .ToListAsync();


            // 2. Book Issue Statistics

            var currentlyIssued = await _context.BookIssues
                .CountAsync(issue =>
                    issue.Status == BookIssueStatus.Issued);

            var returned = await _context.BookIssues
                .CountAsync(issue =>
                    issue.Status == BookIssueStatus.Returned);

            var overdue = await _context.BookIssues
                .CountAsync(issue =>
                    issue.Status == BookIssueStatus.Issued &&
                    issue.DueDateUtc < now);

            var issueStatistics = new BookIssueAnalyticsDto
            {
                CurrentlyIssued = currentlyIssued,
                Returned = returned,
                Overdue = overdue
            };


            // 3. Monthly Membership Statistics
            // Last 12 calendar months, including the current month.

            var firstMonth = new DateTime(
                now.Year,
                now.Month,
                1,
                0, 0, 0,
                DateTimeKind.Utc).AddMonths(-11);

            var monthlyData = await _context.Members
                .AsNoTracking()
                .Where(member => member.MembershipDate >= firstMonth &&
                                 member.MembershipDate <= now)
                .GroupBy(member => new
                {
                    member.MembershipDate.Year,
                    member.MembershipDate.Month
                })
                .Select(group => new
                {
                    group.Key.Year,
                    group.Key.Month,
                    TotalRegistrations = group.Count()
                })
                .ToListAsync();

            var monthlyLookup = monthlyData.ToDictionary(
                item => (item.Year, item.Month),
                item => item.TotalRegistrations);

            var monthlyMemberships = Enumerable.Range(0, 12)
                .Select(offset =>
                {
                    var month = firstMonth.AddMonths(offset);

                    monthlyLookup.TryGetValue(
                        (month.Year, month.Month),
                        out var registrations);

                    return new MonthlyMembershipAnalyticsDto
                    {
                        Year = month.Year,
                        Month = month.Month,
                        MonthName = month.ToString("MMM"),
                        TotalRegistrations = registrations
                    };
                })
                .ToList();


            // Final Analytics Response

            return new DashboardAnalyticsDto
            {
                BookCategories = bookCategories,
                IssueStatistics = issueStatistics,
                MonthlyMemberships = monthlyMemberships
            };
        }


        public async Task<DashboardRecentActivitiesDto> GetRecentActivitiesAsync()
        {
            // 1. Recently Added Books
            var recentBooks = await _context.Books
                .AsNoTracking()
                .OrderByDescending(book => book.CreatedAtUtc)
                .Take(5)
                .Select(book => new RecentBookDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Category = book.Category,
                    CreatedAtUtc = book.CreatedAtUtc
                })
                .ToListAsync();


            // 2. Recently Registered Members
            var recentMembers = await _context.Members
                .AsNoTracking()
                .OrderByDescending(member => member.MembershipDate)
                .Take(5)
                .Select(member => new RecentMemberDto
                {
                    Id = member.Id,
                    FullName = member.FullName,
                    Email = member.Email,
                    MembershipDate = member.MembershipDate,
                    IsActive = member.IsActive
                })
                .ToListAsync();


            // 3. Recently Issued Books
            var recentBookIssues = await _context.BookIssues
                .AsNoTracking()
                .OrderByDescending(issue => issue.IssuedAtUtc)
                .Take(5)
                .Select(issue => new RecentBookIssueDto
                {
                    Id = issue.Id,
                    BookTitle = issue.Book.Title,
                    MemberName = issue.Member.FullName,
                    IssuedAtUtc = issue.IssuedAtUtc,
                    DueDateUtc = issue.DueDateUtc,
                    Status = issue.Status.ToString()
                })
                .ToListAsync();


            return new DashboardRecentActivitiesDto
            {
                RecentBooks = recentBooks,
                RecentMembers = recentMembers,
                RecentBookIssues = recentBookIssues
            };
        }

        public async Task<MemberDashboardDto?> GetMemberDashboardAsync(string email)
        {
            var now = DateTime.UtcNow;

            var normalizedEmail = email.Trim().ToUpperInvariant();

            // Find the library member using authenticated email.
            var member = await _context.Members
                .AsNoTracking()
                .SingleOrDefaultAsync(m =>
                    m.Email.ToUpper() == normalizedEmail);

            if (member == null || !member.IsActive)
            {
                return null;
            }

            // Get only this member's borrowing records.
            var memberIssues = await _context.BookIssues
                .AsNoTracking()
                .Where(issue => issue.MemberId == member.Id)
                .OrderByDescending(issue => issue.IssuedAtUtc)
                .Select(issue => new MemberDashboardIssueDto
                {
                    IssueId = issue.Id,
                    BookTitle = issue.Book.Title,
                    Author = issue.Book.Author,
                    IssuedAtUtc = issue.IssuedAtUtc,
                    DueDateUtc = issue.DueDateUtc,
                    ReturnedAtUtc = issue.ReturnedAtUtc,
                    Status = issue.Status.ToString(),

                    IsOverdue =
                        issue.Status == BookIssueStatus.Issued &&
                        issue.DueDateUtc < now
                })
                .ToListAsync();

            // Library catalogue information.
            var totalBookTitles = await _context.Books.CountAsync();

            var availableCopies = await _context.Books
                .Select(book => (int?)book.AvailableCopies)
                .SumAsync() ?? 0;

            // Personal borrowing statistics.
            var currentlyIssued = memberIssues.Count(issue =>
                issue.Status == BookIssueStatus.Issued.ToString());

            var overdueBooks = memberIssues.Count(issue =>
                issue.IsOverdue);

            var returnedBooks = memberIssues.Count(issue => issue.Status == BookIssueStatus.Returned.ToString());

            return new MemberDashboardDto
            {
                MemberName = member.FullName,

                TotalBookTitles = totalBookTitles,

                AvailableCopies = availableCopies,

                CurrentlyIssued = currentlyIssued,

                OverdueBooks = overdueBooks,

                ReturnedBooks = returnedBooks,

                GeneratedAtUtc = now,

                MyBookIssues = memberIssues
            };
        }
    }
}
