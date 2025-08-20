using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer;
using Entities;
using Core.Interface;

namespace WebAPI.Tests.Helpers
{
    // --- Fake base repository to mirror Core.Interface.IRepository<T> ---
    public abstract class FakeRepoBase<T> : IRepository<T>
    {
        public abstract bool Add(T item);
        public abstract bool Delete(T item);
        public abstract List<T> GetAll();
        public abstract bool Update(T item);
    }

    public class FakeKorisnikRepository : FakeRepoBase<Korisnik>, IKorisnikRepository
    {
        private readonly List<Korisnik> _store = new();
        private int _nextId = 1;

        public override bool Add(Korisnik k)
        {
            if (k.IdKorisnika <= 0) k.IdKorisnika = _nextId++;
            _store.Add(Clone(k));
            return true;
        }

        public override bool Delete(Korisnik k)
        {
            var idx = _store.FindIndex(x => x.IdKorisnika == k.IdKorisnika);
            if (idx >= 0) { _store.RemoveAt(idx); return true; }
            return false;
        }

        public override List<Korisnik> GetAll() => _store.Select(Clone).ToList();

        public Korisnik GetByEmail(string email)
        {
            var k = _store.FirstOrDefault(x => string.Equals(x.EmailKorisnika, email, StringComparison.OrdinalIgnoreCase));
            return k == null ? null! : Clone(k);
        }

        public override bool Update(Korisnik k)
        {
            var existing = _store.FirstOrDefault(x => x.IdKorisnika == k.IdKorisnika);
            if (existing == null) return false;
            existing.NazivKorisnika = k.NazivKorisnika;
            existing.EmailKorisnika = k.EmailKorisnika;
            existing.LozinkaKorisnika = k.LozinkaKorisnika;
            existing.TipKorisnika = k.TipKorisnika;
            existing.OpisKorisnika = k.OpisKorisnika;
            existing.VestineKorisnika = k.VestineKorisnika;
            existing.DatumRegistracije = k.DatumRegistracije;
            return true;
        }

        private static Korisnik Clone(Korisnik k) => new Korisnik
        {
            IdKorisnika = k.IdKorisnika,
            NazivKorisnika = k.NazivKorisnika,
            EmailKorisnika = k.EmailKorisnika,
            LozinkaKorisnika = k.LozinkaKorisnika,
            TipKorisnika = k.TipKorisnika,
            OpisKorisnika = k.OpisKorisnika,
            VestineKorisnika = k.VestineKorisnika,
            DatumRegistracije = k.DatumRegistracije
        };
    }

    public class FakeOglasRepository : FakeRepoBase<Oglas>, IOglasRepository
    {
        private readonly List<Oglas> _store = new();
        private int _nextId = 1;

        public override bool Add(Oglas o)
        {
            if (o.IdOglasa <= 0) o.IdOglasa = _nextId++;
            _store.Add(Clone(o));
            return true;
        }

        public override bool Delete(Oglas o)
        {
            var idx = _store.FindIndex(x => x.IdOglasa == o.IdOglasa);
            if (idx >= 0) { _store.RemoveAt(idx); return true; }
            return false;
        }

        public override List<Oglas> GetAll() => _store.Select(Clone).ToList();

        public List<Oglas> GetByPoslodavacId(int poslodavacId) =>
            _store.Where(x => x.IdPoslodavca == poslodavacId).Select(Clone).ToList();

        public List<Oglas> GetByKategorijaId(int kategorijaId) =>
            _store.Where(x => x.IdKategorijaPosla == kategorijaId).Select(Clone).ToList();

        public override bool Update(Oglas o)
        {
            var existing = _store.FirstOrDefault(x => x.IdOglasa == o.IdOglasa);
            if (existing == null) return false;
            existing.NazivPozicije = o.NazivPozicije;
            existing.OpisPosla = o.OpisPosla;
            existing.DatumObjaveOglasa = o.DatumObjaveOglasa;
            existing.DatumIstekaOglasa = o.DatumIstekaOglasa;
            existing.Plata = o.Plata;
            existing.StatusOglasa = o.StatusOglasa;
            existing.IdPoslodavca = o.IdPoslodavca;
            existing.IdKategorijaPosla = o.IdKategorijaPosla;
            return true;
        }

        private static Oglas Clone(Oglas o) => new Oglas
        {
            IdOglasa = o.IdOglasa,
            NazivPozicije = o.NazivPozicije,
            OpisPosla = o.OpisPosla,
            DatumObjaveOglasa = o.DatumObjaveOglasa,
            DatumIstekaOglasa = o.DatumIstekaOglasa,
            Plata = o.Plata,
            StatusOglasa = o.StatusOglasa,
            IdPoslodavca = o.IdPoslodavca,
            IdKategorijaPosla = o.IdKategorijaPosla
        };
    }

    public class FakePrijavaRepository : FakeRepoBase<Prijava>, IPrijavaRepository
    {
        private readonly List<Prijava> _store = new();
        private int _nextId = 1;

        public override bool Add(Prijava p)
        {
            if (p.IdPrijave <= 0) p.IdPrijave = _nextId++;
            _store.Add(Clone(p));
            return true;
        }

        public override bool Delete(Prijava p)
        {
            var idx = _store.FindIndex(x => x.IdPrijave == p.IdPrijave);
            if (idx >= 0) { _store.RemoveAt(idx); return true; }
            return false;
        }

        public override List<Prijava> GetAll() => _store.Select(Clone).ToList();

        public List<Prijava> GetByKandidataId(int kandidataId) =>
            _store.Where(x => x.IdKandidata == kandidataId).Select(Clone).ToList();

        public List<Prijava> GetByOglasId(int oglasId) =>
            _store.Where(x => x.IdOglasa == oglasId).Select(Clone).ToList();

        public override bool Update(Prijava p)
        {
            var existing = _store.FirstOrDefault(x => x.IdPrijave == p.IdPrijave);
            if (existing == null) return false;
            // Update only the fields you use in Business
            if (p.DatumPrijave != default) existing.DatumPrijave = p.DatumPrijave;
            if (!string.IsNullOrEmpty(p.StatusPrijave)) existing.StatusPrijave = p.StatusPrijave;
            if (p.KomentarNaPrijavi != null) existing.KomentarNaPrijavi = p.KomentarNaPrijavi;
            if (p.IdKandidata > 0) existing.IdKandidata = p.IdKandidata;
            if (p.IdOglasa > 0) existing.IdOglasa = p.IdOglasa;
            return true;
        }

        private static Prijava Clone(Prijava p) => new Prijava
        {
            IdPrijave = p.IdPrijave,
            DatumPrijave = p.DatumPrijave,
            StatusPrijave = p.StatusPrijave,
            KomentarNaPrijavi = p.KomentarNaPrijavi,
            IdKandidata = p.IdKandidata,
            IdOglasa = p.IdOglasa
        };
    }
}
