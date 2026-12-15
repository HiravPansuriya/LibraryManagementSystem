using LibraryManagementSystem.API.DTOs.Auth;

namespace LibraryManagementSystem.API.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);

        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    }
}