using OOPDevam_1.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPDevam_1.Entities
{
    public class Film
    {
        public string Isim { get; set; }
        public List<Oyuncu> Oyuncular { get; set; }
        public List<Kategori> Kategoriler { get; set; }
        public List<Etiket> Etiketler { get; set; }
        public List<Yorum> Yorumlar { get; set; }
    }
}
