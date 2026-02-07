<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Prijava
    {
        public int IdPrijave { get; set; }
        public DateTime DatumPrijave { get; set; }
        public string? StatusPrijave { get; set; }
        public string? KomentarNaPrijavi { get; set; }
        public int IdKandidata { get; set; }
        public int IdOglasa { get; set; }
    }
}
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    internal class Prijava
    {
        public int IdPrijave { get; set; }
        public DateTime DatumPrijave { get; set; }
        public string? StatusPrijave { get; set; }
        public string? KomentarNaPrijavi { get; set; }
        public int IdKandidata { get; set; }
        public int IdOglasa { get; set; }
    }
}
>>>>>>> 9869c77bd80c272623a7b08ffa5c0af6860b09d4
