using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class EliminacioniMec : Mec
    {
        public string Faza { get; set; } = "Polufinale";
        public override string TipMeca => $"Plej-of ({Faza})";
    }
}