using BusinessLayer.Abstract;
using BusinessLayer.Implementation;
using DataAccessLayer;
using WebAPI.Components;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Components; 

using Entities;
using Entities.DTO;
using WebAPI.Infrastructure; // <-- za SampleDataSeeder

namespace WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //JWT config za appsettings.json ----
            var jwtSection = builder.Configuration.GetSection("Jwt");
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var key = jwtSection["Key"];
            var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var em) ? em : 60;

            
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddScoped<IKorisnikRepository, KorisnikRepository>();
            builder.Services.AddScoped<IOglasRepository, OglasRepository>();
            builder.Services.AddScoped<IPrijavaRepository, PrijavaRepository>();

            builder.Services.AddScoped<IKorisnikBusiness, KorisnikBusiness>();
            builder.Services.AddScoped<IOglasBusiness, OglasBusiness>();
            builder.Services.AddScoped<IPrijavaBusiness, PrijavaBusiness>();

            builder.Services.AddScoped<WebAPI.Services.UserSession>();
            builder.Services.AddScoped<IKategorijaRepository, KategorijaRepository>();

            // HttpClient factory + BaseAddress via NavigationManager za Login.razor
            builder.Services.AddHttpClient();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped(sp =>
            {
                var nav = sp.GetRequiredService<NavigationManager>();
                return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
            });

            // KWT aoth
            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        ValidAudience = audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? ""))
                    };
                });

            builder.Services.AddAuthorization();

            // Token generator
            builder.Services.AddSingleton<WebAPI.Services.JwtTokenService>();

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

            //API Login - JWT i korisnik info
            app.MapPost("/api/auth/login", (
                [FromBody] LoginDTO login,
                IKorisnikBusiness korisnikBiz,
                WebAPI.Services.JwtTokenService jwt) =>
            {
                if (login is null || string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Password))
                    return Results.BadRequest(new { message = "Email i lozinka su obavezni." });

                var res = korisnikBiz.Login(login);
                if (!res.Success || res.Data is not Korisnik k)
                    return Results.Unauthorized();

                var token = jwt.GenerateToken(k);
                return Results.Ok(new
                {
                    token,
                    user = new
                    {
                        k.IdKorisnika,
                        k.NazivKorisnika,
                        k.EmailKorisnika,
                        k.TipKorisnika
                    }
                });
            });

            // Verifikacija JWT
            app.MapGet("/api/secure/me", [Authorize] (ClaimsPrincipal user) =>
            {
                var id = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
                var name = user.Identity?.Name ?? user.FindFirstValue("unique_name");
                var role = user.FindFirstValue(ClaimTypes.Role);
                return Results.Ok(new { id, name, role });
            });

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            using (var scope = app.Services.CreateScope())
            {
                SampleDataSeeder.Seed(scope.ServiceProvider);
            }

            app.Run();
        }
    }
}
