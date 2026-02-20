using BusinessLayer.Abstract;
using BusinessLayer.Impl;
using DAL.Abstract;
using DAL.Impl;
using Entities.Configuration;
using WebApp.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddCascadingAuthenticationState();

            builder.Services.AddAuthentication("Cookies")
                .AddCookie("Cookies", options =>
                {
                    options.LoginPath = "/login";
                });

            builder.Services.AddAuthorization();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<WebApp.Auth.CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(
                sp => sp.GetRequiredService<WebApp.Auth.CustomAuthenticationStateProvider>());

            var jwt = builder.Configuration
                .GetSection("JwtSettings")
                .Get<JwtSettings>()
                ?? throw new Exception("JwtSettings missing in configuration");

            builder.Services.AddSingleton(jwt);

            builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
            builder.Services.AddScoped<IKategorijaRepository, KategorijaRepository>();
            builder.Services.AddScoped<IOglasRepository, OglasRepository>();
            builder.Services.AddScoped<IPrijavaRepository, PrijavaRepository>();

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtService, JwtService>();

            builder.Services.AddScoped<IKategorijaBusiness, KategorijaBusiness>();
            builder.Services.AddScoped<IKorisnikBusiness, KorisnikBusiness>();
            builder.Services.AddScoped<IOglasBusiness, OglasBusiness>();
            builder.Services.AddScoped<IPrijavaBusiness, PrijavaBusiness>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}