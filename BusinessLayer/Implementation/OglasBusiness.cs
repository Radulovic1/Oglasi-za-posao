using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer.Abstract;
using Core.Result;
using DataAccessLayer;
using Entities;

namespace BusinessLayer.Implementation
{
    public class OglasBusiness : IOglasBusiness
    {
        private readonly IOglasRepository oglasRepository;

        public OglasBusiness(IOglasRepository oglasRepository)
        {
            this.oglasRepository = oglasRepository;
        }

        public ResultWrapper AddOglas(Oglas oglas)
        {
            if (oglas == null) return Fail("Neispravan oglas.");

            Normalize(oglas);
            var valid = Validate(oglas, isUpdate: false);
            if (!valid.Success) return valid;

            // proveravanje da li oglas sa istim imenom ili poslodavcem vec postoji
            var existing = oglasRepository.GetByPoslodavacId(oglas.IdPoslodavca) ?? new List<Oglas>();
            var dup = existing.Any(o =>
                string.Equals(o.NazivPozicije, oglas.NazivPozicije, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(o.StatusOglasa, "Open", StringComparison.OrdinalIgnoreCase) &&
                o.DatumIstekaOglasa > DateTime.Now);

            if (dup)
                return Fail("Već postoji otvoren oglas sa istim nazivom za ovog poslodavca.");

            var ok = oglasRepository.Add(oglas);
            return ok ? Ok("Oglas uspešno dodat.") : Fail("Greška prilikom dodavanja oglasa.");
        }

        public ResultWrapper RemoveOglas(Oglas oglas)
        {
            if (oglas == null || oglas.IdOglasa <= 0) return Fail("Neispravan oglas.");
            var ok = oglasRepository.Delete(oglas);
            return ok ? Ok("Oglas uspešno obrisan.") : Fail("Greška prilikom brisanja oglasa.");
        }

        public ResultWrapper UpdateOglas(Oglas oglas)
        {
            if (oglas == null || oglas.IdOglasa <= 0) return Fail("Neispravan oglas.");

            Normalize(oglas);
            var valid = Validate(oglas, isUpdate: true);
            if (!valid.Success) return valid;

            
            var allMine = oglasRepository.GetByPoslodavacId(oglas.IdPoslodavca) ?? new List<Oglas>();
            if (string.Equals(oglas.StatusOglasa, "Open", StringComparison.OrdinalIgnoreCase))
            {
                var dup = allMine.Any(o =>
                    o.IdOglasa != oglas.IdOglasa &&
                    string.Equals(o.NazivPozicije, oglas.NazivPozicije, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(o.StatusOglasa, "Open", StringComparison.OrdinalIgnoreCase) &&
                    o.DatumIstekaOglasa > DateTime.Now);

                if (dup)
                    return Fail("Već postoji drugi otvoren oglas sa istim nazivom za ovog poslodavca.");
            }

            var ok = oglasRepository.Update(oglas);
            return ok ? Ok("Oglas uspešno ažuriran.") : Fail("Greška prilikom ažuriranja oglasa.");
        }

        public ResultWrapper GetOglasById(int id)
        {
            var oglas = oglasRepository.GetAll().FirstOrDefault(o => o.IdOglasa == id);
            return oglas != null
                ? new ResultWrapper { Success = true, Data = oglas, Message = "Oglas pronađen." }
                : Fail("Oglas nije pronađen.");
        }

        public List<Oglas> GetOglasByPoslodavacId(int id) => oglasRepository.GetByPoslodavacId(id);
        public List<Oglas> GetAllOglasi() => oglasRepository.GetAll();

      

        private static void Normalize(Oglas o)
        {
            o.NazivPozicije = o.NazivPozicije?.Trim();
            o.OpisPosla = o.OpisPosla?.Trim();
            o.StatusOglasa = o.StatusOglasa?.Trim();
            if (o.DatumObjaveOglasa == default) o.DatumObjaveOglasa = DateTime.Now;
        }

        private static ResultWrapper Validate(Oglas o, bool isUpdate)
        {
            if (string.IsNullOrWhiteSpace(o.NazivPozicije))
                return Fail("Naziv pozicije je obavezan.");
            if (string.IsNullOrWhiteSpace(o.OpisPosla))
                return Fail("Opis posla je obavezan.");
            if (string.IsNullOrWhiteSpace(o.StatusOglasa))
                return Fail("Status oglasa je obavezan.");
            if (o.IdPoslodavca <= 0)
                return Fail("Poslodavac je obavezan.");
            if (o.IdKategorijaPosla <= 0)
                return Fail("Kategorija je obavezna.");
            if (o.Plata < 0)
                return Fail("Plata ne može biti negativna.");

            
            var st = o.StatusOglasa.ToLowerInvariant();
            if (st != "open" && st != "closed")
                return Fail("Status mora biti 'Open' ili 'Closed'.");

            // Datumi
            if (o.DatumIstekaOglasa <= o.DatumObjaveOglasa)
                return Fail("Datum isteka mora biti posle datuma objave.");

            // ogranicavanje duzine teksta
            if (o.NazivPozicije!.Length > 50) return Fail("Naziv pozicije je predugačak (max 50).");
            if (o.OpisPosla!.Length > 500) return Fail("Opis posla je predugačak (max 500).");
            if (o.StatusOglasa!.Length > 50) return Fail("Status je predugačak (max 50).");

            return Ok();
        }

        private static ResultWrapper Ok(string msg = "OK") => new ResultWrapper { Success = true, Message = msg };
        private static ResultWrapper Fail(string msg) => new ResultWrapper { Success = false, Message = msg };
    }
}