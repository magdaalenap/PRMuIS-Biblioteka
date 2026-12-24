using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Klijent
{
    internal class UdpKlijent
    {
        private const int NajveciDatagram = 65507;

        private readonly IPEndPoint server;

        public UdpKlijent(IPAddress adresa, int port)
        {
            server = new IPEndPoint(adresa, port);
        }

        public string Lista()
        {
            return PosaljiZahtjev("LISTA");
        }

        public string Provjeri(string naslov)
        {
            return PosaljiZahtjev("PROVJERA|" + naslov);
        }

        // UDP ne garantuje isporuku, pa zahtjev saljemo najvise dva puta.
        // Svaki put koristimo novu uticnicu, da ne primimo zakasnjeli odgovor.
        private string PosaljiZahtjev(string zahtjev)
        {
            byte[] podaci = Encoding.UTF8.GetBytes(zahtjev);

            for (int pokusaj = 1; pokusaj <= 2; pokusaj++)
            {
                using (Socket uticnica = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    uticnica.ReceiveTimeout = 2000; // na odgovor cekamo najvise 2 s
                    try
                    {
                        uticnica.SendTo(podaci, server);

                        byte[] bafer = new byte[NajveciDatagram];
                        EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                        int broj = uticnica.ReceiveFrom(bafer, ref posiljalac);
                        return Encoding.UTF8.GetString(bafer, 0, broj);
                    }
                    catch (SocketException)
                    {
                        // Odgovor nije stigao, pokusavamo jos jednom
                    }
                }
            }
            return "Server nije odgovorio.";
        }
    }
}