using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer.Abstract;
using Core.Result;
using DataAccessLayer;
using Entities;

namespace BusinessLayer.Implementation
{
    public class PrijavaBusiness : IPrijavaBusiness
    {
        private readonly IPrijavaRepository prijavaRepository;
        private readonly IOglasRepository oglasRepository;

        public PrijavaBusiness(IPrijavaRepository prijavaRepository, IOglasRepository oglasRepository)
        {
            this.prijavaRepository = prijavaRepository;
            this.oglasRepository = oglasRepository;
        }

        public ResultWrapper AddPrijava(Prijava prijava)
        {
            if (prijava == null || prijava.IdKandidata <= 0 || prijava.IdOglasa <= 0)
                return Fail("Neispravni podaci prijave.");

            // 0) Oglas mora da postoji i da bude otvoren
            var oglas = oglasRepository.GetAll().FirstOrDefault(o => o.IdOglasa == prijava.IdOglasa);
            if (oglas == null)
                return Fail("Oglas ne postoji.");
            var isOpen = string.Equals(oglas.StatusOglasa, "Open", StringComparison.OrdinalIgnoreCase) &&
                         oglas.DatumIstekaOglasa > DateTime.Now;
            if (!isOpen)
                return Fail("Prijava nije moguća jer je oglas zatvoren ili istekao.");

            // 1) Blokiraj duple prijave istog kandidata na isti oglas
            var alreadyApplied = prijavaRepository
                .GetByOglasId(prijava.IdOglasa)
                .Any(p => p.IdKandidata == prijava.IdKandidata);

            if (alreadyApplied)
                return Fail("Već ste se prijavili na ovaj oglas.");

            
            prijava.StatusPrijave ??= "Nova";
            prijava.KomentarNaPrijavi ??= string.Empty;
            if (prijava.DatumPrijave == default)
                prijava.DatumPrijave = DateTime.Now;

            
            var ok = prijavaRepository.Add(prijava);
            return ok ? Ok("Prijava je uspešno poslata.") : Fail("Greška prilikom slanja prijave.");
        }

        public ResultWrapper RemovePrijava(Prijava prijava)
        {
            if (prijava == null || prijava.IdPrijave <= 0)
                return Fail("Neispravna prijava.");

            var ok = prijavaRepository.Delete(prijava);
            return ok ? Ok("Prijava uspešno obrisana.") : Fail("Greška prilikom brisanja prijave.");
        }

        public ResultWrapper GetPrijavaById(int id)
        {
            var prijava = prijavaRepository.GetAll().FirstOrDefault(p => p.IdPrijave == id);
            return prijava != null
                ? new ResultWrapper { Success = true, Data = prijava, Message = "Prijava pronađena." }
                : Fail("Prijava nije pronađena.");
        }

        public List<Prijava> GetPrijaveByKandidatId(int kandidataId)
        {
            return prijavaRepository.GetByKandidataId(kandidataId);
        }

        public List<Prijava> GetPrijaveByOglasId(int oglasId, int poslodavacId)
        {
            var oglas = oglasRepository.GetAll().FirstOrDefault(o => o.IdOglasa == oglasId);
            if (oglas == null || oglas.IdPoslodavca != poslodavacId)
                return new List<Prijava>();

            return prijavaRepository.GetByOglasId(oglasId);
        }

        public ResultWrapper UpdatePrijava(Prijava prijava)
        {
            if (prijava == null || prijava.IdPrijave <= 0)
                return Fail("Neispravna prijava.");

            // Update menja StatusPrijave i KomentarNaPrijavi osveži pre toga ID-eve itd.
            var ok = prijavaRepository.Update(prijava);
            return ok ? Ok("Prijava uspešno ažurirana.") : Fail("Greška prilikom ažuriranja prijave.");
        }

        public List<Prijava> GetAllPrijave()
        {
            return prijavaRepository.GetAll();
        }

      
        private static ResultWrapper Ok(string msg) => new ResultWrapper { Success = true, Message = msg };
        private static ResultWrapper Fail(string msg) => new ResultWrapper { Success = false, Message = msg };
    }
}
