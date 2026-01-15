using System;
using System.Windows.Forms;
using Library.BLL;     
using Library.ENTITY;  

namespace library_1
{
    public partial class uyeYonetimiForm : Form
    {
        UyeManager _uyeManager = new UyeManager();
        private int duzenlenecekID = -1; 

        public uyeYonetimiForm()
        {
            InitializeComponent();
        }

        private void uyeYonetimiForm_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            GridiHazirla();
            VerileriListele();
        }

        private void GridiHazirla()
        {
            uye_ekle_dataGridView1.AutoGenerateColumns = false;
            uye_ekle_dataGridView1.Columns.Clear();

            uye_ekle_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "id", Visible = false });
            uye_ekle_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ad Soyad", DataPropertyName = "AdSoyad" });
            uye_ekle_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "E-Mail", DataPropertyName = "Email" });
            uye_ekle_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Rol", DataPropertyName = "Rol" });
            uye_ekle_dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Durum (Aktif mi?)", DataPropertyName = "Durum" });

            DataGridViewButtonColumn btnDuzenle = new DataGridViewButtonColumn();
            btnDuzenle.Name = "Düzenle";
            btnDuzenle.HeaderText = "İşlem";
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.UseColumnTextForButtonValue = true;
            uye_ekle_dataGridView1.Columns.Add(btnDuzenle);

            DataGridViewButtonColumn btnSil = new DataGridViewButtonColumn();
            btnSil.Name = "Sil";
            btnSil.HeaderText = "İşlem";
            btnSil.Text = "Sil";
            btnSil.UseColumnTextForButtonValue = true;
            uye_ekle_dataGridView1.Columns.Add(btnSil);
        }

        private void VerileriListele()
        {
            uye_ekle_dataGridView1.DataSource = _uyeManager.ListeyiGetir();
        }

        private void uye_ekle_button1_Click(object sender, EventArgs e)
        {
            Uye u = new Uye();
            u.AdSoyad = uye_isim_textBox1.Text;
            u.Email = uye_mail_textBox2.Text;
            u.Sifre = uye_sifre_textBox3.Text;
            u.Rol = uye_rol_TextBox4.Text;

            string durumText = uye_durum_textBox1.Text.ToLower();
            u.Durum = (durumText == "1" || durumText == "true" || durumText == "aktif");

            string sonuc = "";

            if (uye_ekle_button1.Text == "Üye Ekle")
            {
                sonuc = _uyeManager.UyeEkle(u);
            }
            else
            {
                u.id = duzenlenecekID;
                sonuc = _uyeManager.UyeGuncelle(u);

                uye_ekle_button1.Text = "Üye Ekle";
                duzenlenecekID = -1;
            }

            MessageBox.Show(sonuc);
            Temizle();
            VerileriListele();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (uye_ekle_dataGridView1.Columns[e.ColumnIndex].Name == "Düzenle")
            {
                DataGridViewRow row = uye_ekle_dataGridView1.Rows[e.RowIndex];

                duzenlenecekID = Convert.ToInt32(row.Cells[0].Value);
                uye_isim_textBox1.Text = row.Cells[1].Value.ToString();
                uye_mail_textBox2.Text = row.Cells[2].Value.ToString();
                uye_sifre_textBox3.Text = ""; 
                uye_rol_TextBox4.Text = row.Cells[3].Value.ToString();
                uye_durum_textBox1.Text = row.Cells[4].Value.ToString();

                uye_ekle_button1.Text = "Üye Güncelle";
            }
            else if (uye_ekle_dataGridView1.Columns[e.ColumnIndex].Name == "Sil")
            {
                if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Uyarı", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(uye_ekle_dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    string mesaj = _uyeManager.UyeSil(id);
                    MessageBox.Show(mesaj);
                    VerileriListele();
                }
            }
        }

        private void Temizle()
        {
            uye_isim_textBox1.Clear();
            uye_mail_textBox2.Clear();
            uye_sifre_textBox3.Clear();
            uye_rol_TextBox4.Clear();
            uye_durum_textBox1.Clear();
        }
    }
}