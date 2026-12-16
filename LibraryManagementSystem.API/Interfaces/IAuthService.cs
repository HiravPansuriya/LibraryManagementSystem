using LibraryManagementSystem.API.DTOs.Auth;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);

        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);

        Task<UserProfileDto?> GetProfileAsync(int userId);

        Task<UserProfileDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto);

        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    }
}
