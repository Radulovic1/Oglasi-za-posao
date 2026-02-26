using BusinessLayer.Abstract;
using BusinessLayer.Impl;
using DAL.Abstract;
using DAL.Impl;
using Entities.Configuration;
using Microsoft.AspNetCore.Components.Authorization;
using WebApp.Auth;
using WebApp.Components;

namespace WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Blazor auth (UI-side)
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

            builder.Services.AddScoped<CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(
                sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());

            // JWT settings
            var jwt = builder.Configuration
                .GetSection("JwtSettings")
                .Get<JwtSettings>()
                ?? throw new Exception("JwtSettings missing in configuration");

            builder.Services.AddSingleton(jwt);

            // Repos
            builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
            builder.Services.AddScoped<IKategorijaRepository, KategorijaRepository>();
            builder.Services.AddScoped<IOglasRepository, OglasRepository>();
            builder.Services.AddScoped<IPrijavaRepository, PrijavaRepository>();

            // Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtService, JwtService>();

            builder.Services.AddScoped<IKategorijaBusiness, KategorijaBusiness>();
            builder.Services.AddScoped<IKorisnikBusiness, KorisnikBusiness>();
            builder.Services.AddScoped<IOglasBusiness, OglasBusiness>();
            builder.Services.AddScoped<IPrijavaBusiness, PrijavaBusiness>();

            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            // NEMA app.UseAuthentication();
            // NEMA app.UseAuthorization();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}