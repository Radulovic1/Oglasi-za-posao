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
    public class OglasBusiness : IOglasBusiness
    {
        private readonly IOglasRepository _repo;
        private readonly IKorisnikRepository _korisnikRepo;

        public OglasBusiness(IOglasRepository repo, IKorisnikRepository korisnikRepo)
        {
            _repo = repo;
            _korisnikRepo = korisnikRepo;
        }

        public bool AddOglas(Oglas oglas, int currentUserId, string currentUserRole)
        {
            var korisnik = _korisnikRepo.Get(currentUserId);
            if (korisnik == null || korisnik.IdKorisnika == 0)
                throw new UnauthorizedAccessException("Korisnik nije pronađen.");

            if (korisnik.Suspendovan)
                throw new UnauthorizedAccessException("Nalog je suspendovan.");

            if (currentUserRole != "Poslodavac")
                throw new UnauthorizedAccessException("Samo poslodavac može kreirati oglas.");

            oglas.IdPoslodavca = currentUserId;
            oglas.StatusOglasa = "Aktivan";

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

            return _repo.Add(oglas);
        }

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

            if (currentUserRole != "Poslodavac" || existing.IdPoslodavca != currentUserId)
                throw new UnauthorizedAccessException("Nemate dozvolu.");

            return _repo.Update(oglas);
        }

        // Delete: dozvoljeno i suspendovanom poslodavcu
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

        public Oglas GetById(int id) => _repo.Get(id);
        public List<Oglas> GetAll() => _repo.GetAll();
    }
}