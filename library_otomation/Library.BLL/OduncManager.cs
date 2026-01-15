using Library.DAL;
using Library.ENTITY;
using System;
using System.Collections.Generic;

namespace Library.BLL
{
    public class OduncManager
    {
        OduncDAL _oduncDAL = new OduncDAL();

        public List<Odunc> ListeyiGetir()
        {
            return _oduncDAL.OduncListesiGetir();
        }

        public string OduncVer(string kitapAdi, string uyeMail)
        {
            try
            {
                DateTime deadline = DateTime.Now.AddDays(10);

                int etkilenenSatir = _oduncDAL.OduncVer(kitapAdi, uyeMail, deadline);

                if (etkilenenSatir > 0)
                {
                    return "Başarılı";
                }
                else
                {
                    return "Hata: Kitap adı veya Üye e-postası veritabanında bulunamadı!";
                }
            }
            catch (Exception ex)
            {
                return "Sistem Hatası: " + ex.Message;
            }
        }

        public string TeslimAl(int id)
        {
            try
            {
                _oduncDAL.TeslimAl(id);
                return "Kitap başarıyla teslim alındı.";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message;
            }
        }
    }
}