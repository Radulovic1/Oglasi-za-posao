using System;
using System.Collections.Generic;
using System.Security.Claims;
using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.Impl
{
    // Business sloj za rad sa Kategorijama.
    // Ovde je "pravilo sistema": samo Admin sme da dodaje/menja/brise kategorije.
    public class KategorijaBusiness : IKategorijaBusiness
    {
        // Repository za pristup bazi (CRUD nad tabelom Kategorija)
        private readonly IKategorijaRepository _kategorijaRepository;

        // Omogucava citanje trenutnog ulogovanog korisnika iz HTTP konteksta (claims/roles)
        private readonly IHttpContextAccessor _httpContextAccessor;

        // DI (dependency injection): ubacujemo repository i http context accessor
        public KategorijaBusiness(
            IKategorijaRepository kategorijaRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _kategorijaRepository = kategorijaRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        // Pomocna metoda: proverava da li je trenutni korisnik ulogovan i da li ima rolu "Admin".
        // Ovo je centralna kontrola autorizacije za ovu klasu.
        private bool IsAdmin()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            // Ako nema HttpContext-a (npr. van web zahteva), nema ni korisnika
            if (user == null)
                return false;

            // Ako korisnik nije autentifikovan, nije admin
            if (!user.Identity!.IsAuthenticated)
                return false;

            // Provera role iz tokena/claims
            return user.IsInRole("Admin");
        }

        // Vraca sve kategorije (ovde nema ogranicenja - svi mogu da vide listu)
        public List<Kategorija> GetKategorije()
        {
            return _kategorijaRepository.GetAll();
        }

        // Dodaje novu kategoriju - dozvoljeno samo Adminu
        public void AddKategorija(Kategorija kategorija)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može dodavati kategorije.");

            _kategorijaRepository.Add(kategorija);
        }

        // Brise kategoriju po id - dozvoljeno samo Adminu
        public void DeleteKategorija(int id)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može brisati kategorije.");

            _kategorijaRepository.Delete(id);
        }

        // Menja postojecu kategoriju - dozvoljeno samo Adminu
        public void UpdateKategorija(Kategorija kategorija)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može mijenjati kategorije.");

            _kategorijaRepository.Update(kategorija);
        }
    }
}