using Library.ENTITY;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace Library.DAL
{
    public class UyeVeriDAL
    {
        public Uye UyeGirisYap(string email, string sifre)
        {
            Uye u = null;
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = "SELECT * FROM library_member WHERE name=@p1 AND password=@p2";
                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@p1", email);
                cmd.Parameters.AddWithValue("@p2", sifre);
                MySqlDataReader oku = cmd.ExecuteReader();

                if (oku.Read())
                {
                    u = new Uye();
                    u.id = Convert.ToInt32(oku["id"]);
                    u.AdSoyad = oku["name"].ToString();
                    u.Email = oku["email"].ToString();
                    u.Sifre = oku["password"].ToString();
                    u.Rol = oku["role"].ToString();
                    u.Durum = Convert.ToBoolean(oku["status"]);
                }
            }
            return u;
        }

        public List<Uye> UyeleriGetir()
        {
            List<Uye> liste = new List<Uye>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = "SELECT * FROM library_member ORDER BY id DESC";
                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();
                while (oku.Read())
                {
                    Uye yeniUye = new Uye();
                    yeniUye.id = Convert.ToInt32(oku["id"]);
                    yeniUye.Email = oku["email"].ToString();
                    yeniUye.Rol = oku["role"].ToString();
                    yeniUye.Durum = Convert.ToBoolean(oku["status"]);

                    string tamIsim = oku["name"].ToString();
                    yeniUye.AdSoyad = tamIsim;
                 
                    liste.Add(yeniUye);
                }
            }
            return liste;
        }

        public string UyeEkle(Uye u)
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
                {
                    if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                    string sql = "INSERT INTO library_member (name, email, password, role, status) VALUES (@p1, @p2, @p3, @p4, @p5)";

                    MySqlCommand komut = new MySqlCommand(sql, baglanti);
                    komut.Parameters.AddWithValue("@p1", u.AdSoyad);
                    komut.Parameters.AddWithValue("@p2", u.Email);
                    komut.Parameters.AddWithValue("@p3", u.Sifre);
                    komut.Parameters.AddWithValue("@p4", u.Rol);
                    komut.Parameters.AddWithValue("@p5", u.Durum ? 1 : 0);

                    int sonuc = komut.ExecuteNonQuery();

                    if (sonuc > 0)
                        return "Üye başarıyla veritabanına kaydedildi.";
                    else
                        return "Kayıt oluşturulamadı, lütfen veritabanını kontrol edin.";
                }
            }
            catch (Exception ex)
            {
                return "Veritabanı Hatası: " + ex.Message;
            }
        }

        public void UyeGuncelle(Uye u)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = "UPDATE library_member SET name=@p1, email=@p2, password=@p3, role=@p4, status=@p5 WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@p1", u.AdSoyad);
                cmd.Parameters.AddWithValue("@p2", u.Email);
                cmd.Parameters.AddWithValue("@p3", u.Sifre);
                cmd.Parameters.AddWithValue("@p4", u.Rol);
                cmd.Parameters.AddWithValue("@p5", u.Durum);
                cmd.Parameters.AddWithValue("@id", u.id);
                cmd.ExecuteNonQuery();
            }
        }

        public void UyeSil(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = "DELETE FROM library_member WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}