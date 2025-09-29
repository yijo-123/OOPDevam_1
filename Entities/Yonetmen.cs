using OOPDevam_1.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPDevam_1.Entities
{
    public class Yonetmen 
    {
        public string Isim { get; set; }
        public string SoyIsim { get; set; }

        public List<Film> Filmler { get; set; }
    }
}
