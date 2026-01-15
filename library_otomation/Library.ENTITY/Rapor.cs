using System;

namespace Library.ENTITY
{
    public class RaporEnCokOkunan
    {
        public string KitapAdi { get; set; }
        public string YazarAdi { get; set; }
        public int Adet { get; set; }
    }

    public class RaporKategori
    {
        public string KategoriAdi { get; set; }
        public string KitapAdi { get; set; }
        public string YazarAdi { get; set; }
        public int Adet { get; set; }
    }

    public class RaporUyeDurum
    {
        public int UyeID { get; set; }
        public string AdSoyad { get; set; }
        public string Durum { get; set; } // "Aktif" veya "Pasif"
    }
    public class RaporGeciken
    {
        public string KitapAdi { get; set; }
        public string UyeMail { get; set; }
        public DateTime TeslimTarihi { get; set; } // Deadline
        public int GecikenGunSayisi { get; set; }  // Kaç gün geçti?
    }
}