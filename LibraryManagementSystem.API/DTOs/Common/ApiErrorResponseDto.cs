
namespace LibraryManagementSystem.API.DTOs.Common
{
    public class ApiErrorResponseDto
    {
        public string Message { get; set; } = string.Empty;

        public int StatusCode { get; set; }

        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
