using System;
using System.Windows.Forms;
using Library.BLL;

namespace library_1
{
    public partial class raporlamaKategoriKitaplarıForm : Form
    {
        public raporlamaKategoriKitaplarıForm()
        {
            InitializeComponent();
        }

        private void raporlamaKategoriKitaplarıForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            RaporManager rm = new RaporManager();

            raporlama_kategori_dataGridView1.DataSource = null;
            raporlama_kategori_dataGridView1.AutoGenerateColumns = false;
            raporlama_kategori_dataGridView1.Columns.Clear();

            raporlama_kategori_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kategori", DataPropertyName = "KategoriAdi" });
            raporlama_kategori_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kitap Adı", DataPropertyName = "KitapAdi" });
            raporlama_kategori_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Yazar Adı", DataPropertyName = "YazarAdi" });
            raporlama_kategori_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Adet", DataPropertyName = "Adet" });

            raporlama_kategori_dataGridView1.DataSource = rm.KategoriBazliListele();
        }
    }
}