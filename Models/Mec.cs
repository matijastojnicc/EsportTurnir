using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json.Serialization;


namespace Models
{
    [JsonDerivedType(typeof(GrupniMec), typeDiscriminator: "grupni")]
    [JsonDerivedType(typeof(EliminacioniMec), typeDiscriminator: "eliminacioni")]
    public abstract class Mec
    {
        public int Id { get; set; }
        public string TimA { get; set; } = "";
        public string TimB { get; set; } = "";
        public int RezultatA { get; set; }
        public int RezultatB { get; set; }
        public bool Odigran { get; set; } = false;

        public string Pobednik => !Odigran ? "-" : (RezultatA > RezultatB ? TimA : TimB);
        public abstract string TipMeca { get; }
    }
}