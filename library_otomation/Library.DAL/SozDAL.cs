using Library.ENTITY;
using MySql.Data.MySqlClient;

namespace Library.DAL
{
    public class SozDAL
    {
        public Soz RastgeleSozGetir()
        {
            Soz s = null;

            using (MySqlConnection baglanti = new MySqlConnection(Baglanti.Adres))
            {
                baglanti.Open();

                string sql = "SELECT * FROM library_day_quotes ORDER BY RAND() LIMIT 1";

                MySqlCommand cmd = new MySqlCommand(sql, baglanti);

                MySqlDataReader oku = cmd.ExecuteReader();

                if (oku.Read())
                {
                    s = new Soz();
                    s.Metin = oku["quote_text"].ToString();  
                    s.Yazar = oku["author"].ToString();  
                }
            }
            return s;
        }
    }
}