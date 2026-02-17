using System.Collections.Generic;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IPrijavaBusiness
    {
        List<Prijava> GetPrijave();
        Prijava GetPrijava(int id);

        // Kandidat kreira prijavu na oglas (sprečiti duplikat)
        void Apply(int oglasId, string? komentar = null);

        // Poslodavac vidi prijave samo za svoje oglase (Admin može sve)
        List<Prijava> GetPrijaveZaOglas(int oglasId);

        // Poslodavac (vlasnik oglasa) menja status (Admin može sve)
        void UpdateStatus(int prijavaId, string noviStatus);

        // Kandidat može povući prijavu (ovde brisanje)
        void Withdraw(int prijavaId);
    }
}
