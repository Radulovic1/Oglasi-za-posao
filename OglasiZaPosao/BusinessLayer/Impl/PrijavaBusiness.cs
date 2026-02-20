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
    public class PrijavaBusiness : IPrijavaBusiness
    {
        private readonly IPrijavaRepository _prijavaRepo;
        private readonly IOglasRepository _oglasRepo;

        public PrijavaBusiness(IPrijavaRepository prijavaRepo, IOglasRepository oglasRepo)
        {
            _prijavaRepo = prijavaRepo;
            _oglasRepo = oglasRepo;
        }

        public void Apply(int oglasId, int currentUserId, string currentUserRole, bool currentUserSuspended)
        {
            if (currentUserRole != "Kandidat")
                throw new UnauthorizedAccessException("Samo kandidat može da se prijavi na oglas.");

            if (currentUserSuspended)
                throw new UnauthorizedAccessException("Suspendovani korisnik ne može da se prijavljuje na oglase.");

            var oglas = _oglasRepo.Get(oglasId);
            if (oglas == null || oglas.IdOglasa == 0)
                throw new Exception("Oglas nije pronađen.");

            if (!string.Equals(oglas.StatusOglasa, "Aktivan", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Oglas nije aktivan.");

            if (oglas.DatumIstekaOglasa <= DateTime.Now)
                throw new Exception("Oglas je istekao.");

            var existing = _prijavaRepo.GetByKandidatAndOglas(currentUserId, oglasId);
            if (existing != null && existing.IdPrijave != 0)
                throw new Exception("Već ste se prijavili na ovaj oglas.");

            var prijava = new Prijava
            {
                IdKandidata = currentUserId,
                IdOglasa = oglasId,
                StatusPrijave = "Na čekanju",
                KomentarNaPrijavi = ""
            };

            var ok = _prijavaRepo.Add(prijava);
            if (!ok)
                throw new Exception("Greška pri kreiranju prijave.");
        }

        public void Withdraw(int prijavaId, int currentUserId, string currentUserRole)
        {
            var prijava = _prijavaRepo.Get(prijavaId);
            if (prijava == null || prijava.IdPrijave == 0)
                throw new Exception("Prijava nije pronađena.");

            if (currentUserRole == "Admin")
            {
                _prijavaRepo.Delete(prijavaId);
                return;
            }

            if (currentUserRole != "Kandidat")
                throw new UnauthorizedAccessException("Nemate dozvolu.");

            if (prijava.IdKandidata != currentUserId)
                throw new UnauthorizedAccessException("Možete obrisati samo svoju prijavu.");

            _prijavaRepo.Delete(prijavaId);
        }

        public void UpdateStatus(int prijavaId, string status, string komentar, int currentUserId, string currentUserRole)
        {
            var prijava = _prijavaRepo.Get(prijavaId);
            if (prijava == null || prijava.IdPrijave == 0)
                throw new Exception("Prijava nije pronađena.");

            if (!IsAllowedStatus(status))
                throw new Exception("Status nije validan. Dozvoljeno: Na čekanju / Prihvaćen / Odbijen.");

            if (currentUserRole == "Admin")
            {
                prijava.StatusPrijave = status;
                prijava.KomentarNaPrijavi = komentar ?? "";
                _prijavaRepo.Update(prijava);
                return;
            }

            if (currentUserRole != "Poslodavac")
                throw new UnauthorizedAccessException("Nemate dozvolu.");

            var oglas = _oglasRepo.Get(prijava.IdOglasa);
            if (oglas == null || oglas.IdOglasa == 0)
                throw new Exception("Oglas nije pronađen (za ovu prijavu).");

            if (oglas.IdPoslodavca != currentUserId)
                throw new UnauthorizedAccessException("Možete menjati samo prijave na svoje oglase.");

            prijava.StatusPrijave = status;
            prijava.KomentarNaPrijavi = komentar ?? "";
            _prijavaRepo.Update(prijava);
        }

        public List<Prijava> GetForKandidat(int kandidatId)
            => _prijavaRepo.GetByKandidatId(kandidatId);

        public List<Prijava> GetForPoslodavac(int poslodavacId)
            => _prijavaRepo.GetForPoslodavac(poslodavacId);

        public List<Prijava> GetAll()
            => _prijavaRepo.GetAll();

        public int CountForOglas(int oglasId)
            => _prijavaRepo.CountByOglasId(oglasId);

        public bool HasApplied(int kandidatId, int oglasId)
        {
            var p = _prijavaRepo.GetByKandidatAndOglas(kandidatId, oglasId);
            return p != null && p.IdPrijave != 0;
        }

        private bool IsAllowedStatus(string status)
        {
            return status == "Na čekanju" || status == "Prihvaćen" || status == "Odbijen";
        }
    }
}