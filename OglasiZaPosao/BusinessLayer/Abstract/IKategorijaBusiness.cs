using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IKategorijaBusiness
    {
        List<Kategorija> GetKategorije();

        void AddKategorija(Kategorija kategorija);

        void DeleteKategorija(int id);

        void UpdateKategorija(Kategorija kategorija);
    }
}