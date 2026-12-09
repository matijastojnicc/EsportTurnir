using System.IO;
using System.Text.Json;
using Models;

namespace Data
{
    public class JsonRepozitorijum
    {
        private readonly string _putanja = "esport_baza.json";
        private readonly JsonSerializerOptions _opcije = new() { WriteIndented = true };

        public BazaPodataka Ucitaj()
        {
            if (!File.Exists(_putanja))
            {
                var pocetnaBaza = KreirajTestnePodatke();
                Sacuvaj(pocetnaBaza);
                return pocetnaBaza;
            }

            string json = File.ReadAllText(_putanja);
            return JsonSerializer.Deserialize<BazaPodataka>(json, _opcije) ?? new BazaPodataka();
        }

        public void Sacuvaj(BazaPodataka baza)
        {
            string json = JsonSerializer.Serialize(baza, _opcije);
            File.WriteAllText(_putanja, json);
        }

        private BazaPodataka KreirajTestnePodatke()
        {
            var baza = new BazaPodataka();
            baza.Timovi.AddRange(new[]
            {
                new Tim
                {
                    Naziv = "Team Phoenix",
                    Igraci = { new Igrac { Ime = "Marko", Prezime = "Marković", Nadimak = "Maki", Uloga = "AWP", KDA = 1.35, NazivTima = "Team Phoenix" } }
                },
                new Tim
                {
                    Naziv = "Cyber Wolves",
                    Igraci = { new Igrac { Ime = "Luka", Prezime = "Lukić", Nadimak = "Wolfy", Uloga = "IGL", KDA = 1.15, NazivTima = "Cyber Wolves" } }
                },
                new Tim
                {
                    Naziv = "Neon Titans",
                    Igraci = { new Igrac { Ime = "Nikola", Prezime = "Nikolić", Nadimak = "Nixa", Uloga = "Rifler", KDA = 1.42, NazivTima = "Neon Titans" } }
                },
                new Tim
                {
                    Naziv = "Shadow Kings",
                    Igraci = { new Igrac { Ime = "Stefan", Prezime = "Stefanović", Nadimak = "Stefa", Uloga = "Support", KDA = 1.05, NazivTima = "Shadow Kings" } }
                }
            });
            return baza;
        }
    }
}