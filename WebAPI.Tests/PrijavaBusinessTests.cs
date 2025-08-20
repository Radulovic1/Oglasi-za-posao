using System;
using System.Linq;
using BusinessLayer.Implementation;
using DataAccessLayer;
using Entities;
using WebAPI.Tests.Helpers;
using Xunit;

namespace WebAPI.Tests
{
    public class PrijavaBusinessTests
    {
        private (PrijavaBusiness pbiz, FakePrijavaRepository prepo, FakeOglasRepository orepo) Make()
        {
            var prepo = new FakePrijavaRepository();
            var orepo = new FakeOglasRepository();
            var pbiz = new PrijavaBusiness(prepo, orepo);
            return (pbiz, prepo, orepo);
        }

        [Fact]
        public void Add_Fails_DuplicateApplication()
        {
            var (pbiz, prepo, _) = Make();
            prepo.Add(new Prijava
            {
                DatumPrijave = DateTime.Now,
                StatusPrijave = "Nova",
                KomentarNaPrijavi = "",
                IdKandidata = 5,
                IdOglasa = 100
            });

            var res = pbiz.AddPrijava(new Prijava
            {
                DatumPrijave = DateTime.Now,
                StatusPrijave = "Nova",
                KomentarNaPrijavi = "",
                IdKandidata = 5,
                IdOglasa = 100
            });

            Assert.False(res.Success);
        }

        [Fact]
        public void GetPrijaveByOglasId_ReturnsEmpty_WhenEmployerMismatch()
        {
            var (pbiz, prepo, orepo) = Make();

            // oglas belongs to employer 10
            orepo.Add(new Oglas
            {
                IdOglasa = 200,
                NazivPozicije = "Dev",
                OpisPosla = "Opis",
                DatumObjaveOglasa = DateTime.Now,
                DatumIstekaOglasa = DateTime.Now.AddDays(30),
                Plata = 1000,
                StatusOglasa = "Open",
                IdPoslodavca = 10,
                IdKategorijaPosla = 1
            });

            prepo.Add(new Prijava
            {
                IdOglasa = 200,
                IdKandidata = 5,
                StatusPrijave = "Nova",
                DatumPrijave = DateTime.Now
            });

            // Ask as wrong employer (11)
            var list = pbiz.GetPrijaveByOglasId(200, 11);
            Assert.Empty(list);
        }

        [Fact]
        public void Update_Succeeds()
        {
            var (pbiz, prepo, _) = Make();
            prepo.Add(new Prijava
            {
                IdPrijave = 1,
                IdOglasa = 100,
                IdKandidata = 5,
                StatusPrijave = "Nova",
                DatumPrijave = DateTime.Now
            });

            var res = pbiz.UpdatePrijava(new Prijava
            {
                IdPrijave = 1,
                StatusPrijave = "Prihvaćeno",
                KomentarNaPrijavi = "Vidimo se na intervjuu"
            });

            Assert.True(res.Success);
            var saved = prepo.GetAll().First(p => p.IdPrijave == 1);
            Assert.Equal("Prihvaćeno", saved.StatusPrijave);
            Assert.Equal("Vidimo se na intervjuu", saved.KomentarNaPrijavi);
        }

        [Fact]
        public void Add_Fails_InvalidIds()
        {
            var (pbiz, _, _) = Make();

            var res1 = pbiz.AddPrijava(new Prijava { IdKandidata = 0, IdOglasa = 10 });
            var res2 = pbiz.AddPrijava(new Prijava { IdKandidata = 5, IdOglasa = 0 });

            Assert.False(res1.Success);
            Assert.False(res2.Success);
        }
    }
}
