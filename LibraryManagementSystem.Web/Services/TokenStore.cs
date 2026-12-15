
using Microsoft.JSInterop;

namespace LibraryManagementSystem.Web.Services
{
    public class TokenStore
    {
        private const string StorageKey = "library_auth_token";

        private readonly IJSRuntime _jsRuntime;

        public TokenStore(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<string?> GetTokenAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string?>(
                    "sessionStorage.getItem",
                    StorageKey);
            }
            catch (InvalidOperationException)
            {
                // JavaScript is unavailable during prerendering.
                return null;
            }
            catch (JSDisconnectedException)
            {
                return null;
            }
        }

        public async Task SetTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException(
                    "Token cannot be empty.",
                    nameof(token));
            }

            await _jsRuntime.InvokeVoidAsync(
                "sessionStorage.setItem",
                StorageKey,
                token);
        }

        public async Task ClearTokenAsync()
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync(
                    "sessionStorage.removeItem",
                    StorageKey);
            }
            catch (InvalidOperationException)
            {
                // JavaScript is unavailable during prerendering.
            }
            catch (JSDisconnectedException)
            {
                // The browser circuit has disconnected.
            }
        }
    }
}
