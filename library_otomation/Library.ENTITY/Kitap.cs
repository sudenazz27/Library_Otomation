using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.ENTITY
{
    public class Kitap
    {
        public int id { get; set; }
        public string KitapAdi { get; set; }
        public string Yazar { get; set; }
        public int Stok { get; set; }
        public int Sayfa { get; set; }
    }
}