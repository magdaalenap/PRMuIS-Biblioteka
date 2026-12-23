using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    internal class IznajmljivanjeServis
    {
        private const int BrojDana = 14;

        private readonly List<Knjiga> knjige;
        private readonly List<Iznajmljivanje> iznajmljivanja;

        public IznajmljivanjeServis(List<Knjiga> knjige, List<Iznajmljivanje> iznajmljivanja)
        {
            this.knjige = knjige;
            this.iznajmljivanja = iznajmljivanja;
        }

        // Vraca novo iznajmljivanje sa rokom, ili null ako knjiga ne moze da se izda.
        // Clan ne moze imati dva primjerka iste knjige.
        public Iznajmljivanje Iznajmi(int clanId, int knjigaId)
        {
            Knjiga knjiga = knjige.Find(k => k.Id == knjigaId);
            if (knjiga == null || knjiga.BrojPrimjeraka <= 0)
                return null;

            bool vecIma = iznajmljivanja.Exists(i => i.ClanId == clanId && i.KnjigaId == knjigaId);
            if (vecIma)
                return null;

            Iznajmljivanje novo = new Iznajmljivanje
            {
                ClanId = clanId,
                KnjigaId = knjigaId,
                RokVracanja = DateTime.Today.AddDays(BrojDana)
            };

            knjiga.BrojPrimjeraka--;
            iznajmljivanja.Add(novo);
            return novo;
        }

        // Sva iznajmljivanja kojima je rok prosao (za provjeru pri pokretanju servera)
        public List<Iznajmljivanje> Istekla()
        {
            return iznajmljivanja.FindAll(i => i.RokVracanja < DateTime.Today);
        }

        // Tekst opomene za jednog clana, ili prazan tekst ako nema kasnjenja
        public string Opomena(int clanId)
        {
            string tekst = "";
            foreach (Iznajmljivanje i in Istekla())
            {
                if (i.ClanId != clanId)
                    continue;

                Knjiga knjiga = knjige.Find(k => k.Id == i.KnjigaId);
                string naslov = knjiga != null ? knjiga.Naslov : "Knjiga " + i.KnjigaId;
                tekst += $"Rok za knjigu \"{naslov}\" je istekao {i.RokVracanja:dd.MM.yyyy}.\n";
            }
            return tekst;
        }
    }
}