using System.Collections.Generic;

namespace Models
{
    public class BazaPodataka
    {
        public List<Tim> Timovi { get; set; } = new();
        public List<Mec> Mecevi { get; set; } = new();
    }
}