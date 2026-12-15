using System.Net;

namespace LibraryManagementSystem.Web.Services
{
    public class ApiRequestException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public ApiRequestException(
            HttpStatusCode statusCode,
            string message)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public bool IsUnauthorized =>
            StatusCode == HttpStatusCode.Unauthorized;

        public bool IsForbidden =>
            StatusCode == HttpStatusCode.Forbidden;
    }
}
