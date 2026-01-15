using System;
using System.Windows.Forms;
using Library.BLL;

namespace library_1
{
    public partial class raporlamaUyeAktiflikForm : Form
    {
        public raporlamaUyeAktiflikForm()
        {
            InitializeComponent();
        }

        private void raporlamaUyeAktiflikForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            RaporManager rm = new RaporManager();

            raporlama_aktiflik_dataGridView1.DataSource = null;
            raporlama_aktiflik_dataGridView1.AutoGenerateColumns = false;
            raporlama_aktiflik_dataGridView1.Columns.Clear();

            raporlama_aktiflik_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "UyeID" });
            raporlama_aktiflik_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ad Soyad", DataPropertyName = "AdSoyad", Width = 150 });
            raporlama_aktiflik_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum", DataPropertyName = "Durum" });

            raporlama_aktiflik_dataGridView1.DataSource = rm.UyeAktiflikListele();
        }
    }
}