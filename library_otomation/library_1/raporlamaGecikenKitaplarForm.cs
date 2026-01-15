using System;
using System.Drawing; // Geciken günleri kırmızı boyamak için
using System.Windows.Forms;
using Library.BLL;

namespace library_1
{
    public partial class raporlamaGecikenKitaplarForm : Form
    {
        public raporlamaGecikenKitaplarForm()
        {
            InitializeComponent();
        }

        private void raporlamaGecikenKitaplarForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            RaporManager rm = new RaporManager();

            DataGridView grid = raporlama_geciken_dataGridView1;

            grid.DataSource = null;
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kitap Adı", DataPropertyName = "KitapAdi", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Üye Mail", DataPropertyName = "UyeMail", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teslim Tarihi", DataPropertyName = "TeslimTarihi" });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Geciken Gün", DataPropertyName = "GecikenGunSayisi" });

            grid.DataSource = rm.GecikenleriListele();
        }
    }
}