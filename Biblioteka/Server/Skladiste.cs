using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Zajednicko;

namespace Server
{
    internal static class Skladiste
    {
        private const string FajlKnjige = "knjige.txt";
        private const string FajlClanovi = "clanovi.txt";
        private const string FajlIznajmljivanja = "iznajmljivanja.txt";
        private const string FormatDatuma = "yyyy-MM-dd";

        // Jedan red u fajlu: Id|Naslov|Autor|BrojPrimjeraka
        public static List<Knjiga> UcitajKnjige()
        {
            List<Knjiga> knjige = new List<Knjiga>();
            foreach (string[] d in ProcitajRedove(FajlKnjige, 4))
            {
                knjige.Add(new Knjiga
                {
                    Id = int.Parse(d[0]),
                    Naslov = d[1],
                    Autor = d[2],
                    BrojPrimjeraka = int.Parse(d[3])
                });
            }
            return knjige;
        }

        public static void SacuvajKnjige(List<Knjiga> knjige)
        {
            List<string> redovi = new List<string>();
            foreach (Knjiga k in knjige)
                redovi.Add($"{k.Id}|{k.Naslov}|{k.Autor}|{k.BrojPrimjeraka}");
            File.WriteAllLines(FajlKnjige, redovi);
        }

        // Jedan red u fajlu: Id|KorisnickoIme
        public static List<Clan> UcitajClanove()
        {
            List<Clan> clanovi = new List<Clan>();
            foreach (string[] d in ProcitajRedove(FajlClanovi, 2))
                clanovi.Add(new Clan { Id = int.Parse(d[0]), KorisnickoIme = d[1] });
            return clanovi;
        }

        public static void SacuvajClanove(List<Clan> clanovi)
        {
            List<string> redovi = new List<string>();
            foreach (Clan c in clanovi)
                redovi.Add($"{c.Id}|{c.KorisnickoIme}");
            File.WriteAllLines(FajlClanovi, redovi);
        }

        // Jedan red u fajlu: ClanId|KnjigaId|RokVracanja
        public static List<Iznajmljivanje> UcitajIznajmljivanja()
        {
            List<Iznajmljivanje> iznajmljivanja = new List<Iznajmljivanje>();
            foreach (string[] d in ProcitajRedove(FajlIznajmljivanja, 3))
            {
                iznajmljivanja.Add(new Iznajmljivanje
                {
                    ClanId = int.Parse(d[0]),
                    KnjigaId = int.Parse(d[1]),
                    RokVracanja = DateTime.ParseExact(d[2], FormatDatuma, CultureInfo.InvariantCulture)
                });
            }
            return iznajmljivanja;
        }

        public static void SacuvajIznajmljivanja(List<Iznajmljivanje> iznajmljivanja)
        {
            List<string> redovi = new List<string>();
            foreach (Iznajmljivanje i in iznajmljivanja)
            {
                string rok = i.RokVracanja.ToString(FormatDatuma, CultureInfo.InvariantCulture);
                redovi.Add($"{i.ClanId}|{i.KnjigaId}|{rok}");
            }
            File.WriteAllLines(FajlIznajmljivanja, redovi);
        }

        // Vraca samo redove koji imaju tacan broj podataka
        private static List<string[]> ProcitajRedove(string fajl, int brojPodataka)
        {
            List<string[]> rezultat = new List<string[]>();
            if (!File.Exists(fajl))
                return rezultat;

            foreach (string red in File.ReadAllLines(fajl))
            {
                string[] dijelovi = red.Split('|');
                if (dijelovi.Length == brojPodataka)
                    rezultat.Add(dijelovi);
            }
            return rezultat;
        }
    }
}