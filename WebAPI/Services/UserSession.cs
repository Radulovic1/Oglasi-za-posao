using System;
using Entities;

namespace WebAPI.Services
{
    public class UserSession
    {
        public Korisnik? CurrentUser { get; private set; }
        public string? JwtToken { get; private set; }

        public bool IsLoggedIn => CurrentUser != null && !string.IsNullOrEmpty(JwtToken);
        public bool IsKandidat => string.Equals(CurrentUser?.TipKorisnika, "kandidat", StringComparison.OrdinalIgnoreCase);
        public bool IsPoslodavac => string.Equals(CurrentUser?.TipKorisnika, "poslodavac", StringComparison.OrdinalIgnoreCase);

        public event Action? Changed;

        public void SignIn(Korisnik user, string token)
        {
            CurrentUser = user;
            JwtToken = token;
            Changed?.Invoke();
        }

        public void SignOut()
        {
            CurrentUser = null;
            JwtToken = null;
            Changed?.Invoke();
        }
    }
}