
using System.Net;

namespace LibraryManagementSystem.Web.Services
{
    public class ApiRequestException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public Dictionary<string, string[]> Errors { get; }

        public ApiRequestException(
            HttpStatusCode statusCode,
            string message,
            Dictionary<string, string[]>? errors = null)
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? new Dictionary<string, string[]>();
        }
    }
}
