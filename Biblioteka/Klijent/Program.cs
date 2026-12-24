using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Klijent
{
    internal class Program
    {
        private const int UdpPort = 15000;
        private const int TcpPort = 16000;

        static void Main(string[] args)
        {
            // Da rade i slova kao sto su č, ć i š
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            IPAddress adresa = UnesiAdresu();
            UdpKlijent udp = new UdpKlijent(adresa, UdpPort);
            TcpKlijent tcp = null;

            try
            {
                tcp = new TcpKlijent(adresa, TcpPort);
                if (Prijava(tcp))
                    Meni(tcp, udp);
            }
            catch (Exception ex) when (ex is SocketException || ex is IOException)
            {
                Console.WriteLine("Veza sa serverom nije uspjela: " + ex.Message);
            }

            if (tcp != null)
                tcp.Zatvori();

            Console.WriteLine("Pritisnite Enter za kraj.");
            Console.ReadLine();
        }

        // Prazan unos znaci da je server na istom racunaru
        private static IPAddress UnesiAdresu()
        {
            while (true)
            {
                Console.Write("IP adresa servera (Enter za ovaj racunar): ");
                string unos = (Console.ReadLine() ?? "").Trim();

                if (unos == "")
                    return IPAddress.Loopback;

                IPAddress adresa;
                if (IPAddress.TryParse(unos, out adresa) && adresa.AddressFamily == AddressFamily.InterNetwork)
                    return adresa;

                Console.WriteLine("Adresa nije ispravna.");
            }
        }

        // Vraca false ako korisnik odustane praznim unosom
        private static bool Prijava(TcpKlijent tcp)
        {
            while (true)
            {
                Console.Write("Korisnicko ime (Enter za izlaz): ");
                string ime = (Console.ReadLine() ?? "").Trim();
                if (ime == "")
                    return false;

                Poruka odgovor = tcp.Prijavi(ime);
                if (!odgovor.Uspjesno)
                {
                    Console.WriteLine(odgovor.Tekst);
                    continue;
                }

                Console.WriteLine($"Dobro dosli, {ime}! Vas Id je {odgovor.ClanId}.");
                if (!string.IsNullOrEmpty(odgovor.Tekst))
                    Console.WriteLine("\nOPOMENA\n" + odgovor.Tekst);
                return true;
            }
        }

        private static void Meni(TcpKlijent tcp, UdpKlijent udp)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Lista dostupnih knjiga");
                Console.WriteLine("2. Provjera knjige po naslovu");
                Console.WriteLine("3. Iznajmi knjigu");
                Console.WriteLine("4. Vrati knjigu");
                Console.WriteLine("5. Moje knjige");
                Console.WriteLine("0. Izlaz");
                Console.Write("Izbor: ");

                string izbor = Console.ReadLine();
                Console.WriteLine();

                switch (izbor)
                {
                    case "1":
                        Console.WriteLine(udp.Lista());
                        break;
                    case "2":
                        Console.Write("Naslov: ");
                        Console.WriteLine(udp.Provjeri(Console.ReadLine()));
                        break;
                    case "3":
                        Console.WriteLine(tcp.Iznajmi(UnesiId()).Tekst);
                        break;
                    case "4":
                        Console.WriteLine(tcp.Vrati(UnesiId()).Tekst);
                        break;
                    case "5":
                        Console.WriteLine(tcp.MojeKnjige().Tekst);
                        break;
                    case "0":
                    case null:
                        return;
                    default:
                        Console.WriteLine("Nepostojeca opcija.");
                        break;
                }
            }
        }

        private static int UnesiId()
        {
            int id;
            Console.Write("Broj knjige (Id): ");
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write("Unesite broj: ");
            return id;
        }
    }
}