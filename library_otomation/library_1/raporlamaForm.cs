using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.BLL;
using Library.ENTITY;

namespace library_1
{
    public partial class raporlamaForm : Form
    {
        public raporlamaForm()
        {
            InitializeComponent();
        }

        private void raporlama_en_cok_alinan_kitaplar_button1_Click(object sender, EventArgs e)
        {
            raporlamaEnCokAlinanKitaplarForm form = new raporlamaEnCokAlinanKitaplarForm();
            form.Show();
        }

        private void raporlama_geciker_kitaplar_Button2_Click(object sender, EventArgs e)
        {
             raporlamaGecikenKitaplarForm form = new raporlamaGecikenKitaplarForm();
            form.Show();
        }

        private void raporlama_kategori_button3_Click(object sender, EventArgs e)
        {
            raporlamaKategoriKitaplarıForm form = new raporlamaKategoriKitaplarıForm();
            form.Show();
        }

        private void raporlama_aktiflik_button1_Click(object sender, EventArgs e)
        {
            raporlamaUyeAktiflikForm form = new raporlamaUyeAktiflikForm();
            form.Show();
        }

        private void raporlamaForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
        }
    }
}
