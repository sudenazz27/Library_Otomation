using System;
using System.Windows.Forms;
using Library.BLL;     // Manager
using Library.ENTITY;  // Entity

namespace library_1
{
    public partial class yazarBiyografiForm : Form
    {
        YazarManager _manager = new YazarManager();

        public yazarBiyografiForm()
        {
            InitializeComponent();
        }

        private void yazarBiyografiForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            Yazar gelenYazar = _manager.RastgeleYazarGetir();

            if (gelenYazar != null)
            {
                yazar_biyografi_label1.Text = gelenYazar.AdSoyad + " :";

                yazar_biyografi_richTextBox1.ReadOnly = true;
                yazar_biyografi_richTextBox1.Text = gelenYazar.Biyografi;
            }
            else
            {
                yazar_biyografi_label1.Text = "Kayıtlı yazar bulunamadı.";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
