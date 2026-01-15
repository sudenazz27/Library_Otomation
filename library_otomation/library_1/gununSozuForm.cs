using System;
using System.Windows.Forms;
using Library.BLL;     
using Library.ENTITY;  

namespace library_1
{
    public partial class gununSozuForm : Form
    {
        public gununSozuForm()
        {
            InitializeComponent();
        }

        private void gununSozuForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);

            gunun_sozu_richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
            gunun_sozu_richTextBox1.ReadOnly = true;

            try
            {
                SozManager sm = new SozManager();

                Soz gununSozu = sm.GununSozunuGetir();

                if (gununSozu != null)
                {
                    gunun_sozu_label1.Text = gununSozu.Yazar + " :";
                    gunun_sozu_richTextBox1.Text = gununSozu.Metin;
                }
                else
                {
                    gunun_sozu_label1.Text = "Sistem :";
                    gunun_sozu_richTextBox1.Text = "Şu an gösterilecek söz bulunamadı.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekme hatası: " + ex.Message);
            }
        }
    }
}