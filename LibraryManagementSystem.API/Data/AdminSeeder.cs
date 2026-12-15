using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.API.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<LibraryDbContext>();

            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<
                    IPasswordHasher<ApplicationUser>>();

            var fullName = configuration[
                "InitialAdmin:FullName"];

            var email = configuration[
                "InitialAdmin:Email"];

            var password = configuration[
                "InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 12)
            {
                throw new InvalidOperationException(
                    "Valid initial Admin configuration is required.");
            }

            var normalizedEmail = email.Trim().ToUpperInvariant();

            var existingAdmin = await context.Users
                .FirstOrDefaultAsync(u =>
                    u.NormalizedEmail == normalizedEmail);

            if (existingAdmin != null)
            {
                if (existingAdmin.Role != UserRoles.Admin)
                {
                    throw new InvalidOperationException(
                        "Configured Admin email belongs to a non-Admin account.");
                }

                return;
            }

            var admin = new ApplicationUser
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                NormalizedEmail = normalizedEmail,
                Role = UserRoles.Admin,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            admin.PasswordHash = passwordHasher.HashPassword(
                admin,
                password);

            context.Users.Add(admin);

            await context.SaveChangesAsync();
        }
    }
}
