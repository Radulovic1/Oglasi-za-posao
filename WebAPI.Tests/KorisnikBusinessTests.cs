using System;
using System.Linq;
using BusinessLayer.Implementation;
using Core.Bezbednost;
using DataAccessLayer;
using Entities;
using Entities.DTO;
using WebAPI.Tests.Helpers;
using Xunit;

namespace WebAPI.Tests
{
    public class KorisnikBusinessTests
    {
        private (KorisnikBusiness biz, FakeKorisnikRepository kres, FakeOglasRepository ores) Make()
        {
            var kres = new FakeKorisnikRepository();
            var ores = new FakeOglasRepository();
            var biz = new KorisnikBusiness(kres, ores);
            return (biz, kres, ores);
        }

        [Fact]
        public void Add_Fails_WhenEmailInvalid()
        {
            var (biz, _, _) = Make();
            var res = biz.Add(new Korisnik
            {
                NazivKorisnika = "Marko",
                EmailKorisnika = "bad-email",
                LozinkaKorisnika = "Password1",
                TipKorisnika = "kandidat"
            });
            Assert.False(res.Success);
        }

        [Fact]
        public void Add_Fails_WhenPasswordWeak()
        {
            var (biz, _, _) = Make();
            var res = biz.Add(new Korisnik
            {
                NazivKorisnika = "Marko",
                EmailKorisnika = "m@test.com",
                LozinkaKorisnika = "short",
                TipKorisnika = "kandidat"
            });
            Assert.False(res.Success);
        }

        [Fact]
        public void Add_Fails_WhenEmailDuplicate()
        {
            var (biz, kres, _) = Make();
            kres.Add(new Korisnik
            {
                NazivKorisnika = "A",
                EmailKorisnika = "dupe@test.com",
                LozinkaKorisnika = "X",
                TipKorisnika = "kandidat",
                DatumRegistracije = DateTime.Now
            });

            var res = biz.Add(new Korisnik
            {
                NazivKorisnika = "B",
                EmailKorisnika = "dupe@test.com",
                LozinkaKorisnika = "Password1",
                TipKorisnika = "kandidat"
            });

            Assert.False(res.Success);
        }

        [Fact]
        public void Add_Fails_WhenNameDuplicate()
        {
            var (biz, kres, _) = Make();
            kres.Add(new Korisnik
            {
                NazivKorisnika = "Zauzeto",
                EmailKorisnika = "z@test.com",
                LozinkaKorisnika = "X",
                TipKorisnika = "kandidat",
                DatumRegistracije = DateTime.Now
            });

            var res = biz.Add(new Korisnik
            {
                NazivKorisnika = "zauzeto", // case-insensitive
                EmailKorisnika = "other@test.com",
                LozinkaKorisnika = "Password1",
                TipKorisnika = "kandidat"
            });

            Assert.False(res.Success);
        }

        [Fact]
        public void Add_HashesPassword_AndSetsDate()
        {
            var (biz, kres, _) = Make();
            var res = biz.Add(new Korisnik
            {
                NazivKorisnika = "Novi",
                EmailKorisnika = "n@test.com",
                LozinkaKorisnika = "Password1",
                TipKorisnika = "kandidat"
            });
            Assert.True(res.Success);

            var k = kres.GetAll().First(x => x.EmailKorisnika == "n@test.com");
            Assert.NotEqual("Password1", k.LozinkaKorisnika);
            Assert.False(k.DatumRegistracije == default);
        }

        [Fact]
        public void Login_Succeeds_WithCorrectCredentials()
        {
            var (biz, kres, _) = Make();
            var hashed = HashingHelper.CreateHash("Password1");
            kres.Add(new Korisnik
            {
                NazivKorisnika = "User",
                EmailKorisnika = "u@test.com",
                LozinkaKorisnika = hashed,
                TipKorisnika = "kandidat",
                DatumRegistracije = DateTime.Now
            });

            var res = biz.Login(new LoginDTO { Email = "u@test.com", Password = "Password1" });
            Assert.True(res.Success);
            Assert.NotNull(res.Data);
        }

        [Fact]
        public void Update_Fails_WhenDuplicateEmail_OtherUser()
        {
            var (biz, kres, _) = Make();
            var a = new Korisnik { NazivKorisnika = "A", EmailKorisnika = "a@test.com", LozinkaKorisnika = "X", TipKorisnika = "kandidat", DatumRegistracije = DateTime.Now };
            var b = new Korisnik { NazivKorisnika = "B", EmailKorisnika = "b@test.com", LozinkaKorisnika = "X", TipKorisnika = "kandidat", DatumRegistracije = DateTime.Now };
            kres.Add(a); kres.Add(b);

            b.EmailKorisnika = "a@test.com";
            var res = biz.Update(b);
            Assert.False(res.Success);
        }

        [Fact]
        public void Update_Fails_WhenDuplicateName_OtherUser()
        {
            var (biz, kres, _) = Make();
            var a = new Korisnik { NazivKorisnika = "Ime", EmailKorisnika = "a@test.com", LozinkaKorisnika = "X", TipKorisnika = "kandidat", DatumRegistracije = DateTime.Now };
            var b = new Korisnik { NazivKorisnika = "Drugi", EmailKorisnika = "b@test.com", LozinkaKorisnika = "X", TipKorisnika = "kandidat", DatumRegistracije = DateTime.Now };
            kres.Add(a); kres.Add(b);

            b.NazivKorisnika = "ime";
            var res = biz.Update(b);
            Assert.False(res.Success);
        }
    }
}
