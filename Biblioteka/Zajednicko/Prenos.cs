using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;

namespace Zajednicko
{
    // Svaka TCP poruka se salje kao: 4 bajta duzine + serijalizovana Poruka
    public static class Prenos
    {
        private const int VelicinaZaglavlja = 4;
        private const int NajvecaPoruka = 1024 * 1024;

        public static void Posalji(Socket uticnica, Poruka poruka)
        {
            byte[] podaci;
            using (MemoryStream ms = new MemoryStream())
            {
                new BinaryFormatter().Serialize(ms, poruka);
                podaci = ms.ToArray();
            }

            List<byte> paket = new List<byte>();
            paket.AddRange(BitConverter.GetBytes(podaci.Length));
            paket.AddRange(podaci);
            byte[] zaSlanje = paket.ToArray();

            // Send ne mora poslati sve odjednom, pa saljemo dok ima podataka
            int poslato = 0;
            while (poslato < zaSlanje.Length)
            {
                if (!uticnica.Poll(5 * 1000 * 1000, SelectMode.SelectWrite))
                    throw new SocketException((int)SocketError.TimedOut);

                poslato += uticnica.Send(zaSlanje, poslato, zaSlanje.Length - poslato, SocketFlags.None);
            }
        }

        // Uzima jednu cijelu poruku iz bafera i uklanja je iz njega.
        // Vraca null ako poruka jos nije stigla do kraja.
        public static Poruka Izdvoji(List<byte> bafer)
        {
            if (bafer.Count < VelicinaZaglavlja)
                return null;

            int duzina = BitConverter.ToInt32(bafer.GetRange(0, VelicinaZaglavlja).ToArray(), 0);
            if (duzina <= 0 || duzina > NajvecaPoruka)
                throw new InvalidDataException("Neispravna duzina poruke.");

            if (bafer.Count < VelicinaZaglavlja + duzina)
                return null;

            byte[] podaci = bafer.GetRange(VelicinaZaglavlja, duzina).ToArray();
            bafer.RemoveRange(0, VelicinaZaglavlja + duzina);

            using (MemoryStream ms = new MemoryStream(podaci))
            {
                return (Poruka)new BinaryFormatter().Deserialize(ms);
            }
        }
    }
}