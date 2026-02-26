using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IKorisnikBusiness
    {
        List<Korisnik> GetKorisnici();
        Korisnik GetCurrentUser();
        void SuspendKorisnik(int id);
        void UnsuspendKorisnik(int id);
        bool IsCurrentUser(int id);
        bool IsAdmin();
        Korisnik GetById(int id);
        void DeleteKorisnik(int id);
        void UpdateKorisnik(Korisnik updated, string? newPassword);
    }
}