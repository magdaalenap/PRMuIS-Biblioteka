using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajednicko
{
    [Serializable]
    public class Poruka
    {
        public TipPoruke Tip { get; set; }
        public int ClanId { get; set; }
        public int KnjigaId { get; set; }
        public bool Uspjesno { get; set; }
        public string Tekst { get; set; }
    }
}
