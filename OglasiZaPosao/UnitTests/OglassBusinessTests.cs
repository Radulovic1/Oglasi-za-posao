using System;
using System.Collections.Generic;
using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;
using Xunit;

namespace UnitTest
{
    public class OglasBusinessTests
    {
        private readonly Mock<IOglasRepository> _oglasRepoMock;
        private readonly Mock<IKorisnikRepository> _korisnikRepoMock;
        private readonly OglasBusiness _oglasBusiness;

        public OglasBusinessTests()
        {
            _oglasRepoMock = new Mock<IOglasRepository>();
            _korisnikRepoMock = new Mock<IKorisnikRepository>();

            _oglasBusiness = new OglasBusiness(
                _oglasRepoMock.Object,
                _korisnikRepoMock.Object
            );
        }

        private void SetupUser(int id = 5, bool suspendovan = false)
        {
            _korisnikRepoMock.Setup(x => x.Get(id))
                .Returns(new Korisnik { IdKorisnika = id, Suspendovan = suspendovan });
        }

        private Oglas ValidOglas()
        {
            return new Oglas
            {
                NazivPozicije = "Dev",
                OpisPosla = "Opis",
                DatumIstekaOglasa = DateTime.Now.AddDays(10),
                Plata = 1000,
                IdKategorijaPosla = 1
            };
        }

        #region AddOglas

        [Fact]
        public void AddOglas_KorisnikNePostoji_BacaUnauthorized_I_NePozivaAdd()
        {
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik());

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.AddOglas(ValidOglas(), 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_KorisnikSuspendovan_BacaUnauthorized_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: true);

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.AddOglas(ValidOglas(), 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_NijePoslodavac_BacaUnauthorized_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: false);

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.AddOglas(ValidOglas(), 5, "Kandidat"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_DatumIstekaNijeUBuducnosti_BacaException_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: false);

            var oglas = ValidOglas();
            oglas.DatumIstekaOglasa = DateTime.Now.AddDays(-1);

            Assert.Throws<Exception>(() =>
                _oglasBusiness.AddOglas(oglas, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_PrazanNaziv_BacaException_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: false);

            var oglas = ValidOglas();
            oglas.NazivPozicije = "   ";

            Assert.Throws<Exception>(() =>
                _oglasBusiness.AddOglas(oglas, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_PrazanOpis_BacaException_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: false);

            var oglas = ValidOglas();
            oglas.OpisPosla = "";

            Assert.Throws<Exception>(() =>
                _oglasBusiness.AddOglas(oglas, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_PlataManjaIliJednakaNuli_BacaException_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: false);

            var oglas = ValidOglas();
            oglas.Plata = 0;

            Assert.Throws<Exception>(() =>
                _oglasBusiness.AddOglas(oglas, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_NijeIzabranaKategorija_BacaException_I_NePozivaAdd()
        {
            SetupUser(5, suspendovan: false);

            var oglas = ValidOglas();
            oglas.IdKategorijaPosla = 0;

            Assert.Throws<Exception>(() =>
                _oglasBusiness.AddOglas(oglas, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Add(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void AddOglas_Poslodavac_Validno_PozivaAdd_I_PodesiStatusIPoslodavca()
        {
            SetupUser(5, suspendovan: false);

            var oglas = ValidOglas();

            _oglasRepoMock.Setup(x => x.Add(It.IsAny<Oglas>())).Returns(true);

            var result = _oglasBusiness.AddOglas(oglas, 5, "Poslodavac");

            Assert.True(result);
            Assert.Equal(5, oglas.IdPoslodavca);
            Assert.Equal("Aktivan", oglas.StatusOglasa);
            _oglasRepoMock.Verify(x => x.Add(oglas), Times.Once);
        }

        #endregion

        #region UpdateOglas

        [Fact]
        public void UpdateOglas_KorisnikNePostoji_BacaUnauthorized_I_NePozivaUpdate()
        {
            _korisnikRepoMock.Setup(x => x.Get(5)).Returns(new Korisnik());

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.UpdateOglas(new Oglas { IdOglasa = 10 }, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Update(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void UpdateOglas_KorisnikSuspendovan_BacaUnauthorized_I_NePozivaUpdate()
        {
            SetupUser(5, suspendovan: true);

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.UpdateOglas(new Oglas { IdOglasa = 10 }, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Update(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void UpdateOglas_OglasNePostoji_BacaException_I_NePozivaUpdate()
        {
            SetupUser(5, suspendovan: false);

            _oglasRepoMock.Setup(x => x.Get(999)).Returns(new Oglas()); // IdOglasa == 0

            Assert.Throws<Exception>(() =>
                _oglasBusiness.UpdateOglas(new Oglas { IdOglasa = 999 }, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Update(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void UpdateOglas_NijeVlasnikIliNijePoslodavac_BacaUnauthorized_I_NePozivaUpdate()
        {
            SetupUser(6, suspendovan: false);

            _oglasRepoMock.Setup(x => x.Get(10)).Returns(new Oglas { IdOglasa = 10, IdPoslodavca = 5 });

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.UpdateOglas(new Oglas { IdOglasa = 10 }, 6, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Update(It.IsAny<Oglas>()), Times.Never);
        }

        [Fact]
        public void UpdateOglas_VlasnikPoslodavac_PozivaUpdate()
        {
            SetupUser(5, suspendovan: false);

            _oglasRepoMock.Setup(x => x.Get(10)).Returns(new Oglas { IdOglasa = 10, IdPoslodavca = 5 });
            _oglasRepoMock.Setup(x => x.Update(It.IsAny<Oglas>())).Returns(true);

            var updated = new Oglas
            {
                IdOglasa = 10,
                NazivPozicije = "Novo",
                OpisPosla = "Novi opis",
                DatumIstekaOglasa = DateTime.Now.AddDays(20),
                Plata = 2000,
                StatusOglasa = "Aktivan",
                IdPoslodavca = 5,
                IdKategorijaPosla = 2
            };

            var result = _oglasBusiness.UpdateOglas(updated, 5, "Poslodavac");

            Assert.True(result);
            _oglasRepoMock.Verify(x => x.Update(updated), Times.Once);
        }

        #endregion

        #region DeleteOglas

        [Fact]
        public void DeleteOglas_OglasNePostoji_BacaException_I_NePozivaDelete()
        {
            _oglasRepoMock.Setup(x => x.Get(999)).Returns(new Oglas()); // IdOglasa == 0

            Assert.Throws<Exception>(() =>
                _oglasBusiness.DeleteOglas(999, 5, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void DeleteOglas_NijeVlasnikINijeAdmin_BacaUnauthorized_I_NePozivaDelete()
        {
            _oglasRepoMock.Setup(x => x.Get(10)).Returns(new Oglas { IdOglasa = 10, IdPoslodavca = 5 });

            Assert.Throws<UnauthorizedAccessException>(() =>
                _oglasBusiness.DeleteOglas(10, 6, "Poslodavac"));

            _oglasRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void DeleteOglas_VlasnikPoslodavac_PozivaDelete()
        {
            _oglasRepoMock.Setup(x => x.Get(10)).Returns(new Oglas { IdOglasa = 10, IdPoslodavca = 5 });
            _oglasRepoMock.Setup(x => x.Delete(10)).Returns(true);

            var result = _oglasBusiness.DeleteOglas(10, 5, "Poslodavac");

            Assert.True(result);
            _oglasRepoMock.Verify(x => x.Delete(10), Times.Once);
        }

        [Fact]
        public void DeleteOglas_Admin_PozivaDelete()
        {
            _oglasRepoMock.Setup(x => x.Get(10)).Returns(new Oglas { IdOglasa = 10, IdPoslodavca = 5 });
            _oglasRepoMock.Setup(x => x.Delete(10)).Returns(true);

            var result = _oglasBusiness.DeleteOglas(10, 999, "Admin");

            Assert.True(result);
            _oglasRepoMock.Verify(x => x.Delete(10), Times.Once);
        }

        #endregion

        #region Get / GetAll

        [Fact]
        public void GetById_PozivaGet_Jednom()
        {
            var expected = new Oglas { IdOglasa = 3, NazivPozicije = "X" };
            _oglasRepoMock.Setup(x => x.Get(3)).Returns(expected);

            var result = _oglasBusiness.GetById(3);

            Assert.Equal(3, result.IdOglasa);
            _oglasRepoMock.Verify(x => x.Get(3), Times.Once);
        }

        [Fact]
        public void GetAll_PozivaGetAll_Jednom()
        {
            _oglasRepoMock.Setup(x => x.GetAll()).Returns(new List<Oglas>());

            var result = _oglasBusiness.GetAll();

            Assert.NotNull(result);
            _oglasRepoMock.Verify(x => x.GetAll(), Times.Once);
        }

        #endregion
    }
}