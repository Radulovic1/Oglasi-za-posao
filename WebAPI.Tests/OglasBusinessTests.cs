using System;
using System.Linq;
using BusinessLayer.Implementation;
using DataAccessLayer;
using Entities;
using WebAPI.Tests.Helpers;
using Xunit;

namespace WebAPI.Tests
{
    public class OglasBusinessTests
    {
        private (OglasBusiness biz, FakeOglasRepository ores) Make()
        {
            var ores = new FakeOglasRepository();
            var biz = new OglasBusiness(ores);
            return (biz, ores);
        }

        private static Oglas ValidAd(int employerId = 10, string title = "Dev")
        {
            return new Oglas
            {
                NazivPozicije = title,
                OpisPosla = "Opis",
                DatumObjaveOglasa = DateTime.Now,
                DatumIstekaOglasa = DateTime.Now.AddDays(30),
                Plata = 1000,
                StatusOglasa = "Open",
                IdPoslodavca = employerId,
                IdKategorijaPosla = 1
            };
        }

        [Fact]
        public void Add_Fails_DuplicateOpenTitle_SameEmployer()
        {
            var (biz, repo) = Make();
            repo.Add(ValidAd(10, "Dev")); // existing open and not expired

            var res = biz.AddOglas(ValidAd(10, "dev")); // same (case-insensitive)
            Assert.False(res.Success);
        }

        [Fact]
        public void Update_Fails_DuplicateOpenTitle_SameEmployer_OtherAd()
        {
            var (biz, repo) = Make();
            var a = ValidAd(10, "Dev"); repo.Add(a);
            var b = ValidAd(10, "Tester"); repo.Add(b);

            // Try to rename b to "Dev" (which already exists as open)
            b.NazivPozicije = "Dev";
            var res = biz.UpdateOglas(b);
            Assert.False(res.Success);
        }

        [Fact]
        public void Add_Fails_InvalidDates()
        {
            var (biz, _) = Make();
            var bad = ValidAd();
            bad.DatumIstekaOglasa = bad.DatumObjaveOglasa; // not after
            var res = biz.AddOglas(bad);
            Assert.False(res.Success);
        }

        [Fact]
        public void Add_Succeeds_Valid()
        {
            var (biz, _) = Make();
            var res = biz.AddOglas(ValidAd());
            Assert.True(res.Success);
        }
    }
}
