using System;
using System.Collections.Generic;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IOglasBusiness
    {
        List<Oglas> GetOglasi();
        List<Oglas> GetAktivniOglasi();
        Oglas GetOglas(int id);

        // Samo Poslodavac ili Admin
        void AddOglas(Oglas oglas);

        // Samo vlasnik oglasa (Poslodavac) ili Admin
        void UpdateOglas(Oglas oglas);
        void DeleteOglas(int id);

        // Brza pretraga/filteri
        List<Oglas> Search(
            string? keyword = null,
            int? kategorijaId = null,
            decimal? minPlata = null,
            decimal? maxPlata = null,
            bool onlyActiveAndNotExpired = true);

        // Samo vlasnik oglasa (Poslodavac) ili Admin
        void ChangeStatus(int oglasId, string statusOglasa);
    }
}
