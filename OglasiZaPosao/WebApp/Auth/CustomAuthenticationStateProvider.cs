using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;
using System.Security.Claims;

namespace WebApp.Auth
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private const string TokenKey = "authToken";

        private readonly IJSRuntime _jsRuntime;
        private readonly IHttpContextAccessor _http;
        private readonly IJwtService _jwtService;

        private readonly ClaimsPrincipal _anonymous =
            new ClaimsPrincipal(new ClaimsIdentity());

        public CustomAuthenticationStateProvider(
            IJSRuntime jsRuntime,
            IHttpContextAccessor httpContextAccessor,
            IJwtService jwtService)
        {
            _jsRuntime = jsRuntime;
            _http = httpContextAccessor;
            _jwtService = jwtService;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", TokenKey);

                if (string.IsNullOrWhiteSpace(token))
                {
                    SetHttpUser(_anonymous);
                    return new AuthenticationState(_anonymous);
                }

                // ✅ REAL JWT validation: signature + issuer + audience + lifetime
                var principal = _jwtService.ValidateToken(token);

                if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
                    SetHttpUser(_anonymous);
                    return new AuthenticationState(_anonymous);
                }

                // Ensure Name/Role claim types behave consistently
                var identity = new ClaimsIdentity(principal.Claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
                var user = new ClaimsPrincipal(identity);

                SetHttpUser(user);
                return new AuthenticationState(user);
            }
            catch
            {
                SetHttpUser(_anonymous);
                return new AuthenticationState(_anonymous);
            }
        }

        public async Task MarkUserAsAuthenticated(string token)
        {
            // Optional but good: validate before accepting token
            var principal = _jwtService.ValidateToken(token);
            if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
            {
                // Don't store bad token
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
                SetHttpUser(_anonymous);
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
                return;
            }

            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);

            var identity = new ClaimsIdentity(principal.Claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
            var user = new ClaimsPrincipal(identity);

            SetHttpUser(user);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);

            SetHttpUser(_anonymous);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }

        private void SetHttpUser(ClaimsPrincipal user)
        {
            if (_http.HttpContext != null)
                _http.HttpContext.User = user;
        }
    }
}