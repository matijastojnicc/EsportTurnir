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

        public string ObrisiTim(string nazivTima)
        {
            if (string.IsNullOrWhiteSpace(nazivTima)) return "Nije izabran nijedan tim.";

            var tim = _baza.Timovi.FirstOrDefault(t => t.Naziv == nazivTima);
            if (tim == null) return "Izabrani tim ne postoji.";

            _baza.Timovi.Remove(tim);
            _baza.Mecevi.RemoveAll(m => m.TimA == nazivTima || m.TimB == nazivTima);
            PreracunajTabelu();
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

        public string ObrisiIgraca(string nadimak)
        {
            if (string.IsNullOrWhiteSpace(nadimak)) return "Nije izabran nijedan igrač.";

            foreach (var tim in _baza.Timovi)
            {
                var igrac = tim.Igraci.FirstOrDefault(i => i.Nadimak.Equals(nadimak, StringComparison.OrdinalIgnoreCase));
                if (igrac != null)
                {
                    tim.Igraci.Remove(igrac);
                    _repo.Sacuvaj(_baza);
                    return "OK";
                }
            }

            return "Igrač nije pronađen.";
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

            if (rezA == rezB)
                return "Meč ne može biti nerešen! Jedna ekipa mora imati više pobeda.";

            if (rezA > 3 || rezB > 3)
                return "Igra se do 3 dobijene — rezultat ne može biti veći od 3.";

            if (rezA != 3 && rezB != 3)
                return "Meč nije završen — pobednik mora imati tačno 3 dobijene (npr. 3:0, 3:1 ili 3:2).";

            mec.RezultatA = rezA;
            mec.RezultatB = rezB;
            mec.Odigran = true;

            PreracunajTabelu();
            ProveriIGenerisiFinale();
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

            foreach (var m in _baza.Mecevi.Where(x => x.Odigran))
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

        public string GenerisiPlejof()
        {
            if (_baza.Timovi.Count < 4) return "Potrebna su najmanje 4 tima za plej-of.";

            _baza.Mecevi.RemoveAll(m => m is EliminacioniMec);
            PreracunajTabelu();

            var top4 = VratiSortiranuTabelu().Take(4).ToList();
            int nextId = _baza.Mecevi.Any() ? _baza.Mecevi.Max(m => m.Id) + 1 : 1;

            _baza.Mecevi.Add(new EliminacioniMec { Id = nextId++, TimA = top4[0].Naziv, TimB = top4[3].Naziv, Faza = "Polufinale 1" });
            _baza.Mecevi.Add(new EliminacioniMec { Id = nextId++, TimA = top4[1].Naziv, TimB = top4[2].Naziv, Faza = "Polufinale 2" });

            _repo.Sacuvaj(_baza);
            return "OK";
        }

        private void ProveriIGenerisiFinale()
        {
            var pf1 = _baza.Mecevi.OfType<EliminacioniMec>().FirstOrDefault(m => m.Faza == "Polufinale 1");
            var pf2 = _baza.Mecevi.OfType<EliminacioniMec>().FirstOrDefault(m => m.Faza == "Polufinale 2");
            bool vecPostojiFinale = _baza.Mecevi.OfType<EliminacioniMec>().Any(m => m.Faza == "Finale");

            if (pf1 != null && pf2 != null && pf1.Odigran && pf2.Odigran && !vecPostojiFinale)
            {
                int nextId = _baza.Mecevi.Max(m => m.Id) + 1;
                _baza.Mecevi.Add(new EliminacioniMec
                {
                    Id = nextId,
                    TimA = pf1.Pobednik,
                    TimB = pf2.Pobednik,
                    Faza = "Finale"
                });
            }
        }

        public Igrac? VratiMVP() => _baza.Timovi.SelectMany(t => t.Igraci).OrderByDescending(i => i.KDA).FirstOrDefault();

        public string? VratiSampiona()
        {
            var finale = _baza.Mecevi.OfType<EliminacioniMec>()
                .FirstOrDefault(m => m.Faza == "Finale" && m.Odigran);
            return finale?.Pobednik;
        }
    }
}
