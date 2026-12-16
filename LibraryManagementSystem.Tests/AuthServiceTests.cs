using LibraryManagementSystem.API.Configuration;
using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.DTOs.Auth;
using LibraryManagementSystem.API.Models;
using LibraryManagementSystem.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Xunit;

namespace LibraryManagementSystem.Tests
{
    public class AuthServiceTests
    {
        private static AuthService CreateAuthService(TestDbContextScope scope)
        {
            var hasher = new PasswordHasher<ApplicationUser>();
            var jwt = Options.Create(new JwtSettings
            {
                Key = "ThisIsASecretTestKeyWithAtLeast32Characters!",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60
            });

            return new AuthService(scope.Context, hasher, jwt);
        }

        [Fact]
        public async Task RegisterAsync_CreatesUserAndLinkedMember_AndEnablesMemberDashboard()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var authService = CreateAuthService(scope);
            var dashboardService = new DashboardService(scope.Context);

            var response = await authService.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Alice Reader",
                Email = "Alice@Example.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!"
            });

            Assert.Equal(UserRoles.Member, response.Role);
            Assert.False(string.IsNullOrWhiteSpace(response.Token));

            var member = await scope.Context.Members.SingleOrDefaultAsync(m => m.Email == "alice@example.com");
            Assert.NotNull(member);
            Assert.Equal("Alice Reader", member.FullName);
            Assert.True(member.IsActive);

            var dashboard = await dashboardService.GetMemberDashboardAsync("Alice@Example.com");
            Assert.NotNull(dashboard);
            Assert.Equal("Alice Reader", dashboard.MemberName);
        }

        [Fact]
        public async Task RegisterAsync_WhenMemberAlreadyExists_DoesNotDuplicateMember()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            scope.Context.Members.Add(new Member
            {
                FullName = "Existing Member",
                Email = "existing@example.com",
                IsActive = true
            });
            await scope.Context.SaveChangesAsync();

            var authService = CreateAuthService(scope);
            await authService.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Existing Member",
                Email = "existing@example.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!"
            });

            var memberCount = await scope.Context.Members.CountAsync(m => m.Email == "existing@example.com");
            Assert.Equal(1, memberCount);
        }

        [Fact]
        public async Task UpdateProfileAsync_UpdatesUserAndMemberDetails()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var authService = CreateAuthService(scope);

            var auth = await authService.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Bob Smith",
                Email = "bob@example.com",
                Password = "Password123!",
                ConfirmPassword = "Password123!"
            });

            var updated = await authService.UpdateProfileAsync(auth.UserId, new UpdateProfileDto
            {
                FullName = "Robert Smith",
                PhoneNumber = "555-0199",
                Address = "123 Library Lane"
            });

            Assert.NotNull(updated);
            Assert.Equal("Robert Smith", updated.FullName);
            Assert.Equal("555-0199", updated.PhoneNumber);
            Assert.Equal("123 Library Lane", updated.Address);

            var member = await scope.Context.Members.SingleAsync(m => m.Email == "bob@example.com");
            Assert.Equal("Robert Smith", member.FullName);
            Assert.Equal("555-0199", member.PhoneNumber);
        }

        [Fact]
        public async Task ChangePasswordAsync_ValidatesCurrentPasswordAndUpdatesHash()
        {
            await using var scope = await TestDbContextScope.CreateAsync();
            var authService = CreateAuthService(scope);

            var auth = await authService.RegisterAsync(new RegisterRequestDto
            {
                FullName = "Carol Danvers",
                Email = "carol@example.com",
                Password = "OldPassword1!",
                ConfirmPassword = "OldPassword1!"
            });

            await Assert.ThrowsAsync<ArgumentException>(() =>
                authService.ChangePasswordAsync(auth.UserId, new ChangePasswordDto
                {
                    CurrentPassword = "WrongPassword!",
                    NewPassword = "NewPassword2!",
                    ConfirmPassword = "NewPassword2!"
                }));

            await authService.ChangePasswordAsync(auth.UserId, new ChangePasswordDto
            {
                CurrentPassword = "OldPassword1!",
                NewPassword = "NewPassword2!",
                ConfirmPassword = "NewPassword2!"
            });

            var loginResult = await authService.LoginAsync(new LoginRequestDto
            {
                Email = "carol@example.com",
                Password = "NewPassword2!"
            });
            Assert.Equal("carol@example.com", loginResult.Email);
        }
    }
}
