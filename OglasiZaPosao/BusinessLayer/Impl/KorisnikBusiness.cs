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
    // Business sloj za rad sa korisnicima.
    // Ovde se radi:
    // - citanje trenutnog korisnika iz tokena (HttpContext.User)
    // - provere "da li je admin" i "da li je trenutni korisnik"
    // - suspend/unsuspend (samo admin)
    // - update profila (samo svoj nalog)
    // - brisanje svog naloga (uz zatvaranje oglasa poslodavca)
    public class KorisnikBusiness : IKorisnikBusiness
    {
        // Repo za korisnike (CRUD)
        private readonly IKorisnikRepository _repo;

        // Repo za oglase (koristi se npr. da se zatvore oglasi poslodavca pre brisanja naloga)
        private readonly IOglasRepository _oglasRepo;

        // HttpContext za claims (ulogovan korisnik i role)
        private readonly IHttpContextAccessor _http;

        // DI: ubacujemo repoe i http accessor
        public KorisnikBusiness(
            IKorisnikRepository repo,
            IOglasRepository oglasRepo,
            IHttpContextAccessor http)
        {
            _repo = repo;
            _oglasRepo = oglasRepo;
            _http = http;
        }

        // Vraca sve korisnike (listanje - tipicno admin stranica)
        public List<Korisnik> GetKorisnici() => _repo.GetAll();

        // Vraca trenutno ulogovanog korisnika na osnovu HttpContext.User.Identity.Name (username)
        // Ako nije ulogovan, vraca prazan Korisnik (IdKorisnika=0).
        public Korisnik GetCurrentUser()
        {
            var user = _http.HttpContext?.User;

            // Nije ulogovan
            if (user == null || !user.Identity!.IsAuthenticated)
                return new Korisnik();

            // Username iz identity-ja (postavljen u auth pipeline-u)
            var naziv = user.Identity.Name;

            if (naziv == null)
                return new Korisnik();

            // Dohvatanje korisnika iz baze po username-u
            return _repo.GetByNazivKorisnika(naziv);
        }

        // Provera da li je dati id isti kao id trenutno ulogovanog korisnika
        public bool IsCurrentUser(int id)
        {
            var current = GetCurrentUser();
            return current.IdKorisnika == id;
        }

        // Provera role "Admin" direktno iz HttpContext claims-a
        public bool IsAdmin()
        {
            var user = _http.HttpContext?.User;

            if (user == null)
                return false;

            if (!user.Identity!.IsAuthenticated)
                return false;

            return user.IsInRole("Admin");
        }

        // Suspenduje korisnika - samo admin
        // Zabranjeno suspendovanje admin naloga
        public void SuspendKorisnik(int id)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može suspendovati korisnike.");

            var korisnik = _repo.Get(id);

            // Dodatno pravilo: admin se ne moze suspendovati
            if (korisnik.TipKorisnika == "Admin")
                throw new UnauthorizedAccessException("Admin se ne može suspendovati.");

            // Postavlja flag Suspendovan i snima u bazi
            korisnik.Suspendovan = true;
            _repo.Update(korisnik);
        }

        // Skida suspenziju korisnika - samo admin
        // Zabranjeno i ovde "admin nalog" iz istog razloga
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

        // Vraca korisnika po id
        public Korisnik GetById(int id) => _repo.Get(id);

        // Brisanje naloga - dozvoljeno samo za svoj nalog
        // Pre brisanja zatvara sve oglase poslodavca (ako je poslodavac).
        public void DeleteKorisnik(int id)
        {
            if (!IsCurrentUser(id))
                throw new UnauthorizedAccessException("Možete obrisati samo svoj nalog.");

            // Domen pravilo: ako poslodavac obrise nalog, njegovi oglasi se zatvaraju
            _oglasRepo.CloseAllByPoslodavacId(id);

            // Brisanje korisnika
            _repo.Delete(id);
        }

        // Izmena profila - dozvoljeno samo za svoj nalog
        // Validacije: username/email obavezni, jedinstveni, email format, password min 6.
        public void UpdateKorisnik(Korisnik updated, string? newPassword)
        {
            if (!IsCurrentUser(updated.IdKorisnika))
                throw new UnauthorizedAccessException("Možete menjati samo svoj nalog.");

            // Ucitavamo trenutno stanje iz baze
            var existing = _repo.Get(updated.IdKorisnika);

            if (existing == null || existing.IdKorisnika == 0)
                throw new Exception("Korisnik nije pronađen.");

            // Validacija username-a
            if (string.IsNullOrWhiteSpace(updated.NazivKorisnika))
                throw new Exception("Naziv korisnika je obavezan.");

            // Provera jedinstvenosti username-a
            var usernameOwner = _repo.GetByNazivKorisnika(updated.NazivKorisnika);
            if (usernameOwner != null &&
                usernameOwner.IdKorisnika != 0 &&
                usernameOwner.IdKorisnika != updated.IdKorisnika)
                throw new Exception("Naziv korisnika već postoji.");

            // Validacija email-a
            if (string.IsNullOrWhiteSpace(updated.EmailKorisnika))
                throw new Exception("Email je obavezan.");

            if (!IsValidEmail(updated.EmailKorisnika))
                throw new Exception("Email format nije validan.");

            // Provera jedinstvenosti email-a
            var emailOwner = _repo.GetByEmail(updated.EmailKorisnika);
            if (emailOwner != null &&
                emailOwner.IdKorisnika != 0 &&
                emailOwner.IdKorisnika != updated.IdKorisnika)
                throw new Exception("Email već postoji.");

            // Ako je korisnik uneo novi password, menja se hash u bazi
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (newPassword.Length < 6)
                    throw new Exception("Password mora imati najmanje 6 karaktera.");

                // BCrypt hashovanje lozinke (ne cuvamo plain text)
                existing.LozinkaHashKorisnika =
                    BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            // Update polja profila (opis, vestine su opcioni)
            existing.NazivKorisnika = updated.NazivKorisnika;
            existing.EmailKorisnika = updated.EmailKorisnika;
            existing.OpisKorisnika = updated.OpisKorisnika ?? "";
            existing.VestineKorisnika = updated.VestineKorisnika ?? "";

            // Snimanje u bazi
            _repo.Update(existing);
        }

        // Pomocna validacija email formata preko regex-a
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