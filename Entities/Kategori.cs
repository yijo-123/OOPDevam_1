using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPDevam_1.Entities
{
    public class Kategori
    {
        public string KategoriIsmi { get; set; }
        public List<Film> Filmler { get; set; }
    }
}
