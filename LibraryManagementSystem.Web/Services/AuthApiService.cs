
using System.Net.Http.Json;
using System.Text.Json;
using LibraryManagementSystem.Web.Models.Auth;

namespace LibraryManagementSystem.Web.Services
{
    public class AuthApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TokenStore _tokenStore;
        private readonly CustomAuthenticationStateProvider _authenticationProvider;
        private readonly AuthenticatedApiClient _apiClient;

        public AuthApiService(
            IHttpClientFactory httpClientFactory,
            TokenStore tokenStore,
            CustomAuthenticationStateProvider authenticationProvider,
            AuthenticatedApiClient apiClient)
        {
            _httpClientFactory = httpClientFactory;
            _tokenStore = tokenStore;
            _authenticationProvider = authenticationProvider;
            _apiClient = apiClient;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            using var client =
                _httpClientFactory.CreateClient("LibraryApi");

            using var response = await client.PostAsJsonAsync(
                "api/auth/login", request);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    await ReadErrorMessageAsync(response));
            }

            var result = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            if (result == null ||
                string.IsNullOrWhiteSpace(result.Token))
            {
                throw new InvalidOperationException(
                    "The server returned an invalid login response.");
            }

            await _tokenStore.SetTokenAsync(result.Token);

            _authenticationProvider.NotifyAuthenticationChanged();

            return result;
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            using var client =
                _httpClientFactory.CreateClient("LibraryApi");

            using var response = await client.PostAsJsonAsync(
                "api/auth/register", request);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    await ReadErrorMessageAsync(response));
            }

            var result = await response.Content
                .ReadFromJsonAsync<AuthResponse>();

            if (result == null ||
                string.IsNullOrWhiteSpace(result.Token))
            {
                throw new InvalidOperationException(
                    "The server returned an invalid registration response.");
            }

            await _tokenStore.SetTokenAsync(result.Token);

            _authenticationProvider.NotifyAuthenticationChanged();

            return result;
        }

        public async Task LogoutAsync()
        {
            await _tokenStore.ClearTokenAsync();

            _authenticationProvider.NotifyAuthenticationChanged();
        }

        public async Task<UserProfileDto?> GetProfileAsync()
        {
            return await _apiClient.GetFromJsonAsync<UserProfileDto>(
                "api/auth/profile");
        }

        public async Task UpdateProfileAsync(UpdateProfileModel model)
        {
            await _apiClient.PutAsJsonAsync(
                "api/auth/profile",
                model);
        }

        public async Task ChangePasswordAsync(ChangePasswordModel model)
        {
            await _apiClient.PostAsJsonAsync(
                "api/auth/change-password",
                model);
        }

        private static async Task<string> ReadErrorMessageAsync(
            HttpResponseMessage response)
        {
            var defaultMessage = response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized =>
                    "Invalid email or password.",

                System.Net.HttpStatusCode.Conflict =>
                    "An account with this email may already exist.",

                System.Net.HttpStatusCode.BadRequest =>
                    "Please check the information you entered.",

                _ => "The authentication request could not be completed."
            };

            try
            {
                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    return defaultMessage;

                using var document = JsonDocument.Parse(content);

                var root = document.RootElement;

                foreach (var property in new[] { "message", "detail", "title" })
                {
                    if (root.TryGetProperty(property, out var element) &&
                        element.ValueKind == JsonValueKind.String)
                    {
                        var message = element.GetString();

                        if (!string.IsNullOrWhiteSpace(message))
                            return message;
                    }
                }

                if (root.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == JsonValueKind.Object)
                {
                    foreach (var error in errors.EnumerateObject())
                    {
                        if (error.Value.ValueKind != JsonValueKind.Array)
                            continue;

                        foreach (var item in error.Value.EnumerateArray())
                        {
                            if (item.ValueKind == JsonValueKind.String)
                            {
                                var message = item.GetString();

                                if (!string.IsNullOrWhiteSpace(message))
                                    return message;
                            }
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // Use the default message.
            }

            return defaultMessage;
        }
    }
}
