using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    // Zahtjevi su obican tekst: "LISTA" ili "PROVJERA|naslov"
    internal class UdpServer
    {
        private readonly KnjigaServis knjigaServis;

        public Socket Uticnica { get; private set; }

        public UdpServer(int port, KnjigaServis knjigaServis)
        {
            this.knjigaServis = knjigaServis;
            Uticnica = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            Uticnica.Bind(new IPEndPoint(IPAddress.Any, port));
            Uticnica.Blocking = false;
        }

        // Poziva se kad Select javi da je stigao datagram
        public void Obradi()
        {
            try
            {
                byte[] bafer = new byte[1024];
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                int broj = Uticnica.ReceiveFrom(bafer, ref posiljalac);

                string zahtjev = Encoding.UTF8.GetString(bafer, 0, broj);
                Console.WriteLine($"[UDP] {posiljalac}: {zahtjev}");

                byte[] odgovor = Encoding.UTF8.GetBytes(NapraviOdgovor(zahtjev));
                Uticnica.SendTo(odgovor, posiljalac);
            }
            catch (SocketException ex)
            {
                // Greska kod jednog zahtjeva ne smije da ugasi server
                Console.WriteLine("[UDP] Greska: " + ex.SocketErrorCode);
            }
        }

        public void Zatvori()
        {
            Uticnica.Close();
        }

        private string NapraviOdgovor(string zahtjev)
        {
            if (zahtjev == "LISTA")
                return Lista();

            if (zahtjev.StartsWith("PROVJERA|"))
                return Provjera(zahtjev.Substring("PROVJERA|".Length));

            return "Nepoznat zahtjev.";
        }

        private string Lista()
        {
            List<Knjiga> dostupne = knjigaServis.Dostupne();
            if (dostupne.Count == 0)
                return "Trenutno nema dostupnih knjiga.";

            return Ispisi(dostupne);
        }

        private string Provjera(string naslov)
        {
            List<Knjiga> nadjene = knjigaServis.NadjiPoNaslovu(naslov);
            if (nadjene.Count == 0)
                return "Knjiga ne postoji u biblioteci.";

            return Ispisi(nadjene);
        }

        private static string Ispisi(List<Knjiga> knjige)
        {
            StringBuilder tekst = new StringBuilder();
            foreach (Knjiga k in knjige)
                tekst.AppendLine($"{k.Id}. {k.Naslov}, {k.Autor} (slobodno: {k.BrojPrimjeraka})");
            return tekst.ToString();
        }
    }
}