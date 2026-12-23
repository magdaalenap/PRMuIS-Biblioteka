using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    internal class Program
    {
        private const int UdpPort = 15000;
        private const int TcpPort = 16000;

        private static List<Knjiga> knjige;
        private static KnjigaServis knjigaServis;
        private static bool radi = true;

        // Tekst koji se trenutno kuca na konzoli servera
        private static readonly StringBuilder unos = new StringBuilder();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            knjige = Skladiste.UcitajKnjige();
            List<Clan> clanovi = Skladiste.UcitajClanove();
            List<Iznajmljivanje> iznajmljivanja = Skladiste.UcitajIznajmljivanja();
            knjigaServis = new KnjigaServis(knjige, iznajmljivanja);

            ProvjeriRokove(new IznajmljivanjeServis(knjige, iznajmljivanja), clanovi);

            TcpServer tcpServer;
            UdpServer udpServer;
            try
            {
                tcpServer = new TcpServer(TcpPort, knjige, clanovi, iznajmljivanja);
                udpServer = new UdpServer(UdpPort, knjigaServis);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Server ne moze da se pokrene: " + ex.Message);
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Server biblioteke radi (TCP {TcpPort}, UDP {UdpPort}).");
            IspisiKomande();

            while (radi)
            {
                // Select u listi ostavlja samo uticnice na kojima se nesto desilo
                List<Socket> zaCitanje = tcpServer.Uticnice();
                zaCitanje.Add(udpServer.Uticnica);
                Socket.Select(zaCitanje, null, null, 200 * 1000); // najvise 0,2 s

                foreach (Socket uticnica in zaCitanje)
                {
                    if (uticnica == udpServer.Uticnica)
                        udpServer.Obradi();
                    else
                        tcpServer.Obradi(uticnica);
                }

                ProcitajTastaturu();
            }

            tcpServer.Zatvori();
            udpServer.Zatvori();
        }

        private static void ProvjeriRokove(IznajmljivanjeServis servis, List<Clan> clanovi)
        {
            foreach (Iznajmljivanje i in servis.Istekla())
            {
                Clan clan = clanovi.Find(c => c.Id == i.ClanId);
                Knjiga knjiga = knjige.Find(k => k.Id == i.KnjigaId);
                string ime = clan != null ? clan.KorisnickoIme : "Clan " + i.ClanId;
                string naslov = knjiga != null ? knjiga.Naslov : "Knjiga " + i.KnjigaId;
                Console.WriteLine($"[ROK] {ime} kasni sa knjigom \"{naslov}\" (rok: {i.RokVracanja:dd.MM.yyyy})");
            }
        }

        // Cita samo tastere koji su vec pritisnuti, pa server ne staje dok neko kuca
        private static void ProcitajTastaturu()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKeyInfo taster = Console.ReadKey(true);

                if (taster.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    string komanda = unos.ToString().Trim();
                    unos.Clear();
                    IzvrsiKomandu(komanda);
                }
                else if (taster.Key == ConsoleKey.Backspace)
                {
                    if (unos.Length > 0)
                    {
                        unos.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(taster.KeyChar))
                {
                    unos.Append(taster.KeyChar);
                    Console.Write(taster.KeyChar);
                }
            }
        }

        private static void IzvrsiKomandu(string komanda)
        {
            if (komanda == "")
                return;

            if (komanda == "kraj")
                radi = false;
            else if (komanda == "lista")
                IspisiKnjige();
            else if (komanda.StartsWith("dodaj "))
                DodajKnjigu(komanda.Substring("dodaj ".Length));
            else
                IspisiKomande();
        }

        // Ocekuje: naslov;autor;broj
        private static void DodajKnjigu(string podaci)
        {
            string[] d = podaci.Split(';');
            int broj;

            if (d.Length != 3 || !int.TryParse(d[2], out broj) || !knjigaServis.Dodaj(d[0], d[1], broj))
            {
                Console.WriteLine("Neispravan unos. Primjer: dodaj Prokleta avlija;Ivo Andric;3");
                return;
            }

            Skladiste.SacuvajKnjige(knjige);
            Console.WriteLine("Knjiga je dodata.");
        }

        private static void IspisiKnjige()
        {
            if (knjige.Count == 0)
                Console.WriteLine("Biblioteka je prazna.");

            foreach (Knjiga k in knjige)
                Console.WriteLine($"{k.Id}. {k.Naslov}, {k.Autor} (slobodno: {k.BrojPrimjeraka})");
        }

        private static void IspisiKomande()
        {
            Console.WriteLine("Komande: dodaj naslov;autor;broj | lista | kraj");
        }
    }
}