using LibraryManagementSystem.API.Configuration;
using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.DTOs.Auth;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace LibraryManagementSystem.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly LibraryDbContext _context;

        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        private readonly JwtSettings _jwtSettings;

        public AuthService(
            LibraryDbContext context,
            IPasswordHasher<ApplicationUser> passwordHasher,
            IOptions<JwtSettings> jwtOptions)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtSettings = jwtOptions.Value;
        }

        // REGISTER USER (and auto-link/create Member record)
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToUpperInvariant();
            var memberEmail = dto.Email.Trim().ToLowerInvariant();
            var fullName = dto.FullName.Trim();

            var existingUser = await _context.Users
                .AnyAsync(u => u.NormalizedEmail == normalizedEmail);

            if (existingUser)
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            var useTransaction = _context.Database.IsRelational();
            await using var transaction = useTransaction
                ? await _context.Database.BeginTransactionAsync()
                : null;

            try
            {
                var user = new ApplicationUser
                {
                    FullName = fullName,
                    Email = dto.Email.Trim(),
                    NormalizedEmail = normalizedEmail,
                    Role = UserRoles.Member,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                };

                user.PasswordHash = _passwordHasher.HashPassword(
                    user,
                    dto.Password);

                _context.Users.Add(user);

                // Ensure a matching library Member record exists for this email.
                var existingMember = await _context.Members
                    .FirstOrDefaultAsync(m => m.Email.ToLower() == memberEmail);

                if (existingMember == null)
                {
                    var member = new Member
                    {
                        FullName = fullName,
                        Email = memberEmail,
                        MembershipDate = DateTime.UtcNow,
                        IsActive = true
                    };

                    _context.Members.Add(member);
                }

                await _context.SaveChangesAsync();

                if (transaction != null)
                {
                    await transaction.CommitAsync();
                }

                return GenerateAuthResponse(user);
            }
            catch
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync();
                }

                throw;
            }
        }

        // LOGIN USER
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToUpperInvariant();

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.NormalizedEmail == normalizedEmail);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            if (passwordResult ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(
                    user,
                    dto.Password);

                await _context.SaveChangesAsync();
            }

            return GenerateAuthResponse(user);
        }

        // GET USER PROFILE
        public async Task<UserProfileDto?> GetProfileAsync(int userId)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            var lowerEmail = user.Email.Trim().ToLowerInvariant();

            var member = await _context.Members
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Email.ToLower() == lowerEmail);

            return new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                PhoneNumber = member?.PhoneNumber,
                Address = member?.Address,
                MembershipDate = member?.MembershipDate,
                IsActive = user.IsActive
            };
        }

        // UPDATE USER PROFILE
        public async Task<UserProfileDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            var trimmedName = dto.FullName.Trim();
            user.FullName = trimmedName;

            var lowerEmail = user.Email.Trim().ToLowerInvariant();
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Email.ToLower() == lowerEmail);

            if (member != null)
            {
                member.FullName = trimmedName;
                member.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber)
                    ? null
                    : dto.PhoneNumber.Trim();
                member.Address = string.IsNullOrWhiteSpace(dto.Address)
                    ? null
                    : dto.Address.Trim();
            }

            await _context.SaveChangesAsync();

            return new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                PhoneNumber = member?.PhoneNumber,
                Address = member?.Address,
                MembershipDate = member?.MembershipDate,
                IsActive = user.IsActive
            };
        }

        // CHANGE PASSWORD
        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null || !user.IsActive)
            {
                throw new KeyNotFoundException("User account not found.");
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.CurrentPassword);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                throw new ArgumentException(
                    "Current password is incorrect.");
            }

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                dto.NewPassword);

            await _context.SaveChangesAsync();
        }

        // JWT Generation
        private AuthResponseDto GenerateAuthResponse(ApplicationUser user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(ClaimTypes.Name,
                    user.FullName),

                new Claim(ClaimTypes.Email,
                    user.Email),

                new Claim(ClaimTypes.Role,
                    user.Role)
            };

            var expiresAt = DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpirationMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return new AuthResponseDto
            {
                Token = tokenString,
                ExpiresAtUtc = expiresAt,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

    }
}
