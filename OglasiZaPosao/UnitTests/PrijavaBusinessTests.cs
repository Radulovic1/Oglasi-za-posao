using System;
using System.Collections.Generic;
using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;
using Xunit;

namespace UnitTest
{
    public class PrijavaBusinessTests
    {
        private readonly Mock<IPrijavaRepository> _prijavaRepoMock;
        private readonly Mock<IOglasRepository> _oglasRepoMock;
        private readonly Mock<IKorisnikRepository> _korisnikRepoMock;

        private readonly PrijavaBusiness _prijavaBusiness;

        public PrijavaBusinessTests()
        {
            _prijavaRepoMock = new Mock<IPrijavaRepository>();
            _oglasRepoMock = new Mock<IOglasRepository>();
            _korisnikRepoMock = new Mock<IKorisnikRepository>();

            _prijavaBusiness = new PrijavaBusiness(
                _prijavaRepoMock.Object,
                _oglasRepoMock.Object,
                _korisnikRepoMock.Object);
        }

        #region Apply

        [Fact]
        public void Apply_NijeKandidat_BacaUnauthorized_I_NePozivaAdd()
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                _prijavaBusiness.Apply(oglasId: 1, currentUserId: 10, currentUserRole: "Poslodavac", currentUserSuspended: false));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void Apply_SuspendovanKandidat_BacaUnauthorized_I_NePozivaAdd()
        {
            Assert.Throws<UnauthorizedAccessException>(() =>
                _prijavaBusiness.Apply(oglasId: 1, currentUserId: 10, currentUserRole: "Kandidat", currentUserSuspended: true));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void Apply_OglasNePostoji_BacaException_I_NePozivaAdd()
        {
            _oglasRepoMock.Setup(x => x.Get(1)).Returns(new Oglas());

            Assert.Throws<Exception>(() =>
                _prijavaBusiness.Apply(oglasId: 1, currentUserId: 10, currentUserRole: "Kandidat", currentUserSuspended: false));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void Apply_OglasNijeAktivan_BacaException_I_NePozivaAdd()
        {
            _oglasRepoMock.Setup(x => x.Get(1)).Returns(new Oglas
            {
                IdOglasa = 1,
                StatusOglasa = "Zatvoren",
                DatumIstekaOglasa = DateTime.Now.AddDays(10)
            });

            Assert.Throws<Exception>(() =>
                _prijavaBusiness.Apply(1, 10, "Kandidat", false));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void Apply_OglasIstekao_BacaException_I_NePozivaAdd()
        {
            _oglasRepoMock.Setup(x => x.Get(1)).Returns(new Oglas
            {
                IdOglasa = 1,
                StatusOglasa = "Aktivan",
                DatumIstekaOglasa = DateTime.Now.AddDays(-1)
            });

            Assert.Throws<Exception>(() =>
                _prijavaBusiness.Apply(1, 10, "Kandidat", false));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void Apply_VecPostojiPrijava_BacaException_I_NePozivaAdd()
        {
            _oglasRepoMock.Setup(x => x.Get(1)).Returns(new Oglas
            {
                IdOglasa = 1,
                StatusOglasa = "Aktivan",
                DatumIstekaOglasa = DateTime.Now.AddDays(10)
            });

            _prijavaRepoMock.Setup(x => x.GetByKandidatAndOglas(10, 1))
                .Returns(new Prijava { IdPrijave = 99, IdKandidata = 10, IdOglasa = 1 });

            Assert.Throws<Exception>(() =>
                _prijavaBusiness.Apply(1, 10, "Kandidat", false));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void Apply_AddVratiFalse_BacaException()
        {
            _oglasRepoMock.Setup(x => x.Get(1)).Returns(new Oglas
            {
                IdOglasa = 1,
                StatusOglasa = "Aktivan",
                DatumIstekaOglasa = DateTime.Now.AddDays(10)
            });

            _prijavaRepoMock.Setup(x => x.GetByKandidatAndOglas(10, 1))
                .Returns(new Prijava()); // IdPrijave=0

            _prijavaRepoMock.Setup(x => x.Add(It.IsAny<Prijava>()))
                .Returns(false);

            Assert.Throws<Exception>(() =>
                _prijavaBusiness.Apply(1, 10, "Kandidat", false));

            _prijavaRepoMock.Verify(x => x.Add(It.IsAny<Prijava>()), Times.Once);
        }

        [Fact]
        public void Apply_Validno_PozivaAdd_I_PostavljaPocetneVrednosti()
        {
            _oglasRepoMock.Setup(x => x.Get(1)).Returns(new Oglas
            {
                IdOglasa = 1,
                StatusOglasa = "Aktivan",
                DatumIstekaOglasa = DateTime.Now.AddDays(10)
            });

            _prijavaRepoMock.Setup(x => x.GetByKandidatAndOglas(10, 1))
                .Returns(new Prijava()); // IdPrijave=0

            _prijavaRepoMock.Setup(x => x.Add(It.IsAny<Prijava>()))
                .Returns(true);

            _prijavaBusiness.Apply(1, 10, "Kandidat", false);

            _prijavaRepoMock.Verify(x => x.Add(It.Is<Prijava>(p =>
                p.IdKandidata == 10 &&
                p.IdOglasa == 1 &&
                p.StatusPrijave == "Na čekanju" &&
                (p.KomentarNaPrijavi ?? "") == ""
            )), Times.Once);
        }

        #endregion

        #region Withdraw

        [Fact]
        public void Withdraw_PrijavaNePostoji_BacaException()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava());

            Assert.Throws<Exception>(() => _prijavaBusiness.Withdraw(1, 10, "Kandidat"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void Withdraw_Admin_BriseBiloKojuPrijavu()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 55, IdOglasa = 7 });
            _prijavaRepoMock.Setup(x => x.Delete(1)).Returns(true);

            _prijavaBusiness.Withdraw(1, 999, "Admin");

            _prijavaRepoMock.Verify(x => x.Delete(1), Times.Once);
        }

        [Fact]
        public void Withdraw_Kandidat_BriseSvojuPrijavu()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });
            _prijavaRepoMock.Setup(x => x.Delete(1)).Returns(true);

            _prijavaBusiness.Withdraw(1, 10, "Kandidat");

            _prijavaRepoMock.Verify(x => x.Delete(1), Times.Once);
        }

        [Fact]
        public void Withdraw_Kandidat_NijeNjegovaPrijava_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 11, IdOglasa = 7 });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.Withdraw(1, 10, "Kandidat"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void Withdraw_Poslodavac_KorisnikNePostoji_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik());

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.Withdraw(1, 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void Withdraw_Poslodavac_Suspendovan_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = true });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.Withdraw(1, 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void Withdraw_Poslodavac_OglasNePostoji_BacaException()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = false });
            _oglasRepoMock.Setup(x => x.Get(7)).Returns(new Oglas());

            Assert.Throws<Exception>(() => _prijavaBusiness.Withdraw(1, 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void Withdraw_Poslodavac_NijeVlasnikOglasa_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = false });
            _oglasRepoMock.Setup(x => x.Get(7)).Returns(new Oglas { IdOglasa = 7, IdPoslodavca = 99 });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.Withdraw(1, 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void Withdraw_Poslodavac_VlasnikOglasa_PozivaDelete()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = false });
            _oglasRepoMock.Setup(x => x.Get(7)).Returns(new Oglas { IdOglasa = 7, IdPoslodavca = 5 });
            _prijavaRepoMock.Setup(x => x.Delete(1)).Returns(true);

            _prijavaBusiness.Withdraw(1, 5, "Poslodavac");

            _prijavaRepoMock.Verify(x => x.Delete(1), Times.Once);
        }

        [Fact]
        public void Withdraw_NepoznataRola_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.Withdraw(1, 10, "X"));

            _prijavaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region UpdateStatus

        [Fact]
        public void UpdateStatus_PrijavaNePostoji_BacaException()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava());

            Assert.Throws<Exception>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_StatusNijeValidan_BacaException()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });

            Assert.Throws<Exception>(() => _prijavaBusiness.UpdateStatus(1, "Neki", "", 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_Admin_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 999, "Admin"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_NijePoslodavac_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 10, "Kandidat"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_Poslodavac_KorisnikNePostoji_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik());

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_Poslodavac_Suspendovan_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = true });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_Poslodavac_OglasNePostoji_BacaException()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = false });
            _oglasRepoMock.Setup(x => x.Get(7)).Returns(new Oglas());

            Assert.Throws<Exception>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_Poslodavac_NijeVlasnik_BacaUnauthorized()
        {
            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(new Prijava { IdPrijave = 1, IdOglasa = 7 });
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = false });
            _oglasRepoMock.Setup(x => x.Get(7)).Returns(new Oglas { IdOglasa = 7, IdPoslodavca = 99 });

            Assert.Throws<UnauthorizedAccessException>(() => _prijavaBusiness.UpdateStatus(1, "Na čekanju", "", 5, "Poslodavac"));

            _prijavaRepoMock.Verify(x => x.Update(It.IsAny<Prijava>()), Times.Never);
        }

        [Fact]
        public void UpdateStatus_Poslodavac_Vlasnik_UpisujeStatusIKomentar_I_PozivaUpdate()
        {
            var prijava = new Prijava { IdPrijave = 1, IdOglasa = 7, StatusPrijave = "Na čekanju", KomentarNaPrijavi = "" };

            _prijavaRepoMock.Setup(x => x.Get(1)).Returns(prijava);
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik { IdKorisnika = 5, Suspendovan = false });
            _oglasRepoMock.Setup(x => x.Get(7)).Returns(new Oglas { IdOglasa = 7, IdPoslodavca = 5 });

            _prijavaBusiness.UpdateStatus(1, "Prihvaćen", "OK", 5, "Poslodavac");

            Assert.Equal("Prihvaćen", prijava.StatusPrijave);
            Assert.Equal("OK", prijava.KomentarNaPrijavi);

            _prijavaRepoMock.Verify(x => x.Update(It.Is<Prijava>(p =>
                p.IdPrijave == 1 &&
                p.StatusPrijave == "Prihvaćen" &&
                p.KomentarNaPrijavi == "OK"
            )), Times.Once);
        }

        #endregion

        #region Query methods

        [Fact]
        public void GetForKandidat_PozivaRepoGetByKandidatId()
        {
            _prijavaRepoMock.Setup(x => x.GetByKandidatId(10)).Returns(new List<Prijava>());

            var result = _prijavaBusiness.GetForKandidat(10);

            Assert.NotNull(result);
            _prijavaRepoMock.Verify(x => x.GetByKandidatId(10), Times.Once);
        }

        [Fact]
        public void GetForPoslodavac_PozivaRepoGetForPoslodavac()
        {
            _prijavaRepoMock.Setup(x => x.GetForPoslodavac(5)).Returns(new List<Prijava>());

            var result = _prijavaBusiness.GetForPoslodavac(5);

            Assert.NotNull(result);
            _prijavaRepoMock.Verify(x => x.GetForPoslodavac(5), Times.Once);
        }

        [Fact]
        public void GetAll_PozivaRepoGetAll()
        {
            _prijavaRepoMock.Setup(x => x.GetAll()).Returns(new List<Prijava>());

            var result = _prijavaBusiness.GetAll();

            Assert.NotNull(result);
            _prijavaRepoMock.Verify(x => x.GetAll(), Times.Once);
        }

        [Fact]
        public void CountForOglas_PozivaRepoCountByOglasId()
        {
            _prijavaRepoMock.Setup(x => x.CountByOglasId(7)).Returns(3);

            var result = _prijavaBusiness.CountForOglas(7);

            Assert.Equal(3, result);
            _prijavaRepoMock.Verify(x => x.CountByOglasId(7), Times.Once);
        }

        [Fact]
        public void HasApplied_KadNePostojiPrijava_VracaFalse()
        {
            _prijavaRepoMock.Setup(x => x.GetByKandidatAndOglas(10, 7)).Returns(new Prijava());

            var result = _prijavaBusiness.HasApplied(10, 7);

            Assert.False(result);
            _prijavaRepoMock.Verify(x => x.GetByKandidatAndOglas(10, 7), Times.Once);
        }

        [Fact]
        public void HasApplied_KadPostojiPrijava_VracaTrue()
        {
            _prijavaRepoMock.Setup(x => x.GetByKandidatAndOglas(10, 7))
                .Returns(new Prijava { IdPrijave = 1, IdKandidata = 10, IdOglasa = 7 });

            var result = _prijavaBusiness.HasApplied(10, 7);

            Assert.True(result);
            _prijavaRepoMock.Verify(x => x.GetByKandidatAndOglas(10, 7), Times.Once);
        }

        #endregion
    }
}