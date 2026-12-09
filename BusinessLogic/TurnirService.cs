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

        public string GenerisiGrupnuFazu()
        {
            if (_baza.Timovi.Count < 2) return "Potrebna su bar 2 tima.";

            _baza.Mecevi.Clear();
            int id = 1;
            for (int i = 0; i < _baza.Timovi.Count; i++)
            {
                for (int j = i + 1; j < _baza.Timovi.Count; j++)
                {
                    _baza.Mecevi.Add(new GrupniMec
                    {
                        Id = id++,
                        TimA = _baza.Timovi[i].Naziv,
                        TimB = _baza.Timovi[j].Naziv,
                        Kolo = 1
                    });
                }
            }
            PreracunajTabelu();
            _repo.Sacuvaj(_baza);
            return "OK";
        }

        public string UnesiRezultat(int mecId, int rezA, int rezB)
        {
            var mec = _baza.Mecevi.FirstOrDefault(m => m.Id == mecId);
            if (mec == null) return "Meč nije pronađen.";

            if (rezA < 0 || rezB < 0)
                return "Rezultat ne može biti negativan.";

            mec.RezultatA = rezA;
            mec.RezultatB = rezB;
            mec.Odigran = true;

            PreracunajTabelu();
            _repo.Sacuvaj(_baza);
            return "OK";
        }

        public List<Tim> VratiSortiranuTabelu()
        {
            return _baza.Timovi
                .OrderByDescending(t => t.Bodovi)
                .ThenByDescending(t => t.RazlikaRundi)
                .ToList();
        }

        private void PreracunajTabelu()
        {
            foreach (var t in _baza.Timovi)
            {
                t.Bodovi = 0;
                t.Pobede = 0;
                t.Porazi = 0;
                t.RazlikaRundi = 0;
            }

            foreach (var m in _baza.Mecevi.OfType<GrupniMec>().Where(x => x.Odigran))
            {
                var timA = _baza.Timovi.FirstOrDefault(t => t.Naziv == m.TimA);
                var timB = _baza.Timovi.FirstOrDefault(t => t.Naziv == m.TimB);
                if (timA == null || timB == null) continue;

                timA.RazlikaRundi += (m.RezultatA - m.RezultatB);
                timB.RazlikaRundi += (m.RezultatB - m.RezultatA);

                if (m.RezultatA > m.RezultatB)
                {
                    timA.Bodovi += 3;
                    timA.Pobede++;
                    timB.Porazi++;
                }
                else
                {
                    timB.Bodovi += 3;
                    timB.Pobede++;
                    timA.Porazi++;
                }
            }
        }
    }
}
