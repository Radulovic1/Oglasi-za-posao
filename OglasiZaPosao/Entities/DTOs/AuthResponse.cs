using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }

        public string Username { get; set; } = string.Empty; // NazivKorisnika ide ovde
        public string Email { get; set; } = string.Empty;

        public int UserId { get; set; }
        public string Role { get; set; } = string.Empty; // TipKorisnika
    }
}