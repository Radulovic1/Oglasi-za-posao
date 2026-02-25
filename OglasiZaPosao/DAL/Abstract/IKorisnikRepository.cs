using Core.Interface;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abstract
{
    public interface IKorisnikRepository : IRepository<Korisnik>
    {
        Korisnik GetByEmail(string email);
        Korisnik GetByNazivKorisnika(string nazivKorisnika);
        Korisnik GetByRefreshToken(string refreshToken);
    }
}
