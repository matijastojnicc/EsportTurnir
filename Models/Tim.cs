using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Tim
    {
        public string Naziv { get; set; } = "";
        public List<Igrac> Igraci { get; set; } = new();
        public int Bodovi { get; set; } = 0;
        public int Pobede { get; set; } = 0;
        public int Porazi { get; set; } = 0;
        public int RazlikaRundi { get; set; } = 0;
    }
}