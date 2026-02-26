using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Security.Claims;
using Xunit;

namespace UnitTest
{
    public class KategorijaBusinessTests
    {
        private readonly Mock<IKategorijaRepository> _kategorijaRepoMock;

        public KategorijaBusinessTests()
        {
            _kategorijaRepoMock = new Mock<IKategorijaRepository>();
        }

        // Napravi business sa HttpContext korisnikom (Admin ili ne)
        private KategorijaBusiness CreateSut(bool isAuthenticated, string? role)
        {
            var claims = new List<Claim>();
            if (!string.IsNullOrWhiteSpace(role))
                claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = isAuthenticated
                ? new ClaimsIdentity(claims, "TestAuth")
                : new ClaimsIdentity(claims); // not authenticated => IsAuthenticated false

            var user = new ClaimsPrincipal(identity);

            var http = new HttpContextAccessor
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            return new KategorijaBusiness(_kategorijaRepoMock.Object, http);
        }

        #region GetKategorije Tests

        [Fact]
        public void GetKategorije_PozivaRepositoryGetAll_Jednom()
        {
        
            var sut = CreateSut(false, null);

            var lista = new List<Kategorija>
            {
                new Kategorija { IdKategorije = 1, NazivKategorije = "IT" },
                new Kategorija { IdKategorije = 2, NazivKategorije = "Gradjevina" }
            };

            _kategorijaRepoMock.Setup(x => x.GetAll()).Returns(lista);

          
            var result = sut.GetKategorije();

   
            Assert.Equal(2, result.Count);
            _kategorijaRepoMock.Verify(x => x.GetAll(), Times.Once);
        }

        [Fact]
        public void GetKategorije_KadNemaNista_VracaPraznuListu()
        {
            var sut = CreateSut(false, null);

            _kategorijaRepoMock.Setup(x => x.GetAll()).Returns(new List<Kategorija>());

        
            var result = sut.GetKategorije();

       
            Assert.NotNull(result);
            Assert.Empty(result);
            _kategorijaRepoMock.Verify(x => x.GetAll(), Times.Once);
        }

        #endregion

        #region AddKategorija Tests

        [Fact]
        public void AddKategorija_Admin_Uspesno_PozivaAdd()
        {
         
            var sut = CreateSut(true, "Admin");

            var kategorija = new Kategorija { NazivKategorije = "Test" };

          
            sut.AddKategorija(kategorija);

        
            _kategorijaRepoMock.Verify(x => x.Add(kategorija), Times.Once);
        }

        [Fact]
        public void AddKategorija_NijeAdmin_BacaUnauthorized_I_NePozivaAdd()
        {
         
            var sut = CreateSut(true, "Kandidat");

            var kategorija = new Kategorija { NazivKategorije = "Test" };

    
            Assert.Throws<UnauthorizedAccessException>(() => sut.AddKategorija(kategorija));

            _kategorijaRepoMock.Verify(x => x.Add(It.IsAny<Kategorija>()), Times.Never);
        }

        [Fact]
        public void AddKategorija_NijeUlogovan_BacaUnauthorized_I_NePozivaAdd()
        {
    
            var sut = CreateSut(false, "Admin"); // role claim moze da postoji ali nije authenticated

            var kategorija = new Kategorija { NazivKategorije = "Test" };

 
            Assert.Throws<UnauthorizedAccessException>(() => sut.AddKategorija(kategorija));

            _kategorijaRepoMock.Verify(x => x.Add(It.IsAny<Kategorija>()), Times.Never);
        }

        #endregion

        #region DeleteKategorija Tests

        [Fact]
        public void DeleteKategorija_Admin_PozivaDelete()
        {
    
            var sut = CreateSut(true, "Admin");

            sut.DeleteKategorija(5);
            _kategorijaRepoMock.Verify(x => x.Delete(5), Times.Once);
        }

        [Fact]
        public void DeleteKategorija_NijeAdmin_BacaUnauthorized_I_NePozivaDelete()
        {

            var sut = CreateSut(true, "Poslodavac");

            Assert.Throws<UnauthorizedAccessException>(() => sut.DeleteKategorija(5));

            _kategorijaRepoMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region UpdateKategorija Tests

        [Fact]
        public void UpdateKategorija_Admin_PozivaUpdate()
        {

            var sut = CreateSut(true, "Admin");

            var kategorija = new Kategorija { IdKategorije = 2, NazivKategorije = "Novo" };

            sut.UpdateKategorija(kategorija);

            _kategorijaRepoMock.Verify(x => x.Update(kategorija), Times.Once);
        }

        [Fact]
        public void UpdateKategorija_NijeAdmin_BacaUnauthorized_I_NePozivaUpdate()
        {

            var sut = CreateSut(true, "Kandidat");

            var kategorija = new Kategorija { IdKategorije = 2, NazivKategorije = "Novo" };

            Assert.Throws<UnauthorizedAccessException>(() => sut.UpdateKategorija(kategorija));

            _kategorijaRepoMock.Verify(x => x.Update(It.IsAny<Kategorija>()), Times.Never);
        }

        #endregion
    }
}