using System.Collections.Generic;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IKorisnikBusiness
    {
        List<Korisnik> GetKorisnici();
        Korisnik GetKorisnik(int id);

        // Samo korisnik sam ili Admin
        void UpdateOpis(int korisnikId, string? opis);

        // Samo korisnik sam ako je Kandidat ili Admin
        void UpdateVestine(int korisnikId, string? vestineCsv);
    }
}
