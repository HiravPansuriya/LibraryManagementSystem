
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace LibraryManagementSystem.Web.Services
{
    public class CustomAuthenticationStateProvider
        : AuthenticationStateProvider
    {
        private readonly TokenStore _tokenStore;

        public CustomAuthenticationStateProvider(
            TokenStore tokenStore)
        {
            _tokenStore = tokenStore;
        }

        public override async Task<AuthenticationState>
            GetAuthenticationStateAsync()
        {
            var token = await _tokenStore.GetTokenAsync();

            if (string.IsNullOrWhiteSpace(token))
                return Anonymous();

            try
            {
                var handler = new JwtSecurityTokenHandler();

                if (!handler.CanReadToken(token))
                {
                    await _tokenStore.ClearTokenAsync();
                    return Anonymous();
                }

                var jwt = handler.ReadJwtToken(token);

                if (jwt.ValidTo == DateTime.MinValue ||
                    jwt.ValidTo <= DateTime.UtcNow.AddSeconds(30))
                {
                    await _tokenStore.ClearTokenAsync();
                    return Anonymous();
                }

                var claims = new List<Claim>();

                foreach (var claim in jwt.Claims)
                {
                    switch (claim.Type)
                    {
                        case "role":
                        case "roles":
                        case "http://schemas.microsoft.com/ws/2008/06/identity/claims/role":
                            claims.Add(
                                new Claim(ClaimTypes.Role, claim.Value));
                            break;

                        case "sub":
                        case "nameid":
                        case "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier":
                            claims.Add(
                                new Claim(ClaimTypes.NameIdentifier, claim.Value));
                            break;

                        case "name":
                        case "unique_name":
                        case "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name":
                            claims.Add(
                                new Claim(ClaimTypes.Name, claim.Value));
                            break;

                        case "email":
                        case "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress":
                            claims.Add(
                                new Claim(ClaimTypes.Email, claim.Value));
                            break;

                        default:
                            claims.Add(claim);
                            break;
                    }
                }

                var identity = new ClaimsIdentity(
                    claims,
                    authenticationType: "JWT",
                    nameType: ClaimTypes.Name,
                    roleType: ClaimTypes.Role);

                return new AuthenticationState(
                    new ClaimsPrincipal(identity));
            }
            catch
            {
                await _tokenStore.ClearTokenAsync();
                return Anonymous();
            }
        }

        public void NotifyAuthenticationChanged()
        {
            NotifyAuthenticationStateChanged(
                GetAuthenticationStateAsync());
        }

        public async Task InitializeAuthenticationAsync()
        {
            NotifyAuthenticationChanged();

            await Task.CompletedTask;
        }

        private static AuthenticationState Anonymous()
        {
            return new AuthenticationState(
                new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }
}
