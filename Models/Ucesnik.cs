using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public abstract class Ucesnik
    {
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Nadimak { get; set; } = "";

        public virtual string PrikaziInfo() => $"{Nadimak} ({Ime} {Prezime})";
    }
}