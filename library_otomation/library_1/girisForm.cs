using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.BLL;     
using Library.ENTITY;  
namespace library_1
{
    public partial class girisForm : Form
    {
        public girisForm()
        {
            InitializeComponent();
        }

        private void sifretextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void girisbutton1_Click(object sender, EventArgs e)
        {

            string mail = kullanicitextBox1.Text;
            string sifre = sifretextBox2.Text;

            UyeManager um = new UyeManager();
            Uye girisYapanUye = um.GirisKontrol(mail, sifre);

            if (girisYapanUye != null) 
            {

                if (girisYapanUye.Rol != "pasif")
                {
                    kitapForm kitapFormu = new kitapForm(girisYapanUye);
                    kitapFormu.Show();
                    this.Hide();
                }
                else
                {
                    sonuc_label1.Text = "Üyeliğiniz pasif. Giriş yapamazsınız.";
                    sifretextBox2.Clear();
                    sifretextBox2.Focus();
                }
            }
            else
            {
                sonuc_label1.Text = "Kullanıcı adı veya şifre hatalı!";
                kullanicitextBox1.Clear();
                sifretextBox2.Clear();
                kullanicitextBox1.Focus();
            }
        }
        private void girisForm1_Load(object sender, EventArgs e)
        {
        }
    }
}
