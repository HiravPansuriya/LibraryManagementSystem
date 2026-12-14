using LibraryManagementSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {

        }

        public DbSet<Book> Books { get; set; }

        public DbSet<Member> Members { get; set; }

        public DbSet<BookIssue> BookIssues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Book Configuration

            modelBuilder.Entity<Book>()
                .HasIndex(b => b.ISBN)
                .IsUnique();

            modelBuilder.Entity<Book>()
                .ToTable(table => table.HasCheckConstraint(
                    "CK_Books_CopyCounts",
                    "[TotalCopies] >= 0 AND " +
                    "[AvailableCopies] >= 0 AND " +
                    "[AvailableCopies] <= [TotalCopies]"));

            // Member Configuration

            modelBuilder.Entity<Member>()
                .HasIndex(m => m.Email)
                .IsUnique();

            // BookIssue Configuration

            modelBuilder.Entity<BookIssue>()
                .Property(i => i.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<BookIssue>()
                .HasOne(i => i.Book)
                .WithMany(b => b.Issues)
                .HasForeignKey(i => i.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookIssue>()
                .HasOne(i => i.Member)
                .WithMany(m => m.Issues)
                .HasForeignKey(i => i.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}