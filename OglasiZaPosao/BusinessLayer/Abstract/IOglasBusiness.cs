using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IOglasBusiness
    {
        bool AddOglas(Oglas oglas, int currentUserId, string currentUserRole);

        bool UpdateOglas(Oglas oglas, int currentUserId, string currentUserRole);

        bool DeleteOglas(int id, int currentUserId, string currentUserRole);

        Oglas GetById(int id);

        List<Oglas> GetAll();
    }
}