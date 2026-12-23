using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    internal class TcpServer
    {
        private readonly Socket pristupna;

        // Za svakog klijenta: bajtovi koji jos nisu obradjeni i Id prijavljenog clana
        private readonly Dictionary<Socket, List<byte>> baferi = new Dictionary<Socket, List<byte>>();
        private readonly Dictionary<Socket, int> prijavljeni = new Dictionary<Socket, int>();

        private readonly List<Knjiga> knjige;
        private readonly List<Iznajmljivanje> iznajmljivanja;
        private readonly ClanServis clanServis;
        private readonly KnjigaServis knjigaServis;
        private readonly IznajmljivanjeServis iznajmljivanjeServis;

        public TcpServer(int port, List<Knjiga> knjige, List<Clan> clanovi, List<Iznajmljivanje> iznajmljivanja)
        {
            this.knjige = knjige;
            this.iznajmljivanja = iznajmljivanja;
            clanServis = new ClanServis(clanovi);
            knjigaServis = new KnjigaServis(knjige, iznajmljivanja);
            iznajmljivanjeServis = new IznajmljivanjeServis(knjige, iznajmljivanja);

            pristupna = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            pristupna.Bind(new IPEndPoint(IPAddress.Any, port));
            pristupna.Listen(10);
            pristupna.Blocking = false;
        }

        // Sve uticnice koje Select treba da prati
        public List<Socket> Uticnice()
        {
            List<Socket> sve = new List<Socket> { pristupna };
            sve.AddRange(baferi.Keys);
            return sve;
        }

        // Poziva se kad Select javi da je uticnica spremna za citanje
        public void Obradi(Socket uticnica)
        {
            if (uticnica == pristupna)
                PrihvatiKlijenta();
            else
                PrimiPodatke(uticnica);
        }

        public void Zatvori()
        {
            foreach (Socket klijent in new List<Socket>(baferi.Keys))
                Ukloni(klijent);
            pristupna.Close();
        }

        private void PrihvatiKlijenta()
        {
            try
            {
                Socket klijent = pristupna.Accept();
                klijent.Blocking = false;
                baferi.Add(klijent, new List<byte>());
                Console.WriteLine("[TCP] Povezan klijent " + klijent.RemoteEndPoint);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("[TCP] Greska pri povezivanju: " + ex.SocketErrorCode);
            }
        }

        private void PrimiPodatke(Socket klijent)
        {
            try
            {
                byte[] primljeno = new byte[4096];
                int broj = klijent.Receive(primljeno);

                // 0 bajtova znaci da je klijent zatvorio vezu
                if (broj == 0)
                {
                    Ukloni(klijent);
                    return;
                }

                List<byte> bafer = baferi[klijent];
                for (int i = 0; i < broj; i++)
                    bafer.Add(primljeno[i]);

                Poruka zahtjev;
                while ((zahtjev = Prenos.Izdvoji(bafer)) != null)
                    Prenos.Posalji(klijent, ObradiZahtjev(klijent, zahtjev));
            }
            catch (Exception ex)
            {
                // Greska kod jednog klijenta ne smije da ugasi server
                Console.WriteLine("[TCP] Greska: " + ex.Message);
                Ukloni(klijent);
            }
        }

        private Poruka ObradiZahtjev(Socket klijent, Poruka zahtjev)
        {
            if (zahtjev.Tip == TipPoruke.Prijava)
                return Prijavi(klijent, zahtjev.Tekst);

            // Id clana uzimamo iz prijave, a ne iz poruke, da se niko ne predstavi kao drugi
            int clanId;
            if (!prijavljeni.TryGetValue(klijent, out clanId))
                return Odgovor(false, "Prvo se morate prijaviti.");

            switch (zahtjev.Tip)
            {
                case TipPoruke.Iznajmi:
                    return Iznajmi(clanId, zahtjev.KnjigaId);
                case TipPoruke.Vrati:
                    return Vrati(clanId, zahtjev.KnjigaId);
                case TipPoruke.MojeKnjige:
                    return Odgovor(true, MojeKnjige(clanId));
                default:
                    return Odgovor(false, "Nepoznat zahtjev.");
            }
        }

        private Poruka Prijavi(Socket klijent, string korisnickoIme)
        {
            Clan clan = clanServis.Prijavi(korisnickoIme);
            if (clan == null)
                return Odgovor(false, "Korisnicko ime nije ispravno.");

            Skladiste.SacuvajClanove(clanServis.Clanovi);
            prijavljeni[klijent] = clan.Id;
            Console.WriteLine($"[TCP] Prijavljen clan {clan.KorisnickoIme} (Id {clan.Id})");

            Poruka odgovor = Odgovor(true, iznajmljivanjeServis.Opomena(clan.Id));
            odgovor.ClanId = clan.Id;
            return odgovor;
        }

        private Poruka Iznajmi(int clanId, int knjigaId)
        {
            Iznajmljivanje novo = iznajmljivanjeServis.Iznajmi(clanId, knjigaId);
            if (novo == null)
                return Odgovor(false, "Knjiga ne postoji, nema slobodnih primjeraka ili je vec imate.");

            SacuvajStanje();
            Console.WriteLine($"[TCP] Clan {clanId} iznajmio knjigu {knjigaId}");
            return Odgovor(true, $"Knjiga je iznajmljena. Rok za vracanje: {novo.RokVracanja:dd.MM.yyyy}.");
        }

        private Poruka Vrati(int clanId, int knjigaId)
        {
            if (!knjigaServis.Vrati(clanId, knjigaId))
                return Odgovor(false, "Niste iznajmili tu knjigu.");

            SacuvajStanje();
            Console.WriteLine($"[TCP] Clan {clanId} vratio knjigu {knjigaId}");
            return Odgovor(true, "Knjiga je vracena.");
        }

        private string MojeKnjige(int clanId)
        {
            string tekst = "";
            foreach (Iznajmljivanje i in iznajmljivanja)
            {
                if (i.ClanId != clanId)
                    continue;

                Knjiga knjiga = knjige.Find(k => k.Id == i.KnjigaId);
                string naslov = knjiga != null ? knjiga.Naslov : "Nepoznata knjiga";
                tekst += $"{i.KnjigaId}. {naslov}, rok: {i.RokVracanja:dd.MM.yyyy}\n";
            }
            return tekst == "" ? "Nemate iznajmljenih knjiga." : tekst;
        }

        private void SacuvajStanje()
        {
            Skladiste.SacuvajKnjige(knjige);
            Skladiste.SacuvajIznajmljivanja(iznajmljivanja);
        }

        private static Poruka Odgovor(bool uspjesno, string tekst)
        {
            return new Poruka { Tip = TipPoruke.Odgovor, Uspjesno = uspjesno, Tekst = tekst };
        }

        private void Ukloni(Socket klijent)
        {
            baferi.Remove(klijent);
            prijavljeni.Remove(klijent);
            klijent.Close();
            Console.WriteLine("[TCP] Klijent je prekinuo vezu.");
        }
    }
}