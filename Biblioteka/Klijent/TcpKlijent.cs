using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Klijent
{
    internal class TcpKlijent
    {
        private readonly Socket uticnica;

        // Primljeni bajtovi od kojih jos nije sastavljena cijela poruka
        private readonly List<byte> bafer = new List<byte>();

        public TcpKlijent(IPAddress adresa, int port)
        {
            uticnica = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            uticnica.ReceiveTimeout = 5000; // na odgovor cekamo najvise 5 s
            uticnica.Connect(new IPEndPoint(adresa, port));
        }

        public Poruka Prijavi(string korisnickoIme)
        {
            return PosaljiZahtjev(new Poruka { Tip = TipPoruke.Prijava, Tekst = korisnickoIme });
        }

        public Poruka Iznajmi(int knjigaId)
        {
            return PosaljiZahtjev(new Poruka { Tip = TipPoruke.Iznajmi, KnjigaId = knjigaId });
        }

        public Poruka Vrati(int knjigaId)
        {
            return PosaljiZahtjev(new Poruka { Tip = TipPoruke.Vrati, KnjigaId = knjigaId });
        }

        public Poruka MojeKnjige()
        {
            return PosaljiZahtjev(new Poruka { Tip = TipPoruke.MojeKnjige });
        }

        public void Zatvori()
        {
            try
            {
                uticnica.Shutdown(SocketShutdown.Both);
            }
            catch (SocketException)
            {
                // Server je vec prekinuo vezu
            }
            uticnica.Close();
        }

        // Salje zahtjev i ceka da stigne cijeli odgovor
        private Poruka PosaljiZahtjev(Poruka zahtjev)
        {
            Prenos.Posalji(uticnica, zahtjev);

            byte[] primljeno = new byte[4096];
            Poruka odgovor;
            while ((odgovor = Prenos.Izdvoji(bafer)) == null)
            {
                int broj = uticnica.Receive(primljeno);
                if (broj == 0)
                    throw new IOException("Server je prekinuo vezu.");

                for (int i = 0; i < broj; i++)
                    bafer.Add(primljeno[i]);
            }
            return odgovor;
        }
    }
}