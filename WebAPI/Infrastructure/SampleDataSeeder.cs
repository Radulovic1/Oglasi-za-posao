using System;
using System.Collections.Generic;
using System.Linq;
using Core.Bezbednost;
using DataAccessLayer;
using Entities;

namespace WebAPI.Infrastructure
{
    /// <summary>
    /// Idempotent sample-data seeder. Safe to run every startup.
    /// </summary>
    public static class SampleDataSeeder
    {
        public static void Seed(IServiceProvider services)
        {
            var korisnikRepo = (IKorisnikRepository)services.GetService(typeof(IKorisnikRepository))!;
            var kategorijaRepo = (IKategorijaRepository)services.GetService(typeof(IKategorijaRepository))!;
            var oglasRepo = (IOglasRepository)services.GetService(typeof(IOglasRepository))!;
            var prijavaRepo = (IPrijavaRepository)services.GetService(typeof(IPrijavaRepository))!;

            try
            {
                // === KATEGORIJE ===
                int itId = GetOrCreateKategorija(kategorijaRepo, "IT");
                int administracija = GetOrCreateKategorija(kategorijaRepo, "Administracija");
                int prodaja = GetOrCreateKategorija(kategorijaRepo, "Prodaja");
                int marketing = GetOrCreateKategorija(kategorijaRepo, "Marketing");

                // === KORISNICI ===
                var poslodavci = new[]
                {
                    new UserSeed("Nikola Petrović", "nikola@firma.rs",   "poslodavac", "IT kompanija",         "HR, Recruiter",   "Pass123!"),
                    new UserSeed("Ana Marković",    "ana@tehno.rs",      "poslodavac", "Softverska kuća",      "Management",      "Pass123!"),
                    new UserSeed("Miloš Jovanović", "milos@prodaja.rs",  "poslodavac", "Trgovačko preduzeće",  "Prodaja",         "Pass123!"),
                    new UserSeed("Ivana Ristić",    "ivana@firma.rs",    "poslodavac", "Konsalting agencija",  "HR",              "Pass123!"),
                };

                var kandidati = new[]
                {
                    new UserSeed("Petar Ilić",       "petar@gmail.com",    "kandidat", "Junior developer", "C#, SQL",                 "Lozinka1!"),
                    new UserSeed("Jovana Stanković", "jovana@mail.rs",     "kandidat", "QA inženjer",      "Testing, Selenium",       "Lozinka1!"),
                    new UserSeed("Marko Kovačević",  "marko@mail.rs",      "kandidat", "Marketing spec.",  "SEO, Content",            "Lozinka1!"),
                    new UserSeed("Sara Nikolić",     "sara@gmail.com",     "kandidat", "Student",          "MS Office, Komunikacija", "Lozinka1!"),
                };

                var employerIds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                var candidateIds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                foreach (var u in poslodavci)
                    employerIds[u.Email] = GetOrCreateKorisnik(korisnikRepo, u);

                foreach (var u in kandidati)
                    candidateIds[u.Email] = GetOrCreateKorisnik(korisnikRepo, u);

                // === OGLASI ===
                var oglasi = new[]
                {
                    // by-position args to avoid named-arg casing issues
                    new OglasSeed("nikola@firma.rs", "Junior .NET Developer",
                        "Rad na razvoju web aplikacija u .NET okruženju.", 30, 120000m, "Open", itId),

                    new OglasSeed("ana@tehno.rs", "QA Tester",
                        "Testiranje softvera, pisanje test slučajeva i automatizacija.", 20, 100000m, "Open", itId),

                    new OglasSeed("milos@prodaja.rs", "Prodavac u maloprodaji",
                        "Rad sa kupcima, rad na kasi i popunjavanje rafova.", -5, 80000m, "Closed", prodaja),
                };

                var oglasIds = new Dictionary<(int EmployerId, string Title), int>();
                foreach (var o in oglasi)
                {
                    if (!employerIds.TryGetValue(o.EmployerEmail, out var empId)) continue;

                    var id = GetOrCreateOglas(
                        oglasRepo,
                        empId,
                        o.Naziv,
                        o.Opis,
                        DateTime.Now,
                        DateTime.Now.AddDays(o.DaysToExpire),
                        o.Plata,
                        o.Status,
                        o.KategorijaId
                    );

                    oglasIds[(empId, o.Naziv)] = id;
                }

                // === PRIJAVE ===
                TryCreatePrijava(
                    prijavaRepo, candidateIds, employerIds, oglasIds,
                    "petar@gmail.com", "nikola@firma.rs", "Junior .NET Developer",
                    "U razmatranju", "Dobar CV, zakazati intervju."
                );

                TryCreatePrijava(
                    prijavaRepo, candidateIds, employerIds, oglasIds,
                    "jovana@mail.rs", "ana@tehno.rs", "QA Tester",
                    "Prihvaćeno", "Odličan utisak, zaposliti."
                );

                TryCreatePrijava(
                    prijavaRepo, candidateIds, employerIds, oglasIds,
                    "marko@mail.rs", "ana@tehno.rs", "QA Tester",
                    "Odbijeno", "Nedovoljno iskustva u automatizaciji."
                );
            }
            catch
            {
                // swallow seeding errors to avoid blocking app start (optional: log)
            }
        }

        // ---------- helpers ----------

        private static int GetOrCreateKategorija(IKategorijaRepository repo, string name)
        {
            var all = repo.GetAll() ?? new List<Kategorija>();
            var existing = all.FirstOrDefault(c => string.Equals(c.NazivKategorije, name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing.IdKategorije;

            repo.Add(new Kategorija { NazivKategorije = name });
            return repo.GetAll().First(c => string.Equals(c.NazivKategorije, name, StringComparison.OrdinalIgnoreCase)).IdKategorije;
        }

        private static int GetOrCreateKorisnik(IKorisnikRepository repo, UserSeed u)
        {
            var all = repo.GetAll() ?? new List<Korisnik>();
            var existing = all.FirstOrDefault(k => string.Equals(k.EmailKorisnika, u.Email, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing.IdKorisnika;

            repo.Add(new Korisnik
            {
                NazivKorisnika = u.Name,
                EmailKorisnika = u.Email,
                LozinkaKorisnika = HashingHelper.CreateHash(u.PlainPassword),
                TipKorisnika = u.Tip,
                OpisKorisnika = u.Opis,
                VestineKorisnika = u.Vestine,
                DatumRegistracije = DateTime.Now
            });

            return repo.GetAll().First(k => string.Equals(k.EmailKorisnika, u.Email, StringComparison.OrdinalIgnoreCase)).IdKorisnika;
        }

        private static int GetOrCreateOglas(
            IOglasRepository repo,
            int employerId,
            string title,
            string opis,
            DateTime objava,
            DateTime istek,
            decimal plata,
            string status,
            int kategorijaId)
        {
            var all = repo.GetAll() ?? new List<Oglas>();
            var existing = all.FirstOrDefault(o =>
                o.IdPoslodavca == employerId &&
                string.Equals(o.NazivPozicije, title, StringComparison.OrdinalIgnoreCase));

            if (existing != null) return existing.IdOglasa;

            repo.Add(new Oglas
            {
                NazivPozicije = title,
                OpisPosla = opis,
                DatumObjaveOglasa = objava,
                DatumIstekaOglasa = istek,
                Plata = plata,
                StatusOglasa = status,
                IdPoslodavca = employerId,
                IdKategorijaPosla = kategorijaId
            });

            return repo.GetAll().First(o =>
                o.IdPoslodavca == employerId &&
                string.Equals(o.NazivPozicije, title, StringComparison.OrdinalIgnoreCase)).IdOglasa;
        }

        private static void TryCreatePrijava(
            IPrijavaRepository prijavaRepo,
            Dictionary<string, int> candidateIds,
            Dictionary<string, int> employerIds,
            Dictionary<(int EmployerId, string Title), int> oglasIds,
            string kandidatEmail,
            string employerEmail,
            string oglasNaziv,
            string status,
            string komentar)
        {
            if (!candidateIds.TryGetValue(kandidatEmail, out var kandidatId)) return;
            if (!employerIds.TryGetValue(employerEmail, out var employerId)) return;
            if (!oglasIds.TryGetValue((employerId, oglasNaziv), out var oglasId))
            {
                // fallback by title only (shouldn't happen with our keys)
                var maybe = oglasIds.FirstOrDefault(k => string.Equals(k.Key.Title, oglasNaziv, StringComparison.OrdinalIgnoreCase));
                if (maybe.Value == 0) return;
                oglasId = maybe.Value;
            }

            var exists = prijavaRepo.GetByOglasId(oglasId).Any(p => p.IdKandidata == kandidatId);
            if (exists) return;

            prijavaRepo.Add(new Prijava
            {
                DatumPrijave = DateTime.Now,
                StatusPrijave = status,
                KomentarNaPrijavi = komentar,
                IdKandidata = kandidatId,
                IdOglasa = oglasId
            });
        }

        private record UserSeed(string Name, string Email, string Tip, string Opis, string Vestine, string PlainPassword);
        private record OglasSeed(string EmployerEmail, string Naziv, string Opis, int DaysToExpire, decimal Plata, string Status, int KategorijaId);
    }
}
