using BusinessLayer.Abstract;
using Core.Bezbednost;
using Core.Result;
using DataAccessLayer;
using Entities;
using Entities.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BusinessLayer.Implementation
{
    public class KorisnikBusiness : IKorisnikBusiness
    {
        private readonly IKorisnikRepository korisnikRepository;
        private readonly IOglasRepository oglasRepository;

        public KorisnikBusiness(IKorisnikRepository korisnikRepository, IOglasRepository oglasRepository)
        {
            this.korisnikRepository = korisnikRepository;
            this.oglasRepository = oglasRepository;
        }

        public ResultWrapper Add(Korisnik korisnik)
        {
            if (korisnik == null)
                return Fail("Podaci su obavezni.");

            // Normalize
            korisnik.NazivKorisnika = korisnik.NazivKorisnika?.Trim();
            korisnik.EmailKorisnika = korisnik.EmailKorisnika?.Trim();
            korisnik.TipKorisnika = korisnik.TipKorisnika?.Trim().ToLowerInvariant();
            korisnik.OpisKorisnika = korisnik.OpisKorisnika?.Trim();
            korisnik.VestineKorisnika = korisnik.VestineKorisnika?.Trim();

            // Required & format
            if (string.IsNullOrWhiteSpace(korisnik.NazivKorisnika)) return Fail("Ime korisnika je obavezno.");
            if (string.IsNullOrWhiteSpace(korisnik.EmailKorisnika)) return Fail("Email je obavezan.");
            if (string.IsNullOrWhiteSpace(korisnik.LozinkaKorisnika)) return Fail("Lozinka je obavezna.");
            if (!IsValidEmail(korisnik.EmailKorisnika)) return Fail("Neispravan format email adrese.");
            if (!IsValidPassword(korisnik.LozinkaKorisnika)) return Fail("Lozinka mora imati najmanje 8 karaktera, bar jedno slovo i jednu cifru.");
            if (!IsValidType(korisnik.TipKorisnika)) return Fail("Tip korisnika mora biti 'kandidat' ili 'poslodavac'.");

            // provera da li se ime ili email poklapaju s postojecim korisnikom
            if (korisnik.NazivKorisnika!.Length > 50) return Fail("Ime korisnika je predugačko (max 50).");
            if (korisnik.EmailKorisnika!.Length > 50) return Fail("Email je predugačak (max 50).");
            if (!string.IsNullOrEmpty(korisnik.OpisKorisnika) && korisnik.OpisKorisnika.Length > 50) return Fail("Opis je predugačak (max 50).");
            if (!string.IsNullOrEmpty(korisnik.VestineKorisnika) && korisnik.VestineKorisnika.Length > 50) return Fail("Veštine su predugačke (max 50).");

            // Proverava da li vec ima email sa istim nazivom
            var existingByEmail = korisnikRepository.GetByEmail(korisnik.EmailKorisnika);
            if (existingByEmail != null && existingByEmail.IdKorisnika != 0 && !string.IsNullOrEmpty(existingByEmail.EmailKorisnika))
                return Fail("Nalog sa tom email adresom već postoji.");

            // provera imena
            var duplicateName = korisnikRepository.GetAll()
                .Any(k => string.Equals(k.NazivKorisnika, korisnik.NazivKorisnika, StringComparison.OrdinalIgnoreCase));
            if (duplicateName)
                return Fail("Korisničko ime je zauzeto.");

            // Hash password
            korisnik.LozinkaKorisnika = HashingHelper.CreateHash(korisnik.LozinkaKorisnika!);

            if (korisnik.DatumRegistracije == default)
                korisnik.DatumRegistracije = DateTime.Now;

            var ok = korisnikRepository.Add(korisnik);
            return ok ? Ok("Korisnički nalog uspešno dodat") : Fail("Greška prilikom dodavanja naloga.");
        }

        public ResultWrapper Delete(Korisnik korisnik)
        {
            if (korisnik == null || korisnik.IdKorisnika <= 0)
                return Fail("Neispravan korisnik.");

            if (oglasRepository.GetByPoslodavacId(korisnik.IdKorisnika).Count > 0)
                return Fail("Korisnički nalog je povezan sa tabelom Oglas.");

            var ok = korisnikRepository.Delete(korisnik);
            return ok ? Ok("Uspešno obrisan nalog") : Fail("Greška prilikom brisanja naloga.");
        }

        public Korisnik GetById(int id)
        {
            var x = korisnikRepository.GetAll().Find(item => item.IdKorisnika == id);
            return x ?? new Korisnik();
        }

        public List<Korisnik> GetKorisnici() => korisnikRepository.GetAll();

        public ResultWrapper Login(LoginDTO loginDTO)
        {
            if (loginDTO == null || string.IsNullOrWhiteSpace(loginDTO.Email) || string.IsNullOrWhiteSpace(loginDTO.Password))
                return Fail("Email i lozinka su obavezni.");

            var korisnik = korisnikRepository.GetByEmail(loginDTO.Email!.Trim());
            if (korisnik == null || korisnik.IdKorisnika == 0 || string.IsNullOrEmpty(korisnik.EmailKorisnika))
                return Fail("Ovaj korisnik ne postoji.");

            if (string.IsNullOrEmpty(korisnik.LozinkaKorisnika) ||
                !HashingHelper.VerifyHash(loginDTO.Password!, korisnik.LozinkaKorisnika))
                return Fail("Pogrešno korisničko ime ili lozinka.");

            return new ResultWrapper { Success = true, Message = "Uspešno", Data = korisnik };
        }

        public ResultWrapper Update(Korisnik korisnik)
        {
            if (korisnik == null || korisnik.IdKorisnika <= 0)
                return Fail("Neispravan korisnik.");

            
            korisnik.NazivKorisnika = korisnik.NazivKorisnika?.Trim();
            korisnik.EmailKorisnika = korisnik.EmailKorisnika?.Trim();
            korisnik.TipKorisnika = korisnik.TipKorisnika?.Trim().ToLowerInvariant();
            korisnik.OpisKorisnika = korisnik.OpisKorisnika?.Trim();
            korisnik.VestineKorisnika = korisnik.VestineKorisnika?.Trim();

            if (string.IsNullOrWhiteSpace(korisnik.NazivKorisnika)) return Fail("Ime korisnika je obavezno.");
            if (string.IsNullOrWhiteSpace(korisnik.EmailKorisnika)) return Fail("Email je obavezan.");
            if (!IsValidEmail(korisnik.EmailKorisnika)) return Fail("Neispravan format email adrese.");
            if (!IsValidType(korisnik.TipKorisnika)) return Fail("Tip korisnika mora biti 'kandidat' ili 'poslodavac'.");

            // Duzina imena
            if (korisnik.NazivKorisnika!.Length > 50) return Fail("Ime korisnika je predugačko (max 50).");
            if (korisnik.EmailKorisnika!.Length > 50) return Fail("Email je predugačak (max 50).");
            if (!string.IsNullOrEmpty(korisnik.OpisKorisnika) && korisnik.OpisKorisnika.Length > 50) return Fail("Opis je predugačak (max 50).");
            if (!string.IsNullOrEmpty(korisnik.VestineKorisnika) && korisnik.VestineKorisnika.Length > 50) return Fail("Veštine su predugačke (max 50).");

            
            var otherWithEmail = korisnikRepository.GetByEmail(korisnik.EmailKorisnika);
            if (otherWithEmail != null && otherWithEmail.IdKorisnika != 0 && otherWithEmail.IdKorisnika != korisnik.IdKorisnika)
                return Fail("Email je već zauzet.");

      
            var duplicateName = korisnikRepository.GetAll()
                .Any(k => k.IdKorisnika != korisnik.IdKorisnika &&
                          string.Equals(k.NazivKorisnika, korisnik.NazivKorisnika, StringComparison.OrdinalIgnoreCase));
            if (duplicateName)
                return Fail("Korisničko ime je zauzeto.");

            // hesiranje lozinke, ako je vec hesirana zadrzava se kjko jeste
            if (!string.IsNullOrWhiteSpace(korisnik.LozinkaKorisnika) && !LooksLikeBase64Hash(korisnik.LozinkaKorisnika))
            {
                if (!IsValidPassword(korisnik.LozinkaKorisnika))
                    return Fail("Lozinka mora imati najmanje 8 karaktera, bar jedno slovo i jednu cifru.");

                korisnik.LozinkaKorisnika = HashingHelper.CreateHash(korisnik.LozinkaKorisnika);
            }

            var ok = korisnikRepository.Update(korisnik);
            return ok ? Ok("Uspešno") : Fail("Greška prilikom izmene korisnika.");
        }

       
        private static bool IsValidEmail(string? email) =>
            !string.IsNullOrWhiteSpace(email) &&
            Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);

        private static bool IsValidPassword(string? pwd) =>
            !string.IsNullOrWhiteSpace(pwd) &&
            Regex.IsMatch(pwd, @"^(?=.*[A-Za-z])(?=.*\d).{8,}$");

        private static bool IsValidType(string? tip) =>
            string.Equals(tip, "kandidat", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(tip, "poslodavac", StringComparison.OrdinalIgnoreCase);

        private static bool LooksLikeBase64Hash(string s)
        {
            if (s.Length < 80 || s.Length > 200) return false;
            try { Convert.FromBase64String(s); return true; }
            catch { return false; }
        }

        private static ResultWrapper Ok(string msg) => new ResultWrapper { Success = true, Message = msg };
        private static ResultWrapper Fail(string msg) => new ResultWrapper { Success = false, Message = msg };
    }
}
//