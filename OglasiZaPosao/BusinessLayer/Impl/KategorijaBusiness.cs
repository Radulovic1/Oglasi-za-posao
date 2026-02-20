using System;
using System.Collections.Generic;
using System.Security.Claims;
using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;
using Microsoft.AspNetCore.Http;

namespace BusinessLayer.Impl
{
    public class KategorijaBusiness : IKategorijaBusiness
    {
        private readonly IKategorijaRepository _kategorijaRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public KategorijaBusiness(
            IKategorijaRepository kategorijaRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _kategorijaRepository = kategorijaRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        private bool IsAdmin()
        {
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null)
                return false;

            if (!user.Identity!.IsAuthenticated)
                return false;

            return user.IsInRole("Admin");
        }

        public List<Kategorija> GetKategorije()
        {
            return _kategorijaRepository.GetAll();
        }

        public void AddKategorija(Kategorija kategorija)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može dodavati kategorije.");

            _kategorijaRepository.Add(kategorija);
        }

        public void DeleteKategorija(int id)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može brisati kategorije.");

            _kategorijaRepository.Delete(id);
        }

        public void UpdateKategorija(Kategorija kategorija)
        {
            if (!IsAdmin())
                throw new UnauthorizedAccessException("Samo admin može mijenjati kategorije.");

            _kategorijaRepository.Update(kategorija);
        }
    }
}