using System;
using System.Collections.Generic;
using System.Security.Claims;
using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace UnitTest
{
    internal static class TestAuth
    {
        public static Mock<IHttpContextAccessor> CreateHttp(string? username, string role, bool authenticated = true)
        {
            var ctx = new DefaultHttpContext();

            if (!authenticated)
            {
                ctx.User = new ClaimsPrincipal(new ClaimsIdentity());
            }
            else
            {
                var claims = new List<Claim>();
                if (!string.IsNullOrWhiteSpace(username))
                    claims.Add(new Claim(ClaimTypes.Name, username));

                claims.Add(new Claim(ClaimTypes.Role, role));
                ctx.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
            }

            var httpMock = new Mock<IHttpContextAccessor>();
            httpMock.Setup(x => x.HttpContext).Returns(ctx);
            return httpMock;
        }
    }

    // =========================
    // KATEGORIJA BUSINESS TESTS
    // =========================
    public class KategorijaBusinessTests
    {
        private readonly Mock<IKategorijaRepository> _repoMock = new();

        [Fact]
        public void AddKategorija_NonAdmin_ThrowsUnauthorized()
        {
            var http = TestAuth.CreateHttp("user1", "Kandidat", true);
            var sut = new KategorijaBusiness(_repoMock.Object, http.Object);

            Assert.Throws<UnauthorizedAccessException>(() =>
                sut.AddKategorija(new Kategorija { NazivKategorije = "IT" }));

            _repoMock.Verify(r => r.Add(It.IsAny<Kategorija>()), Times.Never);
        }

        [Fact]
        public void AddKategorija_Admin_CallsRepoAdd()
        {
            var http = TestAuth.CreateHttp("admin", "Admin", true);
            var sut = new KategorijaBusiness(_repoMock.Object, http.Object);

            sut.AddKategorija(new Kategorija { NazivKategorije = "IT" });

            _repoMock.Verify(r => r.Add(It.Is<Kategorija>(k => k.NazivKategorije == "IT")), Times.Once);
        }

        [Fact]
        public void DeleteKategorija_Admin_CallsRepoDelete()
        {
            var http = TestAuth.CreateHttp("admin", "Admin", true);
            var sut = new KategorijaBusiness(_repoMock.Object, http.Object);

            sut.DeleteKategorija(5);

            _repoMock.Verify(r => r.Delete(5), Times.Once);
        }
    }

    // ======================
    // KORISNIK BUSINESS TESTS
    // ======================
    public class KorisnikBusinessTests
    {
        private readonly Mock<IKorisnikRepository> _repoMock = new();
        private readonly Mock<IOglasRepository> _oglasRepoMock = new();

        [Fact]
        public void DeleteKorisnik_NotCurrentUser_ThrowsUnauthorized()
        {
            var http = TestAuth.CreateHttp("userA", "Kandidat", true);

            _repoMock.Setup(r => r.GetByNazivKorisnika("userA"))
                .Returns(new Korisnik { IdKorisnika = 1, NazivKorisnika = "userA" });

            var sut = new KorisnikBusiness(_repoMock.Object, _oglasRepoMock.Object, http.Object);

            Assert.Throws<UnauthorizedAccessException>(() => sut.DeleteKorisnik(999));

            _repoMock.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
            _oglasRepoMock.Verify(r => r.CloseAllByPoslodavacId(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void DeleteKorisnik_CurrentUser_ClosesOglasi_ThenDeletes()
        {
            var http = TestAuth.CreateHttp("userB", "Poslodavac", true);

            _repoMock.Setup(r => r.GetByNazivKorisnika("userB"))
                .Returns(new Korisnik { IdKorisnika = 22, NazivKorisnika = "userB", TipKorisnika = "Poslodavac" });

            var sut = new KorisnikBusiness(_repoMock.Object, _oglasRepoMock.Object, http.Object);

            sut.DeleteKorisnik(22);

            _oglasRepoMock.Verify(r => r.CloseAllByPoslodavacId(22), Times.Once);
            _repoMock.Verify(r => r.Delete(22), Times.Once);
        }

        [Fact]
        public void SuspendKorisnik_NonAdmin_ThrowsUnauthorized()
        {
            var http = TestAuth.CreateHttp("u1", "Kandidat", true);
            var sut = new KorisnikBusiness(_repoMock.Object, _oglasRepoMock.Object, http.Object);

            Assert.Throws<UnauthorizedAccessException>(() => sut.SuspendKorisnik(5));
        }
    }

    // ===================
    // OGLAS BUSINESS TESTS
    // ===================
    public class OglasBusinessTests
    {
        private readonly Mock<IOglasRepository> _oglasRepoMock = new();
        private readonly Mock<IKorisnikRepository> _korisnikRepoMock = new();
        private readonly OglasBusiness _sut;

        public OglasBusinessTests()
        {
            _sut = new OglasBusiness(_oglasRepoMock.Object, _korisnikRepoMock.Object);
        }

        [Fact]
        public void AddOglas_NotPoslodavac_ThrowsUnauthorized()
        {
            _korisnikRepoMock.Setup(r => r.Get(10))
                .Returns(new Korisnik { IdKorisnika = 10, Suspendovan = false });

            var oglas = new Oglas
            {
                NazivPozicije = "Dev",
                OpisPosla = "Opis",
                Plata = 1000,
                IdKategorijaPosla = 1,
                DatumIstekaOglasa = DateTime.Now.AddDays(5)
            };

            Assert.Throws<UnauthorizedAccessException>(() =>
                _sut.AddOglas(oglas, 10, "Kandidat"));

            _oglasRepoMock.Verify(r => r.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_Poslodavac_SetsOwnerAndCallsAdd()
        {
            _korisnikRepoMock.Setup(r => r.Get(7))
                .Returns(new Korisnik { IdKorisnika = 7, Suspendovan = false });

            _oglasRepoMock.Setup(r => r.Add(It.IsAny<Oglas>())).Returns(true);

            var oglas = new Oglas
            {
                NazivPozicije = "QA",
                OpisPosla = "Testiranje",
                Plata = 1200,
                IdKategorijaPosla = 2,
                DatumIstekaOglasa = DateTime.Now.AddDays(10)
            };

            var ok = _sut.AddOglas(oglas, 7, "Poslodavac");

            Assert.True(ok);

            _oglasRepoMock.Verify(r => r.Add(It.Is<Oglas>(o =>
                o.IdPoslodavca == 7 &&
                o.StatusOglasa == "Aktivan"
            )), Times.Once);
        }

        [Fact]
        public void DeleteOglas_NotOwnerAndNotAdmin_ThrowsUnauthorized()
        {
            _oglasRepoMock.Setup(r => r.Get(11))
                .Returns(new Oglas { IdOglasa = 11, IdPoslodavca = 100 });

            Assert.Throws<UnauthorizedAccessException>(() =>
                _sut.DeleteOglas(11, 200, "Poslodavac"));

            _oglasRepoMock.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
        }
    }

    // =====================
    // PRIJAVA BUSINESS TESTS
    // =====================
    public class PrijavaBusinessTests
    {
        private readonly Mock<IPrijavaRepository> _prijavaRepoMock = new();
        private readonly Mock<IOglasRepository> _oglasRepoMock = new();
        private readonly PrijavaBusiness _sut;

        public PrijavaBusinessTests()
        {
            _sut = new PrijavaBusiness(_prijavaRepoMock.Object, _oglasRepoMock.Object);
        }

        [Fact]
        public void Apply_NotKandidat_ThrowsUnauthorized()
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                _sut.Apply(oglasId: 1, currentUserId: 10, currentUserRole: "Poslodavac", currentUserSuspended: false));
        }

        [Fact]
        public void Apply_Success_CallsRepoAdd()
        {
            _oglasRepoMock.Setup(r => r.Get(7))
                .Returns(new Oglas
                {
                    IdOglasa = 7,
                    StatusOglasa = "Aktivan",
                    DatumIstekaOglasa = DateTime.Now.AddDays(10)
                });

            _prijavaRepoMock.Setup(r => r.GetByKandidatAndOglas(9, 7))
                .Returns((Prijava)null!);

            _prijavaRepoMock.Setup(r => r.Add(It.IsAny<Prijava>())).Returns(true);

            _sut.Apply(7, 9, "Kandidat", false);

            _prijavaRepoMock.Verify(r => r.Add(It.Is<Prijava>(p =>
                p.IdKandidata == 9 &&
                p.IdOglasa == 7 &&
                p.StatusPrijave == "Na čekanju"
            )), Times.Once);
        }

        [Fact]
        public void Withdraw_AsAdmin_DeletesAnyPrijava()
        {
            _prijavaRepoMock.Setup(r => r.Get(55))
                .Returns(new Prijava { IdPrijave = 55, IdKandidata = 999, IdOglasa = 1 });

            _sut.Withdraw(55, 1, "Admin");

            _prijavaRepoMock.Verify(r => r.Delete(55), Times.Once);
        }
    }
}