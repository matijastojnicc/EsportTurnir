using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class GrupniMec : Mec
    {
        public int Kolo { get; set; } = 1;
        public override string TipMeca => $"Grupna faza (Kolo {Kolo})";
    }
}