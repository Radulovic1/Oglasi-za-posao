using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebApp.Auth
{
    public class CustomAuthenticationStateProvider
        : AuthenticationStateProvider
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly ClaimsPrincipal _anonymous =
            new ClaimsPrincipal(new ClaimsIdentity());

        public CustomAuthenticationStateProvider(
            IJSRuntime jsRuntime,
            IHttpContextAccessor httpContextAccessor)
        {
            _jsRuntime = jsRuntime;
            _httpContextAccessor = httpContextAccessor;
        }

        public override async Task<AuthenticationState>
            GetAuthenticationStateAsync()
        {
            try
            {
                var token =
                    await _jsRuntime.InvokeAsync<string>(
                        "localStorage.getItem",
                        "authToken");

                if (string.IsNullOrWhiteSpace(token))
                    return new AuthenticationState(_anonymous);

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                var identity =
                    new ClaimsIdentity(
                        jwtToken.Claims,
                        "jwt",
                        ClaimTypes.Name,
                        ClaimTypes.Role);

                var user =
                    new ClaimsPrincipal(identity);

                if (_httpContextAccessor.HttpContext != null)
                    _httpContextAccessor.HttpContext.User = user;

                return new AuthenticationState(user);
            }
            catch
            {
                return new AuthenticationState(_anonymous);
            }
        }

        public async Task MarkUserAsAuthenticated(string token)
        {
            await _jsRuntime.InvokeVoidAsync(
                "localStorage.setItem",
                "authToken",
                token);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var identity =
                new ClaimsIdentity(
                    jwtToken.Claims,
                    "jwt",
                    ClaimTypes.Name,
                    ClaimTypes.Role);

            var user =
                new ClaimsPrincipal(identity);

            if (_httpContextAccessor.HttpContext != null)
                _httpContextAccessor.HttpContext.User = user;

            NotifyAuthenticationStateChanged(
                Task.FromResult(
                    new AuthenticationState(user)));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await _jsRuntime.InvokeVoidAsync(
                "localStorage.removeItem",
                "authToken");

            if (_httpContextAccessor.HttpContext != null)
                _httpContextAccessor.HttpContext.User = _anonymous;

            NotifyAuthenticationStateChanged(
                Task.FromResult(
                    new AuthenticationState(_anonymous)));
        }
    }
}