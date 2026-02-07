<<<<<<< HEAD
﻿using Core.Interface;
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
    }
}
=======
﻿using Core.Interface;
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
    }
}
>>>>>>> 9869c77bd80c272623a7b08ffa5c0af6860b09d4
