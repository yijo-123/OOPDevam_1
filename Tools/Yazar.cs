using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPDevam_1.Tools
{
    public class Yazar
    {
        public string Isim { get; set; }
        public string SoyIsim { get; set; }
        public string Email { get; set; }
        public List<Makale> Makaleler { get; set; }
    }
}
