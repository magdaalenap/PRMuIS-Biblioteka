using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    internal class KnjigaServis
    {
        private readonly List<Knjiga> knjige;
        private readonly List<Iznajmljivanje> iznajmljivanja;

        public KnjigaServis(List<Knjiga> knjige, List<Iznajmljivanje> iznajmljivanja)
        {
            this.knjige = knjige;
            this.iznajmljivanja = iznajmljivanja;
        }

        // Ako ista knjiga vec postoji, samo joj povecava broj primjeraka.
        // Vraca false ako podaci nisu ispravni.
        public bool Dodaj(string naslov, string autor, int brojPrimjeraka)
        {
            if (!IspravanTekst(naslov) || !IspravanTekst(autor) || brojPrimjeraka <= 0)
                return false;

            naslov = naslov.Trim();
            autor = autor.Trim();

            foreach (Knjiga k in knjige)
            {
                if (IstiTekst(k.Naslov, naslov) && IstiTekst(k.Autor, autor))
                {
                    k.BrojPrimjeraka += brojPrimjeraka;
                    return true;
                }
            }

            knjige.Add(new Knjiga
            {
                Id = SljedeciId(),
                Naslov = naslov,
                Autor = autor,
                BrojPrimjeraka = brojPrimjeraka
            });
            return true;
        }

        // Knjige koje imaju bar jedan slobodan primjerak
        public List<Knjiga> Dostupne()
        {
            List<Knjiga> rezultat = new List<Knjiga>();
            foreach (Knjiga k in knjige)
            {
                if (k.BrojPrimjeraka > 0)
                    rezultat.Add(k);
            }
            return rezultat;
        }

        // Sve knjige sa tim naslovom (moze ih biti vise, od razlicitih autora)
        public List<Knjiga> NadjiPoNaslovu(string naslov)
        {
            List<Knjiga> rezultat = new List<Knjiga>();
            if (naslov == null)
                return rezultat;

            foreach (Knjiga k in knjige)
            {
                if (IstiTekst(k.Naslov, naslov.Trim()))
                    rezultat.Add(k);
            }
            return rezultat;
        }

        // Uspijeva samo ako je bas taj clan iznajmio tu knjigu
        public bool Vrati(int clanId, int knjigaId)
        {
            Iznajmljivanje iznajmljivanje = iznajmljivanja.Find(i => i.ClanId == clanId && i.KnjigaId == knjigaId);
            Knjiga knjiga = knjige.Find(k => k.Id == knjigaId);

            if (iznajmljivanje == null || knjiga == null)
                return false;

            iznajmljivanja.Remove(iznajmljivanje);
            knjiga.BrojPrimjeraka++;
            return true;
        }

        private int SljedeciId()
        {
            int najveci = 0;
            foreach (Knjiga k in knjige)
            {
                if (k.Id > najveci)
                    najveci = k.Id;
            }
            return najveci + 1;
        }

        // Znak | se koristi u fajlovima, pa ne smije biti u tekstu
        private static bool IspravanTekst(string tekst)
        {
            return !string.IsNullOrWhiteSpace(tekst) && !tekst.Contains("|");
        }

        private static bool IstiTekst(string a, string b)
        {
            return a.Equals(b, StringComparison.OrdinalIgnoreCase);
        }
    }
}