using Library.DAL;
using Library.ENTITY;
using System;
using System.Collections.Generic;

namespace Library.BLL
{
    public class UyeManager
    {
        UyeVeriDAL _dal = new UyeVeriDAL();

        public Uye GirisKontrol(string email, string sifre)
        {
            return _dal.UyeGirisYap(email, sifre);
        }

        public List<Uye> ListeyiGetir()
        {
            return _dal.UyeleriGetir();
        }

        public string UyeEkle(Uye u)
        {
            try
            {
                if (string.IsNullOrEmpty(u.AdSoyad) || string.IsNullOrEmpty(u.Email))
                    return "Hata: İsim ve E-posta boş olamaz!";
                _dal.UyeEkle(u);
                return "Üye eklendi.";
            }
            catch (Exception ex) { return "Hata: " + ex.Message; }
        }

        public string UyeGuncelle(Uye u)
        {
            try
            {
                _dal.UyeGuncelle(u);
                return "Üye güncellendi.";
            }
            catch (Exception ex) { return "Hata: " + ex.Message; }
        }

        public string UyeSil(int id)
        {
            try
            {
                _dal.UyeSil(id);
                return "Üye silindi.";
            }
            catch (Exception ex) { return "Hata: " + ex.Message; }
        }
    }
}