
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManagementSystem.Web.Services;

public class AuthenticatedApiClient
{
    private readonly IHttpClientFactory _factory;
    private readonly TokenStore _tokenStore;
    private readonly CustomAuthenticationStateProvider _authenticationProvider;

    public AuthenticatedApiClient(
        IHttpClientFactory factory,
        TokenStore tokenStore,
        CustomAuthenticationStateProvider authenticationProvider)
    {
        _factory = factory;
        _tokenStore = tokenStore;
        _authenticationProvider = authenticationProvider;
    }

    public async Task<HttpClient> CreateClientAsync()
{
    var client = _factory.CreateClient("LibraryApi");
    client.DefaultRequestHeaders.Authorization = null;

    var token = await _tokenStore.GetTokenAsync();

    if (string.IsNullOrWhiteSpace(token))
        return client;

    try
    {
        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
        {
            await ClearSessionAsync();
            return client;
        }

        var jwt = handler.ReadJwtToken(token);

        if (jwt.ValidTo == DateTime.MinValue ||
            jwt.ValidTo <= DateTime.UtcNow.AddSeconds(30))
        {
            await ClearSessionAsync();
            return client;
        }

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
    catch
    {
        await ClearSessionAsync();
    }

    return client;
}

private async Task ClearSessionAsync()
{
    await _tokenStore.ClearTokenAsync();
    _authenticationProvider.NotifyAuthenticationChanged();
}

    public async Task<T?> GetFromJsonAsync<T>(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateClientAsync();
        using var response = await client.GetAsync(url, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<T>(
            cancellationToken: cancellationToken);
    }

    public async Task PostAsJsonAsync<T>(
        string url,
        T data,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateClientAsync();
        using var response = await client.PostAsJsonAsync(
            url, data, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task PutAsJsonAsync<T>(
        string url,
        T data,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateClientAsync();
        using var response = await client.PutAsJsonAsync(
            url, data, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateClientAsync();
        using var response = await client.DeleteAsync(url, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task PatchAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateClientAsync();
        using var response = await client.PatchAsync(
            url, content: null, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task PostAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var client = await CreateClientAsync();
        using var response = await client.PostAsync(
            url, content: null, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        var message = await ReadErrorMessageAsync(
            response, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            await ClearSessionAsync();

        throw new ApiRequestException(response.StatusCode, message);
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var fallback = response.StatusCode switch
        {
            HttpStatusCode.BadRequest =>
                "The request contains invalid information.",

            HttpStatusCode.Unauthorized =>
                "Your session is invalid or has expired. Please log in again.",

            HttpStatusCode.Forbidden =>
                "You do not have permission to perform this operation.",

            HttpStatusCode.NotFound =>
                "The requested resource was not found.",

            HttpStatusCode.Conflict =>
                "The request conflicts with existing data.",

            HttpStatusCode.InternalServerError =>
                "A server error occurred. Please try again later.",

            _ => $"The API request failed with status {(int)response.StatusCode}."
        };

        try
        {
            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (string.IsNullOrWhiteSpace(content))
                return fallback;

            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            foreach (var propertyName in new[]
                     { "message", "detail", "title" })
            {
                if (root.ValueKind == JsonValueKind.Object &&
                    root.TryGetProperty(propertyName, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                {
                    var text = value.GetString();

                    if (!string.IsNullOrWhiteSpace(text))
                        return text;
                }
            }

            // ASP.NET Core validation error response.
            if (root.ValueKind == JsonValueKind.Object &&
                root.TryGetProperty("errors", out var errors) &&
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
            // Return the status-specific fallback for non-JSON responses.
        }

        return fallback;
    }
}
