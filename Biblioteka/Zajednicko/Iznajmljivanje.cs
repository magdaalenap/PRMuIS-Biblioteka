using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zajednicko
{
    [Serializable]
    public class Iznajmljivanje
    {
        public int ClanId { get; set; }
        public int KnjigaId { get; set; }
        public DateTime RokVracanja { get; set; }
    }
}
