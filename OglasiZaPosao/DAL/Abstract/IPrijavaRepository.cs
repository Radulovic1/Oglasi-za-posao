using Entities;
using Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abstract
{
    public interface IPrijavaRepository : IRepository<Prijava>
    {
        Prijava GetByKandidatAndOglas(int kandidatId, int oglasId);
        List<Prijava> GetByKandidatId(int kandidatId);
        List<Prijava> GetByOglasId(int oglasId);
        List<Prijava> GetForPoslodavac(int poslodavacId);

        int CountByOglasId(int oglasId);
    }
}
