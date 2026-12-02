using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PnPvsBOMfrm
{
    class Komponenta
    {
        private String ident;
        private String pozicija;

        public Komponenta(string i, string p)
        {
            this.ident = i;
            this.pozicija = p;
        }

        public string Ident { get => ident; set => ident = value; }
        public string Pozicija { get => pozicija; set => pozicija = value; }
    }
}
