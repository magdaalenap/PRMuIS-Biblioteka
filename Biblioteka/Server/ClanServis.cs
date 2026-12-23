using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    internal class ClanServis
    {
        public List<Clan> Clanovi { get; private set; }

        public ClanServis(List<Clan> clanovi)
        {
            Clanovi = clanovi;
        }

        // Postojeci clan dobija svoj stari Id, a novi se dodaje u listu.
        // Vraca null ako ime nije ispravno.
        public Clan Prijavi(string korisnickoIme)
        {
            if (string.IsNullOrWhiteSpace(korisnickoIme) || korisnickoIme.Contains("|"))
                return null;

            korisnickoIme = korisnickoIme.Trim();

            foreach (Clan c in Clanovi)
            {
                if (c.KorisnickoIme.Equals(korisnickoIme, StringComparison.OrdinalIgnoreCase))
                    return c;
            }

            Clan novi = new Clan { Id = SljedeciId(), KorisnickoIme = korisnickoIme };
            Clanovi.Add(novi);
            return novi;
        }

        private int SljedeciId()
        {
            int najveci = 0;
            foreach (Clan c in Clanovi)
            {
                if (c.Id > najveci)
                    najveci = c.Id;
            }
            return najveci + 1;
        }
    }
}