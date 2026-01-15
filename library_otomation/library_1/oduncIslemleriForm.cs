using System;
using System.Drawing;
using System.Windows.Forms;
using Library.BLL;     
using Library.ENTITY; 

namespace library_1
{
    public partial class oduncIslemleriForm : Form
    {
        OduncManager _manager = new OduncManager();

        public oduncIslemleriForm()
        {
            InitializeComponent();
        }

        private void oduncIslemleriForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            GridAyarlariniYap();
            VerileriListele();
        }

        private void GridAyarlariniYap()
        {
            odunc_islemleri_dataGridView1.Columns.Clear();
            odunc_islemleri_dataGridView1.AutoGenerateColumns = false; 

            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "id", Visible = false }); // ID gizli
            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KitapAdi", HeaderText = "Kitap İsim", Width = 150 });
            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UyeMail", HeaderText = "Üye Mail", Width = 150 });
            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OduncAlmaTarihi", HeaderText = "Ödünç Alış", Width = 120 });
            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TeslimTarihi", HeaderText = "Teslim Tarihi", Width = 120 });
            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IadeTarihi", HeaderText = "İade Tarihi", Width = 120 });
            odunc_islemleri_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Durum", HeaderText = "Durum", Width = 100 });

            DataGridViewButtonColumn btnTeslim = new DataGridViewButtonColumn();
            btnTeslim.Name = "Teslim Al";
            btnTeslim.HeaderText = "İşlem";
            btnTeslim.Text = "Teslim Al";
            btnTeslim.UseColumnTextForButtonValue = true;
            odunc_islemleri_dataGridView1.Columns.Add(btnTeslim);
        }

        private void VerileriListele()
        {
            odunc_islemleri_dataGridView1.DataSource = _manager.ListeyiGetir();
        }

        private void odunc_ver_button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(odunc_kitap_isim_textBox1.Text) ||
                string.IsNullOrWhiteSpace(odunc_uye_mail_textBox2.Text))
            {
                MessageBox.Show("Lütfen Kitap Adı ve Üye Mailini giriniz!");
                return;
            }

            string sonuc = _manager.OduncVer(odunc_kitap_isim_textBox1.Text.Trim(), odunc_uye_mail_textBox2.Text.Trim());

            if (sonuc == "Başarılı")
            {
                MessageBox.Show("Kitap başarıyla ödünç verildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                odunc_kitap_isim_textBox1.Clear();
                odunc_uye_mail_textBox2.Clear();
                VerileriListele(); 
            }
            else
            {
                MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void odunc_islemleri_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (odunc_islemleri_dataGridView1.Columns[e.ColumnIndex].Name == "Teslim Al" || odunc_islemleri_dataGridView1.Columns[e.ColumnIndex].HeaderText == "Teslim Al")
            {
                DataGridViewRow row = odunc_islemleri_dataGridView1.Rows[e.RowIndex];

                var durumHucreDegeri = row.Cells[4].Value;

                if (durumHucreDegeri != null && durumHucreDegeri.ToString() == "Teslim Edildi")
                {
                    MessageBox.Show("Bu kitap zaten teslim alınmış!");
                    return;
                }

                int oduncID = Convert.ToInt32(row.Cells[0].Value);
                string mesaj = _manager.TeslimAl(oduncID);
                MessageBox.Show(mesaj);
                VerileriListele();
            }
        }

        private void kitap_isim_label1_Click(object sender, EventArgs e) { }
    }
}