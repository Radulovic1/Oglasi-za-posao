using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Services
{
    public class JwtTokenService
    {
        private readonly string _issuer;
        private readonly string _audience;
        private readonly string _key;
        private readonly int _expiryMinutes;

        public JwtTokenService(IConfiguration configuration)
        {
            var section = configuration.GetSection("Jwt");
            _issuer = section["Issuer"] ?? "OglasiZaPosao";
            _audience = section["Audience"] ?? "OglasiZaPosaoClient";
            _key = section["Key"] ?? "CHANGE_ME_TO_A_LONG_RANDOM_SECRET_32+_CHARS";
            _expiryMinutes = int.TryParse(section["ExpiryMinutes"], out var m) ? m : 60;
        }

        public string GenerateToken(Korisnik korisnik)
        {
            // Map DB value to a normalized role name for [Authorize(Roles="...")]
            var role = (korisnik.TipKorisnika ?? "")
                .Trim()
                .ToLowerInvariant() switch
            {
                "poslodavac" => "Poslodavac",
                "kandidat" => "Kandidat",
                _ => "Korisnik"
            };

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, korisnik.IdKorisnika.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, korisnik.NazivKorisnika ?? $"korisnik#{korisnik.IdKorisnika}"),
                new Claim(JwtRegisteredClaimNames.Email, korisnik.EmailKorisnika ?? string.Empty),
                new Claim(ClaimTypes.Role, role) // for [Authorize(Roles="Poslodavac")] etc.
            };

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(_expiryMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}