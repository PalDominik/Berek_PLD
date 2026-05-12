using System;
using System.Collections.Generic;
using System.Text;

namespace Berek_PLD
{
    internal class Munkas
    {

        public string Nev { get; set; }
        public string Neme { get; set; }
        public string Reszleg { get; set; }
        public int Belepes { get; set; }
        public int Ber { get; set; }
        public Munkas(string nev, string neme, string reszleg, int belepes, int ber)
        {
            Nev = nev;
            Neme = neme;
            Reszleg = reszleg;
            Belepes = belepes;
            Ber = ber;
        }
    }
}
