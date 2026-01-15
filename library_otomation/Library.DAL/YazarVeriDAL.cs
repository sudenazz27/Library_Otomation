using MySql.Data.MySqlClient;
using Library.ENTITY;
using System;

namespace Library.DAL
{
    public class YazarVeriDal
    {
        public Yazar RastgeleYazarGetir()
        {
            Yazar yazar = null;
            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();
                string sql = "SELECT name, biography FROM library_author ORDER BY RAND() LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);
                MySqlDataReader oku = cmd.ExecuteReader();

                if (oku.Read())
                {
                    yazar = new Yazar();
                    yazar.AdSoyad = oku["name"].ToString();
                    yazar.Biyografi = oku["biography"].ToString();
                }
            }
            return yazar;
        }
    }
}