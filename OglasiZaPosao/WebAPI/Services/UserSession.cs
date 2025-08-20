using Entities;

namespace WebAPI.Services
{
    public class UserSession
    {
        public Korisnik? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;

        public bool IsKandidat =>
            CurrentUser?.TipKorisnika?.Equals("kandidat", StringComparison.OrdinalIgnoreCase) == true;

        public bool IsPoslodavac =>
            CurrentUser?.TipKorisnika?.Equals("poslodavac", StringComparison.OrdinalIgnoreCase) == true;

        public void SignIn(Korisnik korisnik) => CurrentUser = korisnik;
        public void SignOut() => CurrentUser = null;
    }
}