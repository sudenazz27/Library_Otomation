using System;

namespace Library.ENTITY
{
    public class Odunc
    {
        public int id { get; set; }
        public int KitapID { get; set; }
        public int UyeID { get; set; }
        public string KitapAdi { get; set; }
        public string UyeMail { get; set; }
        public DateTime OduncAlmaTarihi { get; set; }
        public DateTime TeslimTarihi { get; set; }    // deadline
        public DateTime? IadeTarihi { get; set; }     //  (Null olabilir)
        public string Durum { get; set; }
    }
}