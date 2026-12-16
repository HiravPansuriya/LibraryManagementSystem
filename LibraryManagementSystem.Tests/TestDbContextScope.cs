using LibraryManagementSystem.API.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Tests
{
    public sealed class TestDbContextScope : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        public LibraryDbContext Context { get; }

        private TestDbContextScope(SqliteConnection connection, LibraryDbContext context)
        {
            _connection = connection;
            Context = context;
        }

        public static async Task<TestDbContextScope> CreateAsync()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new LibraryDbContext(options);
            await context.Database.EnsureCreatedAsync();

            return new TestDbContextScope(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
