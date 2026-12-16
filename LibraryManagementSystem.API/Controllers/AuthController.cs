using System.Security.Claims;
using LibraryManagementSystem.API.DTOs.Auth;
using LibraryManagementSystem.API.DTOs.Common;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterRequestDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            return Ok(result);
        }

        // POST: api/auth/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            return Ok(result);
        }

        // GET: api/auth/profile
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var profile = await _authService.GetProfileAsync(userId);

            if (profile == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "User profile not found.",
                    StatusCode = StatusCodes.Status404NotFound
                });
            }

            return Ok(profile);
        }

        // PUT: api/auth/profile
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateProfileDto dto)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var profile = await _authService.UpdateProfileAsync(userId, dto);

            if (profile == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "User profile not found.",
                    StatusCode = StatusCodes.Status404NotFound
                });
            }

            return Ok(profile);
        }

        // POST: api/auth/change-password
        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDto dto)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            await _authService.ChangePasswordAsync(userId, dto);

            return Ok(new
            {
                message = "Password changed successfully."
            });
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(rawId, out userId) && userId > 0;
        }
    }
}
