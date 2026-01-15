using Library.ENTITY;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient; // Sadece bu kütüphane kalmalı

namespace Library.DAL
{
    public class KitapDAL
    {
        public List<Kitap> KitaplariGetir()
        {
            List<Kitap> kitaplar = new List<Kitap>();

            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sql = "SELECT * FROM library_book";
                MySqlCommand komut = new MySqlCommand(sql, baglanti);

                MySqlDataReader oku = komut.ExecuteReader();

                while (oku.Read())
                {
                    Kitap k = new Kitap();
                    k.id = int.Parse(oku["id"].ToString());
                    k.KitapAdi = oku["name"].ToString();
                    k.Yazar = oku["author_id"].ToString();
                    k.Stok = int.Parse(oku["stock_amount"].ToString());
                    k.Sayfa = int.Parse(oku["page_count"].ToString());

                    kitaplar.Add(k);
                }
            }
            return kitaplar;
        }

        // KitapDAL.cs dosyası içindeki KitapEkle metodu:

        public void KitapEkle(Kitap k)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sql = "INSERT INTO library_book (name, author_id, category_id, stock_amount, page_count) " +
                             "VALUES (@p1, @p2, 1, @p3, @p4)";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", k.KitapAdi);
                    komut.Parameters.AddWithValue("@p2", k.Yazar); // Yazar tablodaki ID ise sayı olmalı!
                    komut.Parameters.AddWithValue("@p3", k.Stok);
                    komut.Parameters.AddWithValue("@p4", k.Sayfa);

                    komut.ExecuteNonQuery();
                }
            }
        }

        public void KitapGuncelle(Kitap k)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sql = "UPDATE library_book SET (name, author_id, category_id, stock_amount, page_count) VALUES (@p1, @p2, 1, @p3, @p4)";


                MySqlCommand komut = new MySqlCommand(sql, baglanti);

                komut.Parameters.AddWithValue("@id", k.id);
                komut.Parameters.AddWithValue("@p1", k.KitapAdi); 
                komut.Parameters.AddWithValue("@p2", k.Yazar);   

                komut.Parameters.AddWithValue("@p3", 1);          

                komut.Parameters.AddWithValue("@p4", k.Stok);     
                komut.Parameters.AddWithValue("@p5", k.Sayfa);    
               
                komut.ExecuteNonQuery();
            }
        }

        public void KitapSil(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sql = "DELETE FROM library_book WHERE id = @p1";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@p1", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}