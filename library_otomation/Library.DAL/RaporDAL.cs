using MySql.Data.MySqlClient;
using Library.ENTITY;
using System;
using System.Collections.Generic;

namespace Library.DAL
{
    public class RaporDAL
    {
        public List<RaporEnCokOkunan> GetEnCokOkunanlar()
        {
            List<RaporEnCokOkunan> liste = new List<RaporEnCokOkunan>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = @"
                    SELECT library_book.name as kitap_ismi, library_author.name as yazar_ismi, COUNT(library_borrow.book_id) AS adet
                    FROM library_borrow
                    JOIN library_book ON library_book.id = library_borrow.book_id
                    JOIN library_author ON library_author.id = library_book.author_id
                    GROUP BY library_borrow.book_id
                    ORDER BY adet DESC";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();
                while (oku.Read())
                {
                    liste.Add(new RaporEnCokOkunan
                    {
                        KitapAdi = oku["kitap_ismi"].ToString(),
                        YazarAdi = oku["yazar_ismi"].ToString(),
                        Adet = Convert.ToInt32(oku["adet"])
                    });
                }
            }
            return liste;
        }

        public List<RaporKategori> GetKategoriBazli()
        {
            List<RaporKategori> liste = new List<RaporKategori>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = @"
                    SELECT 
                        library_category.name as kategori_ismi,
                        library_book.name as kitap_ismi,
                        library_author.name as yazar_ismi,
                        COUNT(*) AS Adet
                    FROM library_book
                    JOIN library_category ON library_category.id = library_book.category_id
                    JOIN library_author ON library_author.id = library_book.author_id
                    GROUP BY library_category.name, library_book.name, library_author.name";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();
                while (oku.Read())
                {
                    liste.Add(new RaporKategori
                    {
                        KategoriAdi = oku["kategori_ismi"].ToString(),
                        KitapAdi = oku["kitap_ismi"].ToString(),
                        YazarAdi = oku["yazar_ismi"].ToString(),
                        Adet = Convert.ToInt32(oku["Adet"])
                    });
                }
            }
            return liste;
        }

        public List<RaporUyeDurum> GetUyeAktiflik()
        {
            List<RaporUyeDurum> liste = new List<RaporUyeDurum>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = @"
                    SELECT 
                        u.id AS uye_id,
                        u.name AS ad_soyad,
                        CASE 
                            WHEN u.status = 1 THEN 'Aktif'
                            ELSE 'Pasif'
                        END AS durum
                    FROM library_member u
                    ORDER BY u.name ASC";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();
                while (oku.Read())
                {
                    liste.Add(new RaporUyeDurum
                    {
                        UyeID = Convert.ToInt32(oku["uye_id"]),
                        AdSoyad = oku["ad_soyad"].ToString(),
                        Durum = oku["durum"].ToString()
                    });
                }
            }
            return liste;
        }
                   public List<RaporGeciken> GetGecikenler()
                   {
            List<RaporGeciken> liste = new List<RaporGeciken>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = @"
            SELECT 
                bk.name AS KitapAdi, 
                m.email AS UyeMail, 
                b.deadline,
                DATEDIFF(NOW(), b.deadline) as GunFarki
            FROM library_borrow b
            JOIN library_book bk ON b.book_id = bk.id
            JOIN library_member m ON b.member_id = m.id
            WHERE b.deadline < CURDATE() AND b.returned_at IS NULL
            ORDER BY b.deadline ASC"; 

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();
                while (oku.Read())
                {
                    liste.Add(new RaporGeciken
                    {
                        KitapAdi = oku["KitapAdi"].ToString(),
                        UyeMail = oku["UyeMail"].ToString(),
                        TeslimTarihi = Convert.ToDateTime(oku["deadline"]),
                        GecikenGunSayisi = Convert.ToInt32(oku["GunFarki"])
                    });
                }
            }
            return liste;
        }
         
        }
    }
