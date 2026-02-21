using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;
using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;
using Microsoft.AspNetCore.Http;
namespace BusinessLayer.Impl
{
    public class KorisnikBusiness : IKorisnikBusiness
    {
        private readonly IKorisnikRepository _repo;
        private readonly IOglasRepository _oglasRepo;
        private readonly IHttpContextAccessor _http;

        public KorisnikBusiness(
            IKorisnikRepository repo,
            IOglasRepository oglasRepo,
            IHttpContextAccessor http)
        {
            _repo = repo;
            _oglasRepo = oglasRepo;
            _http = http;
        }

        public List<Korisnik> GetKorisnici() => _repo.GetAll();

        public Korisnik GetCurrentUser()
        {
            var user = _http.HttpContext?.User;

            if (user == null || !user.Identity!.IsAuthenticated)
                return new Korisnik();

            var naziv = user.Identity.Name;

            if (naziv == null)
                return new Korisnik();

            return _repo.GetByNazivKorisnika(naziv);
        }

        public bool IsCurrentUser(int id)
        {
            var current = GetCurrentUser();
            return current.IdKorisnika == id;
        }

        public bool IsAdmin()
        {
            var user = _http.HttpContext?.User;

            if (user == null)
                return false;

            if (!user.Identity!.IsAuthenticated)
                return false;

            return user.IsInRole("Admin");
        }

        public void SuspendKorisnik(int id)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može suspendovati korisnike.");

            var korisnik = _repo.Get(id);

            if (korisnik.TipKorisnika == "Admin")
                throw new UnauthorizedAccessException("Admin se ne može suspendovati.");

            korisnik.Suspendovan = true;
            _repo.Update(korisnik);
        }

        public void UnsuspendKorisnik(int id)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može od-suspendovati korisnike.");

            var korisnik = _repo.Get(id);

            if (korisnik.TipKorisnika == "Admin")
                throw new UnauthorizedAccessException("Admin se ne može suspendovati.");

            korisnik.Suspendovan = false;
            _repo.Update(korisnik);
        }

        public Korisnik GetById(int id) => _repo.Get(id);

        public void DeleteKorisnik(int id)
        {
            if (!IsCurrentUser(id))
                throw new UnauthorizedAccessException("Možete obrisati samo svoj nalog.");

            _oglasRepo.CloseAllByPoslodavacId(id);

            _repo.Delete(id);
        }

        public void UpdateKorisnik(Korisnik updated, string? newPassword)
        {
            if (!IsCurrentUser(updated.IdKorisnika))
                throw new UnauthorizedAccessException("Možete menjati samo svoj nalog.");

            var existing = _repo.Get(updated.IdKorisnika);

            if (existing == null || existing.IdKorisnika == 0)
                throw new Exception("Korisnik nije pronađen.");

            if (string.IsNullOrWhiteSpace(updated.NazivKorisnika))
                throw new Exception("Naziv korisnika je obavezan.");

            var usernameOwner = _repo.GetByNazivKorisnika(updated.NazivKorisnika);

            if (usernameOwner != null &&
                usernameOwner.IdKorisnika != 0 &&
                usernameOwner.IdKorisnika != updated.IdKorisnika)
                throw new Exception("Naziv korisnika već postoji.");

            if (string.IsNullOrWhiteSpace(updated.EmailKorisnika))
                throw new Exception("Email je obavezan.");

            if (!IsValidEmail(updated.EmailKorisnika))
                throw new Exception("Email format nije validan.");

            var emailOwner = _repo.GetByEmail(updated.EmailKorisnika);

            if (emailOwner != null &&
                emailOwner.IdKorisnika != 0 &&
                emailOwner.IdKorisnika != updated.IdKorisnika)
                throw new Exception("Email već postoji.");

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (newPassword.Length < 6)
                    throw new Exception("Password mora imati najmanje 6 karaktera.");

                existing.LozinkaHashKorisnika =
                    BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            existing.NazivKorisnika = updated.NazivKorisnika;
            existing.EmailKorisnika = updated.EmailKorisnika;
            existing.OpisKorisnika = updated.OpisKorisnika ?? "";
            existing.VestineKorisnika = updated.VestineKorisnika ?? "";

            _repo.Update(existing);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(
                email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                System.Text.RegularExpressions.RegexOptions.CultureInvariant
            );
        }
    }
}