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
    // Business sloj za rad sa oglasima.
    // Glavna pravila:
    // - samo poslodavac sme da kreira oglas
    // - suspendovan poslodavac ne sme da kreira/menja oglas
    // - poslodavac sme da menja/samo svoje oglase
    // - admin moze da brise svaki oglas
    // - kada je oglas zatvoren (ili se zatvara), dozvoljena je samo promena statusa
    public class OglasBusiness : IOglasBusiness
    {
        // Repo za oglase
        private readonly IOglasRepository _repo;

        // Repo za korisnike (koristi se da se proveri suspendovan status)
        private readonly IKorisnikRepository _korisnikRepo;

        // DI: repo-i
        public OglasBusiness(IOglasRepository repo, IKorisnikRepository korisnikRepo)
        {
            _repo = repo;
            _korisnikRepo = korisnikRepo;
        }

        // Dodavanje oglasa:
        // - proveri da korisnik postoji i nije suspendovan
        // - proveri da je rola "Poslodavac"
        // - postavi IdPoslodavca i default status
        // - validacije polja (istek, naziv, opis, plata, kategorija)
        public bool AddOglas(Oglas oglas, int currentUserId, string currentUserRole)
        {
            var korisnik = _korisnikRepo.Get(currentUserId);
            if (korisnik == null || korisnik.IdKorisnika == 0)
                throw new UnauthorizedAccessException("Korisnik nije pronađen.");

            if (korisnik.Suspendovan)
                throw new UnauthorizedAccessException("Nalog je suspendovan.");

            if (currentUserRole != "Poslodavac")
                throw new UnauthorizedAccessException("Samo poslodavac može kreirati oglas.");

            // Oglas je vezan za poslodavca koji ga kreira
            oglas.IdPoslodavca = currentUserId;
            oglas.StatusOglasa = "Aktivan";

            // Domen validacije
            if (oglas.DatumIstekaOglasa <= DateTime.Now)
                throw new Exception("Datum isteka mora biti u budućnosti.");

            if (string.IsNullOrWhiteSpace(oglas.NazivPozicije))
                throw new Exception("Naziv pozicije je obavezan.");

            if (string.IsNullOrWhiteSpace(oglas.OpisPosla))
                throw new Exception("Opis posla je obavezan.");

            if (oglas.Plata <= 0)
                throw new Exception("Plata mora biti veća od 0.");

            if (oglas.IdKategorijaPosla <= 0)
                throw new Exception("Morate izabrati kategoriju.");

            // Upis u bazu preko repo-a
            return _repo.Add(oglas);
        }

        // Update oglasa:
        // - proveri korisnika + suspenziju
        // - proveri da oglas postoji
        // - poslodavac sme samo svoje oglase
        // - specijalno pravilo za zatvaranje: kad je "Zatvoren" (ili se zatvara), moze samo status
        public bool UpdateOglas(Oglas oglas, int currentUserId, string currentUserRole)
        {
            var korisnik = _korisnikRepo.Get(currentUserId);
            if (korisnik == null || korisnik.IdKorisnika == 0)
                throw new UnauthorizedAccessException("Korisnik nije pronađen.");

            if (korisnik.Suspendovan)
                throw new UnauthorizedAccessException("Nalog je suspendovan.");

            var existing = _repo.Get(oglas.IdOglasa);
            if (existing == null || existing.IdOglasa == 0)
                throw new Exception("Oglas ne postoji.");

            // Autorizacija: samo vlasnik poslodavac sme update
            if (currentUserRole != "Poslodavac" || existing.IdPoslodavca != currentUserId)
                throw new UnauthorizedAccessException("Nemate dozvolu.");

            // Ako status nije poslat, zadrzi postojeci
            var newStatus = string.IsNullOrWhiteSpace(oglas.StatusOglasa) ? existing.StatusOglasa : oglas.StatusOglasa;

            bool wantsClosed = string.Equals(newStatus, "Zatvoren", StringComparison.OrdinalIgnoreCase);
            bool wasClosed = string.Equals(existing.StatusOglasa, "Zatvoren", StringComparison.OrdinalIgnoreCase);

            // Ako se oglas zatvara ili je vec zatvoren, ogranicavamo izmene
            if (wantsClosed || wasClosed)
            {
                // Status sme biti samo Aktivan ili Zatvoren
                if (!string.Equals(newStatus, "Aktivan", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(newStatus, "Zatvoren", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Status oglasa nije validan. Dozvoljeno: Aktivan / Zatvoren.");
                }

                // Provera da li je poslodavac pokusao da menja bilo sta osim statusa
                bool otherChanged =
                    !string.Equals(existing.NazivPozicije ?? "", oglas.NazivPozicije ?? "", StringComparison.Ordinal) ||
                    !string.Equals(existing.OpisPosla ?? "", oglas.OpisPosla ?? "", StringComparison.Ordinal) ||
                    existing.DatumIstekaOglasa != oglas.DatumIstekaOglasa ||
                    existing.Plata != oglas.Plata ||
                    existing.IdKategorijaPosla != oglas.IdKategorijaPosla;

                if (otherChanged)
                    throw new UnauthorizedAccessException("Kada je oglas zatvoren (ili ga zatvarate), možete menjati samo status.");

                // Kreiramo "statusOnly" objekat: cuvamo sve ostalo isto, menjamo samo status
                var statusOnly = new Oglas
                {
                    IdOglasa = existing.IdOglasa,
                    NazivPozicije = existing.NazivPozicije,
                    OpisPosla = existing.OpisPosla,
                    DatumObjaveOglasa = existing.DatumObjaveOglasa,
                    DatumIstekaOglasa = existing.DatumIstekaOglasa,
                    Plata = existing.Plata,
                    IdPoslodavca = existing.IdPoslodavca,
                    IdKategorijaPosla = existing.IdKategorijaPosla,
                    StatusOglasa = newStatus
                };

                return _repo.Update(statusOnly);
            }

            // Normalan update (oglas nije zatvoren niti se zatvara)
            return _repo.Update(oglas);
        }

        // Brisanje oglasa:
        // - dozvoljeno vlasniku poslodavcu ili adminu
        public bool DeleteOglas(int id, int currentUserId, string currentUserRole)
        {
            var existing = _repo.Get(id);

            if (existing == null || existing.IdOglasa == 0)
                throw new Exception("Oglas ne postoji.");

            var isOwnerPoslodavac = (currentUserRole == "Poslodavac" && existing.IdPoslodavca == currentUserId);
            var isAdmin = (currentUserRole == "Admin");

            if (!isOwnerPoslodavac && !isAdmin)
                throw new UnauthorizedAccessException("Nemate dozvolu.");

            return _repo.Delete(id);
        }

        // Dohvatanje oglasa po id
        public Oglas GetById(int id) => _repo.Get(id);

        // Dohvatanje svih oglasa (listanje)
        public List<Oglas> GetAll() => _repo.GetAll();
    }
}