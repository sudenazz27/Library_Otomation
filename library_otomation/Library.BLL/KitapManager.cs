using System;
using System.Collections.Generic;
using Library.DAL;
using Library.ENTITY;

namespace Library.BLL
{
    public class KitapManager
    {
        KitapDAL kDal = new KitapDAL();

        public List<Kitap> KitaplariGetir()
        {
            return kDal.KitaplariGetir(); 
        }

        public string KitapEkle(Kitap k)
        {
            try
            {
                if (string.IsNullOrEmpty(k.KitapAdi)) return "Kitap adı boş geçilemez!";
                if (k.Sayfa <= 0) return "Sayfa sayısı 0'dan büyük olmalıdır!";
                if (k.Stok < 0) return "Stok sayısı 0'dan küçük olamaz!";
                if (string.IsNullOrEmpty(k.Yazar)) return "Yazar bilgisi boş geçilemez!";

                kDal.KitapEkle(k);
                return "Başarılı"; 
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }

        public string KitapGuncelle(Kitap k)
        {
            try
            {
                if (string.IsNullOrEmpty(k.KitapAdi)) return "Kitap adı boş olamaz!";
                if (k.Sayfa <= 0) return "Sayfa sayısı geçersiz!";

                kDal.KitapGuncelle(k);
                return "Kitap başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }
        public string KitapSil(int id)
        {
            try
            {
                kDal.KitapSil(id); // DAL'da KitapSil metodu olduğunu varsayıyorum
                return "Kitap başarıyla silindi.";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }
    }
}