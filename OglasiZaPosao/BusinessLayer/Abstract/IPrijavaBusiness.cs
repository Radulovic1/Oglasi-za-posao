using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IPrijavaBusiness
    {
        void Apply(int oglasId, int currentUserId, string currentUserRole, bool currentUserSuspended);
        void Withdraw(int prijavaId, int currentUserId, string currentUserRole);
        void UpdateStatus(int prijavaId, string status, string komentar, int currentUserId, string currentUserRole);
        List<Prijava> GetForKandidat(int kandidatId);
        List<Prijava> GetForPoslodavac(int poslodavacId);
        List<Prijava> GetAll(); // admin
        int CountForOglas(int oglasId);
        bool HasApplied(int kandidatId, int oglasId);
    }
}