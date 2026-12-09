using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using Models;

namespace BusinessLogic
{
    public class TurnirService
    {
        private readonly JsonRepozitorijum _repo = new();
        private BazaPodataka _baza;

        public TurnirService()
        {
            _baza = _repo.Ucitaj();
        }

        public List<Tim> VratiTimove() => _baza.Timovi;
        public List<Mec> VratiMeceve() => _baza.Mecevi;

        public string DodajTim(string naziv)
        {
            if (string.IsNullOrWhiteSpace(naziv)) return "Naziv tima ne sme biti prazan.";
            if (_baza.Timovi.Any(t => t.Naziv.Equals(naziv.Trim(), StringComparison.OrdinalIgnoreCase)))
                return "Tim sa tim nazivom već postoji.";

            _baza.Timovi.Add(new Tim { Naziv = naziv.Trim() });
            _repo.Sacuvaj(_baza);
            return "OK";
        }

        public string DodajIgraca(string nazivTima, string ime, string prezime, string nadimak, string uloga, double kda)
        {
            if (string.IsNullOrWhiteSpace(ime) || string.IsNullOrWhiteSpace(nadimak))
                return "Ime i nadimak igrača su obavezni.";

            var tim = _baza.Timovi.FirstOrDefault(t => t.Naziv == nazivTima);
            if (tim == null) return "Izabrani tim ne postoji.";
            if (tim.Igraci.Count >= 5) return "Tim već ima maksimalnih 5 igrača!";

            bool zauzetNadimak = _baza.Timovi.SelectMany(t => t.Igraci)
                .Any(i => i.Nadimak.Equals(nadimak.Trim(), StringComparison.OrdinalIgnoreCase));
            if (zauzetNadimak) return "Igrač sa tim nadimkom već postoji u drugom timu!";

            tim.Igraci.Add(new Igrac
            {
                Ime = ime.Trim(),
                Prezime = prezime.Trim(),
                Nadimak = nadimak.Trim(),
                Uloga = string.IsNullOrWhiteSpace(uloga) ? "Rifler" : uloga.Trim(),
                KDA = kda,
                NazivTima = nazivTima
            });
            _repo.Sacuvaj(_baza);
            return "OK";
        }

        public List<Igrac> PretraziIgrace(string pojam)
        {
            var sviIgraci = _baza.Timovi.SelectMany(t => t.Igraci);
            if (string.IsNullOrWhiteSpace(pojam)) return sviIgraci.ToList();

            return sviIgraci
                .Where(i => i.Nadimak.Contains(pojam.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
