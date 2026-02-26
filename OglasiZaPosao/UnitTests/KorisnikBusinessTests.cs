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
    public class KorisnikBusinessTests
    {
        private readonly Mock<IKorisnikRepository> _korisnikRepoMock;
        private readonly Mock<IOglasRepository> _oglasRepoMock;

        public KorisnikBusinessTests()
        {
            _korisnikRepoMock = new Mock<IKorisnikRepository>();
            _oglasRepoMock = new Mock<IOglasRepository>();
        }

        private KorisnikBusiness CreateSut(bool isAuthenticated, string? username, string? role)
        {
            var claims = new List<Claim>();

            if (!string.IsNullOrWhiteSpace(username))
                claims.Add(new Claim(ClaimTypes.Name, username));

            if (!string.IsNullOrWhiteSpace(role))
                claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = isAuthenticated
                ? new ClaimsIdentity(claims, "TestAuth")
                : new ClaimsIdentity(claims);

            var user = new ClaimsPrincipal(identity);

            var http = new HttpContextAccessor
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            return new KorisnikBusiness(_korisnikRepoMock.Object, _oglasRepoMock.Object, http);
        }

        #region GetKorisnici

        [Fact]
        public void GetKorisnici_PozivaGetAll_Jednom()
        {
            var sut = CreateSut(false, null, null);

            _korisnikRepoMock.Setup(x => x.GetAll()).Returns(new List<Korisnik>());

            sut.GetKorisnici();

            _korisnikRepoMock.Verify(x => x.GetAll(), Times.Once);
        }

        #endregion

        #region GetCurrentUser

        [Fact]
        public void GetCurrentUser_NijeUlogovan_VracaPraznogKorisnika()
        {
            var sut = CreateSut(false, "nikola", "Admin");

            var result = sut.GetCurrentUser();

            Assert.NotNull(result);
            Assert.Equal(0, result.IdKorisnika);
            _korisnikRepoMock.Verify(x => x.GetByNazivKorisnika(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void GetCurrentUser_Ulogovan_PozivaGetByNazivKorisnika()
        {
            _korisnikRepoMock.Setup(x => x.GetByNazivKorisnika("nikola"))
                .Returns(new Korisnik { IdKorisnika = 7, NazivKorisnika = "nikola", TipKorisnika = "Kandidat" });

            var sut = CreateSut(true, "nikola", "Kandidat");

            var result = sut.GetCurrentUser();

            Assert.Equal(7, result.IdKorisnika);
            _korisnikRepoMock.Verify(x => x.GetByNazivKorisnika("nikola"), Times.Once);
        }

        #endregion

        #region IsAdmin / IsCurrentUser

        [Fact]
        public void IsAdmin_KadJeAdmin_VracaTrue()
        {
            var sut = CreateSut(true, "a", "Admin");
            Assert.True(sut.IsAdmin());
        }

        [Fact]
        public void IsAdmin_KadNijeUlogovan_VracaFalse()
        {
            var sut = CreateSut(false, "a", "Admin");
            Assert.False(sut.IsAdmin());
        }

        [Fact]
        public void IsCurrentUser_KadJeIstiId_VracaTrue()
        {
            _korisnikRepoMock.Setup(x => x.GetByNazivKorisnika("nikola"))
                .Returns(new Korisnik { IdKorisnika = 10, NazivKorisnika = "nikola" });

            var sut = CreateSut(true, "nikola", "Kandidat");

            Assert.True(sut.IsCurrentUser(10));
        }

        [Fact]
        public void IsCurrentUser_KadNijeIstiId_VracaFalse()
        {
            _korisnikRepoMock.Setup(x => x.GetByNazivKorisnika("nikola"))
                .Returns(new Korisnik { IdKorisnika = 10, NazivKorisnika = "nikola" });

            var sut = CreateSut(true, "nikola", "Kandidat");

            Assert.False(sut.IsCurrentUser(11));
        }

        #endregion

        #region GetById

        [Fact]
        public void GetById_PozivaGet_Jednom()
        {
            _korisnikRepoMock.Setup(x => x.Get(3)).Returns(new Korisnik { IdKorisnika = 3 });

            var sut = CreateSut(false, null, null);

            var result = sut.GetById(3);

            Assert.Equal(3, result.IdKorisnika);
            _korisnikRepoMock.Verify(x => x.Get(3), Times.Once);
        }

        #endregion

        #region Suspend / Unsuspend

        [Fact]
        public void SuspendKorisnik_Admin_SuspendujeINapraviUpdate()
        {
            var target = new Korisnik { IdKorisnika = 5, TipKorisnika = "Kandidat", Suspendovan = false };
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(target);

            var sut = CreateSut(true, "admin", "Admin");

            sut.SuspendKorisnik(5);

            Assert.True(target.Suspendovan);
            _korisnikRepoMock.Verify(x => x.Update(It.Is<Korisnik>(k => k.IdKorisnika == 5 && k.Suspendovan)), Times.Once);
        }

        [Fact]
        public void SuspendKorisnik_NijeAdmin_BacaUnauthorized_I_NePozivaUpdate()
        {
            var sut = CreateSut(true, "pera", "Kandidat");

            Assert.Throws<UnauthorizedAccessException>(() => sut.SuspendKorisnik(5));

            _korisnikRepoMock.Verify(x => x.Update(It.IsAny<Korisnik>()), Times.Never);
        }

        [Fact]
        public void SuspendKorisnik_NeMozeSuspendovatiAdmina()
        {
            _korisnikRepoMock.Setup(x => x.Get(2))
                .Returns(new Korisnik { IdKorisnika = 2, TipKorisnika = "Admin", Suspendovan = false });

            var sut = CreateSut(true, "admin", "Admin");

            Assert.Throws<UnauthorizedAccessException>(() => sut.SuspendKorisnik(2));

            _korisnikRepoMock.Verify(x => x.Update(It.IsAny<Korisnik>()), Times.Never);
        }

        [Fact]
        public void UnsuspendKorisnik_Admin_UklanjaSuspenzijuINapraviUpdate()
        {
            var target = new Korisnik { IdKorisnika = 8, TipKorisnika = "Poslodavac", Suspendovan = true };
            _korisnikRepoMock.Setup(x => x.Get(8)).Returns(target);

            var sut = CreateSut(true, "admin", "Admin");

            sut.UnsuspendKorisnik(8);

            Assert.False(target.Suspendovan);
            _korisnikRepoMock.Verify(x => x.Update(It.Is<Korisnik>(k => k.IdKorisnika == 8 && !k.Suspendovan)), Times.Once);
        }

        #endregion

        #region DeleteKorisnik

        [Fact]
        public void DeleteKorisnik_KadJeTrenutniKorisnik_PozivaCloseOglase_I_Delete()
        {
            _korisnikRepoMock.Setup(x => x.GetByNazivKorisnika("nikola"))
                .Returns(new Korisnik { IdKorisnika = 20, NazivKorisnika = "nikola" });

            var sut = CreateSut(true, "nikola", "Kandidat");

            sut.DeleteKorisnik(20);

            _oglasRepoMock.Verify(x => x.CloseAllByPoslodavacId(20), Times.Once);
            _korisnikRepoMock.Verify(x => x.Delete(20), Times.Once);
        }

        [Fact]
        public void DeleteKorisnik_KadNijeTrenutniKorisnik_BacaUnauthorized_I_NePozivaDelete()
        {
            _korisnikRepoMock.Setup(x => x.GetByNazivKorisnika("nikola"))
                .Returns(new Korisnik { IdKorisnika = 20, NazivKorisnika = "nikola" });

            var sut = CreateSut(true, "nikola", "Kandidat");

            Assert.Throws<UnauthorizedAccessException>(() => sut.DeleteKorisnik(21));

            _oglasRepoMock.Verify(x => x.CloseAllByPoslodavacId(It.IsAny<int>()), Times.Never);
            _korisnikRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        #endregion
    }
}