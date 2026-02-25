using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    // Business sloj za rad sa prijavama (Prijava) na oglase (Oglas).
    // Ova klasa implementira IPrijavaBusiness i koristi repozitorijume za pristup bazi.
    public class PrijavaBusiness : IPrijavaBusiness
    {
        // Repozitorijum za CRUD operacije nad prijavama.
        private readonly IPrijavaRepository _prijavaRepo;

        // Repozitorijum za citanje oglasa (potrebno da proverimo status/istek/vlasnika).
        private readonly IOglasRepository _oglasRepo;

        // Repozitorijum za citanje korisnika (potrebno za proveru suspendovanog poslodavca).
        private readonly IKorisnikRepository _korisnikRepo;

        // Konstruktor: DI ubacuje repozitorijume koje koristimo u metodama.
        public PrijavaBusiness(IPrijavaRepository prijavaRepo, IOglasRepository oglasRepo, IKorisnikRepository korisnikRepo)
        {
            _prijavaRepo = prijavaRepo;
            _oglasRepo = oglasRepo;
            _korisnikRepo = korisnikRepo;
        }

        // Kandidat se prijavljuje na oglas.
        // - Dozvoljeno samo roli "Kandidat"
        // - Suspendovan kandidat ne moze da se prijavi
        // - Oglas mora postojati, biti "Aktivan" i ne sme biti istekao
        // - Kandidat ne sme vec imati prijavu na isti oglas
        public void Apply(int oglasId, int currentUserId, string currentUserRole, bool currentUserSuspended)
        {
            // Provera role: samo kandidat moze da kreira prijavu.
            if (currentUserRole != "Kandidat")
                throw new UnauthorizedAccessException("Samo kandidat može da se prijavi na oglas.");

            // Provera suspenzije: suspendovan korisnik ne sme da aplicira.
            if (currentUserSuspended)
                throw new UnauthorizedAccessException("Suspendovani korisnik ne može da se prijavljuje na oglase.");

            // Provera da li oglas postoji.
            var oglas = _oglasRepo.Get(oglasId);
            if (oglas == null || oglas.IdOglasa == 0)
                throw new Exception("Oglas nije pronađen.");

            // Oglas mora biti aktivan.
            if (!string.Equals(oglas.StatusOglasa, "Aktivan", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Oglas nije aktivan.");

            // Oglas ne sme biti istekao.
            if (oglas.DatumIstekaOglasa <= DateTime.Now)
                throw new Exception("Oglas je istekao.");

            // Kandidat ne sme vec imati prijavu na ovaj oglas (sprecavanje duplikata).
            var existing = _prijavaRepo.GetByKandidatAndOglas(currentUserId, oglasId);
            if (existing != null && existing.IdPrijave != 0)
                throw new Exception("Već ste se prijavili na ovaj oglas.");

            // Kreiranje nove prijave sa pocetnim statusom i praznim komentarom.
            var prijava = new Prijava
            {
                IdKandidata = currentUserId,
                IdOglasa = oglasId,
                StatusPrijave = "Na čekanju",
                KomentarNaPrijavi = ""
            };

            // Upis u bazu preko repozitorijuma.
            var ok = _prijavaRepo.Add(prijava);
            if (!ok)
                throw new Exception("Greška pri kreiranju prijave.");
        }

        // Brisanje/povlacenje prijave.
        // Pravila:
        // - Admin moze obrisati bilo koju prijavu
        // - Kandidat moze obrisati samo svoju prijavu
        // - Poslodavac moze obrisati prijavu samo na svoj oglas i samo ako nije suspendovan
        public void Withdraw(int prijavaId, int currentUserId, string currentUserRole)
        {
            // Provera da li prijava postoji.
            var prijava = _prijavaRepo.Get(prijavaId);
            if (prijava == null || prijava.IdPrijave == 0)
                throw new Exception("Prijava nije pronađena.");

            // Admin: direktno brisanje bez dodatnih provera.
            if (currentUserRole == "Admin")
            {
                _prijavaRepo.Delete(prijavaId);
                return;
            }

            // Kandidat: moze obrisati samo svoju prijavu.
            if (currentUserRole == "Kandidat")
            {
                if (prijava.IdKandidata != currentUserId)
                    throw new UnauthorizedAccessException("Možete obrisati samo svoju prijavu.");

                _prijavaRepo.Delete(prijavaId);
                return;
            }

            // Poslodavac: dodatne provere (postojanje korisnika, suspenzija, vlasnistvo oglasa).
            if (currentUserRole == "Poslodavac")
            {
                // Provera da korisnik poslodavac postoji.
                var korisnik = _korisnikRepo.Get(currentUserId);
                if (korisnik == null || korisnik.IdKorisnika == 0)
                    throw new UnauthorizedAccessException("Korisnik nije pronađen.");

                // Suspendovan poslodavac ne sme da brise prijave.
                if (korisnik.Suspendovan)
                    throw new UnauthorizedAccessException("Suspendovan poslodavac ne moze brisati prijave.");

                // Ucitavanje oglasa za koji je prijava vezana.
                var oglas = _oglasRepo.Get(prijava.IdOglasa);
                if (oglas == null || oglas.IdOglasa == 0)
                    throw new Exception("Oglas nije pronađen (za ovu prijavu).");

                // Poslodavac moze brisati samo prijave na svoje oglase.
                if (oglas.IdPoslodavca != currentUserId)
                    throw new UnauthorizedAccessException("Možete brisati samo prijave na svoje oglase.");

                _prijavaRepo.Delete(prijavaId);
                return;
            }

            // Ako rola nije prepoznata -> nema dozvole.
            throw new UnauthorizedAccessException("Nemate dozvolu.");
        }

        // Poslodavac uredjuje status i komentar prijave.
        // Pravila:
        // - Status mora biti jedan od dozvoljenih ("Na cekanju" / "Prihvacen" / "Odbijen")
        // - Admin NE SME menjati status/komentar
        // - Samo poslodavac sme, i to samo za prijave na svoje oglase
        // - Suspendovan poslodavac ne sme menjati prijave
        public void UpdateStatus(int prijavaId, string status, string komentar, int currentUserId, string currentUserRole)
        {
            // Provera da li prijava postoji.
            var prijava = _prijavaRepo.Get(prijavaId);
            if (prijava == null || prijava.IdPrijave == 0)
                throw new Exception("Prijava nije pronađena.");

            // Provera da je status iz dozvoljenog skupa.
            if (!IsAllowedStatus(status))
                throw new Exception("Status nije validan. Dozvoljeno: Na čekanju / Prihvaćen / Odbijen.");

            // Admin: zabranjeno menjanje statusa/komentara.
            if (currentUserRole == "Admin")
                throw new UnauthorizedAccessException("Admin ne može menjati status ili komentar prijave.");

            // Samo poslodavac moze urediti status/komentar.
            if (currentUserRole != "Poslodavac")
                throw new UnauthorizedAccessException("Nemate dozvolu.");

            // Provera poslodavca (da postoji u bazi).
            var korisnik = _korisnikRepo.Get(currentUserId);
            if (korisnik == null || korisnik.IdKorisnika == 0)
                throw new UnauthorizedAccessException("Korisnik nije pronađen.");

            // Suspendovan poslodavac ne sme urediti prijave.
            if (korisnik.Suspendovan)
                throw new UnauthorizedAccessException("Suspendovan poslodavac ne moze menjati prijave.");

            // Ucitavanje oglasa za koji je prijava vezana (da proverimo vlasnistvo).
            var oglas = _oglasRepo.Get(prijava.IdOglasa);
            if (oglas == null || oglas.IdOglasa == 0)
                throw new Exception("Oglas nije pronađen (za ovu prijavu).");

            // Poslodavac moze urediti samo prijave na svoje oglase.
            if (oglas.IdPoslodavca != currentUserId)
                throw new UnauthorizedAccessException("Možete menjati samo prijave na svoje oglase.");

            // Upis novih vrednosti u entitet Prijava i cuvanje u bazi.
            prijava.StatusPrijave = status;
            prijava.KomentarNaPrijavi = komentar ?? "";
            _prijavaRepo.Update(prijava);
        }

        // Vraca prijave za konkretnog kandidata (koristi se npr. na stranici "Moje prijave").
        public List<Prijava> GetForKandidat(int kandidatId)
            => _prijavaRepo.GetByKandidatId(kandidatId);

        // Vraca prijave za poslodavca (prijave na oglase tog poslodavca).
        public List<Prijava> GetForPoslodavac(int poslodavacId)
            => _prijavaRepo.GetForPoslodavac(poslodavacId);

        // Vraca sve prijave (koristi se za admin prikaz).
        public List<Prijava> GetAll()
            => _prijavaRepo.GetAll();

        // Broj prijava za dati oglas (koristi se za "najpopularniji oglasi" sekciju na Home stranici i slicno).
        public int CountForOglas(int oglasId)
            => _prijavaRepo.CountByOglasId(oglasId);

        // Provera da li je kandidat vec aplicirao na dati oglas (korisno za disable dugmeta "Prijavi se").
        public bool HasApplied(int kandidatId, int oglasId)
        {
            var p = _prijavaRepo.GetByKandidatAndOglas(kandidatId, oglasId);
            return p != null && p.IdPrijave != 0;
        }

        // pomocna metoda: dozvoljeni statusi prijave (strogo ogranicenje).
        private bool IsAllowedStatus(string status)
        {
            return status == "Na čekanju" || status == "Prihvaćen" || status == "Odbijen";
        }
    }
}