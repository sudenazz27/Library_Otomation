using MySql.Data.MySqlClient;
using Library.ENTITY;
using System;
using System.Collections.Generic;

namespace Library.DAL
{
    public class OduncDAL
    {
        public List<Odunc> OduncListesiGetir()
        {
            List<Odunc> liste = new List<Odunc>();
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                // Senin paylaştığın SQL sorgusunun aynısı ama nesneye dönüştürüyoruz
                string sql = @"
                    SELECT b.id, b.book_id, b.member_id, b.borrowed_at, b.returned_at, b.deadline,
                           bk.name AS KitapAdi, m.email AS UyeMail
                    FROM library_borrow b
                    INNER JOIN library_book bk ON b.book_id = bk.id
                    INNER JOIN library_member m ON b.member_id = m.id";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();
                while (oku.Read())
                {
                    Odunc o = new Odunc();
                    o.id = Convert.ToInt32(oku["id"]);
                    o.KitapAdi = oku["KitapAdi"].ToString();
                    o.UyeMail = oku["UyeMail"].ToString();
                    o.OduncAlmaTarihi = Convert.ToDateTime(oku["borrowed_at"]);
                    o.TeslimTarihi = Convert.ToDateTime(oku["deadline"]);

                    if (oku["returned_at"] != DBNull.Value)
                    {
                        o.IadeTarihi = Convert.ToDateTime(oku["returned_at"]);
                        o.Durum = "Teslim Edildi";
                    }
                    else
                    {
                        o.IadeTarihi = null;
                        o.Durum = "Teslim Edilmedi";
                    }
                    liste.Add(o);
                }
            }
            return liste;
        }

        public int  OduncVer(string kitapAdi, string uyeMail, DateTime deadline)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();

                string sql = @"INSERT INTO library_borrow (book_id, member_id, deadline) 
                      VALUES (
                        (SELECT id FROM library_book WHERE name = @kAdi LIMIT 1),
                        (SELECT id FROM library_member WHERE email = @uMail LIMIT 1),
                        @deadline)";

                using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                {
                    cmd.Parameters.AddWithValue("@kAdi", kitapAdi);
                    cmd.Parameters.AddWithValue("@uMail", uyeMail);
                    cmd.Parameters.AddWithValue("@deadline", deadline);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public void TeslimAl(int oduncID)
        {
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = "UPDATE library_borrow SET returned_at = CURRENT_TIMESTAMP WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@id", oduncID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}