# EsportTurnir
RSOK - Projekat - 2026.

# Sistem za upravljanje e-sport turnirima i timovima

Desktop aplikacija razvijena u **C# (.NET 8.0 / Windows Forms)** sa jasno razdvojenom **troslojnom arhitekturom** (`Models`, `Data`, `BusinessLogic`, `UI`) i čuvanjem podataka u JSON formatu.

## Arhitektura projekta

* **Models** — OOP entiteti sa nasleđivanjem i polimorfizmom (`Ucesnik` → `Igrac`; `Mec` → `GrupniMec`, `EliminacioniMec`), `Tim` i `BazaPodataka`.
* **Data** — Repozitorijum sloj (`JsonRepozitorijum`) za trajno čuvanje i učitavanje podataka u fajl `esport_baza.json` pomoću `System.Text.Json`, uz automatsko generisanje testnih podataka pri prvom pokretanju.
* **BusinessLogic** — Poslovna logika (`TurnirService`): validacija unosa, ograničenje od max 5 igrača po timu, jedinstvenost nadimaka, generisanje grupne faze i plej-ofa, validacija rezultata (do 3 dobijene, bez nerešenog), automatsko kreiranje finala, preračunavanje tabele, određivanje MVP igrača i šampiona turnira.
* **UI** — Grafički korisnički interfejs (`Windows Forms`) podeljen u 3 kartice: *Timovi i Igrači*, *Mečevi i Plej-of* i *Tabela i MVP*.

## Glavne funkcionalnosti

* Dodavanje, pretraga po nadimku i brisanje timova i igrača (CRUD)
* Automatsko generisanje mečeva grupne faze (*svako sa svakim*)
* Unos i validacija rezultata (serije do 3 dobijene, zabrana nerešenog rezultata)
* Automatsko rangiranje tabele po broju bodova i razlici rundi
* Generisanje plej-ofa za Top 4 tima i automatsko formiranje finalnog meča
* Automatsko isticanje MVP igrača (najveći KDA) i šampiona turnira

## Pokretanje aplikacije

1. Klonirati repozitorijum ili preuzeti ZIP i raspakovati ga.
2. Otvoriti fajl `esport.slnx` u **Visual Studio** okruženju.
3. Postaviti projekat **UI** kao *Startup Project*.
4. Pokrenuti aplikaciju tasterom **F5**.

## Podela posla u timu

* ** Matija Stojnić SI 32/23:** Struktura rešenja, OOP modeli (`Models`) i sloj podataka (`Data`),Izrada Dokumentacije.
* ** Mihajlo Tomin SI 20/23:** Korisnički interfejs (`UI`), vizuelni dizajn i  (`README.md`).
* ** Viktor Sič SI 7/23:** Poslovna logika, pravila turnira i validacije (`BusinessLogic`).

## Licenca

Projekat je objavljen pod [MIT licencom](LICENSE).
