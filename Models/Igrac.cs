using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Igrac : Ucesnik
    {
        public string Uloga { get; set; } = "Rifler";
        public double KDA { get; set; } = 1.0;
        public string NazivTima { get; set; } = "";

        public override string PrikaziInfo() => $"[Igrač] {Nadimak} - {Uloga} (KDA: {KDA:F2})";
    }
}