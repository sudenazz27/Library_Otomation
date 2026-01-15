using System;
using System.Windows.Forms;
using Library.BLL; 
namespace library_1
{
    public partial class raporlamaEnCokAlinanKitaplarForm : Form
    {
        public raporlamaEnCokAlinanKitaplarForm()
        {
            InitializeComponent();
        }

        private void raporlamaEnCokAlinanKitaplarForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            RaporManager rm = new RaporManager();

            raporlama_en_cok_alinan_dataGridView1.DataSource = null;
            raporlama_en_cok_alinan_dataGridView1.AutoGenerateColumns = false; 
            raporlama_en_cok_alinan_dataGridView1.Columns.Clear();

            raporlama_en_cok_alinan_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kitap Adı", DataPropertyName = "KitapAdi" });
            raporlama_en_cok_alinan_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Yazar Adı", DataPropertyName = "YazarAdi" });
            raporlama_en_cok_alinan_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Adet", DataPropertyName = "Adet" });

            raporlama_en_cok_alinan_dataGridView1.DataSource = rm.EnCokOkunanlariListele();
        }
    }
}