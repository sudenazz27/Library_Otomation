using Library.BLL;
using Library.ENTITY; 
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


using System.Data;

namespace library_1
{
    public partial class kitapForm : Form
    {
        KitapManager _kitapManager = new KitapManager();
        Uye _girisYapanUye;

        int duzenlenecekID = -1;

        public kitapForm(Uye uye)
        {
            InitializeComponent();
            _girisYapanUye = uye; 
        }

        private void kitapForm_Load(object sender, EventArgs e)
        {
            // Set Dashboard Background
            string bgPath = System.IO.Path.Combine(Application.StartupPath, "dashboard_bg.jpg");
            if (System.IO.File.Exists(bgPath))
            {
                this.BackgroundImage = System.Drawing.Image.FromFile(bgPath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            Tema.Uygula(this);

            this.Text = "Kütüphane Sistemi - Hoşgeldin " + _girisYapanUye.AdSoyad;

            RolBazliArayuz();
            VerileriListele();
        }

        private void RolBazliArayuz()
        {
            string rol = _girisYapanUye.Rol.ToLower().Trim();

            bool yetkili = (rol == "yonetici" || rol == "gorevli");

            kitap_ekle_groupBox1.Visible = yetkili;
            menu_personel_groupBox1.Visible = yetkili;

            yonetici_groupBox1.Visible = (rol == "yonetici");
        }

        public void VerileriListele()
        {
            kitapdataGridView1.DataSource = _kitapManager.KitaplariGetir();

            if (!kitapdataGridView1.Columns.Contains("Düzenle"))
            {
                DataGridViewButtonColumn btnDuzenle = new DataGridViewButtonColumn();
                btnDuzenle.Name = "Düzenle";
                btnDuzenle.HeaderText = "İşlem";
                btnDuzenle.Text = "Düzenle";
                btnDuzenle.UseColumnTextForButtonValue = true; // Buton üzerinde yazı görünmesi için şart
                btnDuzenle.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                kitapdataGridView1.Columns.Add(btnDuzenle);
            }

            if (!kitapdataGridView1.Columns.Contains("Sil"))
            {
                DataGridViewButtonColumn btnSil = new DataGridViewButtonColumn();
                btnSil.Name = "Sil";
                btnSil.HeaderText = "İşlem";
                btnSil.Text = "Sil";
                btnSil.UseColumnTextForButtonValue = true;
                btnSil.DefaultCellStyle.BackColor = System.Drawing.Color.Salmon;
                kitapdataGridView1.Columns.Add(btnSil);
            }

            kitapdataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void kitap_ekle_button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(kitap_adi_textBox1.Text) || string.IsNullOrWhiteSpace(kitap_yazar_textBox2.Text))
            {
                MessageBox.Show("Lütfen Kitap Adı ve Yazar alanlarını doldurunuz.");
                return;
            }

            if (!int.TryParse(kitap_stok_textBox3.Text, out int stok) || !int.TryParse(kitap_sayfa_textBox4.Text, out int sayfa))
            {
                MessageBox.Show("Lütfen Stok ve Sayfa kısımlarına geçerli sayılar giriniz.");
                return;
            }

            try
            {
                Kitap k = new Kitap
                {
                    KitapAdi = kitap_adi_textBox1.Text,
                    Yazar = kitap_yazar_textBox2.Text,
                    Stok = stok,
                    Sayfa = sayfa
                };

                if (kitap_ekle_button1.Text == "Kitap Ekle")
                {
                    string sonuc = _kitapManager.KitapEkle(k);

                    if (sonuc == "Başarılı")
                    {
                        MessageBox.Show("Kitap başarıyla eklendi.");
                        Temizle();
                        VerileriListele();
                    }
                    else
                    {
                        MessageBox.Show(sonuc); 
                    }
                }
                else 
                {
                    k.id = duzenlenecekID;
                    string sonuc = _kitapManager.KitapGuncelle(k);
                    MessageBox.Show(sonuc);

                    kitap_ekle_button1.Text = "Kitap Ekle";
                    kitap_ekle_button1.BackColor = System.Drawing.Color.Transparent; 
                    duzenlenecekID = -1;
                    Temizle();
                    VerileriListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kritik Hata: " + ex.Message);
            }
        }
       
        private void kitapEkleBtn_Click(object sender, EventArgs e)
        {
        }
        private void kitapdataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            duzenlenecekID = Convert.ToInt32(kitapdataGridView1.Rows[e.RowIndex].Cells["id"].Value);

            if (kitapdataGridView1.Columns[e.ColumnIndex].Name == "Düzenle")
            {
                DataGridViewRow satir = kitapdataGridView1.Rows[e.RowIndex];

                kitap_adi_textBox1.Text = satir.Cells["KitapAdi"].Value.ToString();
                kitap_yazar_textBox2.Text = satir.Cells["Yazar"].Value.ToString();
                kitap_stok_textBox3.Text = satir.Cells["Stok"].Value.ToString();
                kitap_sayfa_textBox4.Text = satir.Cells["Sayfa"].Value.ToString();

                kitap_ekle_button1.Text = "Kitap Güncelle";
                kitap_ekle_button1.BackColor = System.Drawing.Color.Orange;
            }
            else if (kitapdataGridView1.Columns[e.ColumnIndex].Name == "Sil")
            {
                if (MessageBox.Show("Bu kitabı silmek istediğinize emin misiniz?", "Silme Onayı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string mesaj = _kitapManager.KitapSil(duzenlenecekID);
                    MessageBox.Show(mesaj);
                    VerileriListele(); // Listeyi tazele
                }
            }
        }

        private void Temizle()
        {
            kitap_adi_textBox1.Clear();
            kitap_yazar_textBox2.Clear();
            kitap_stok_textBox3.Clear();
            kitap_sayfa_textBox4.Clear();
            kitap_ekle_button1.Text = "Kitap Ekle";


            duzenlenecekID = -1;
        }

        private void kitapForm_Load_1(object sender, EventArgs e)
        {

        }

        private void uye_yonetımı_button1_Click(object sender, EventArgs e)
        {
            uyeYonetimiForm frm = new uyeYonetimiForm();
            frm.Show();
        }

        private void odunc_islemleri_button2_Click(object sender, EventArgs e)
        {
            oduncIslemleriForm frm = new oduncIslemleriForm();
            frm.Show();
        }

        private void raporlama_button3_Click(object sender, EventArgs e)
        {
            raporlamaForm frm = new raporlamaForm();
            frm.Show();
        }

        private void yazar_biyografi_button1_Click(object sender, EventArgs e)
        {
            yazarBiyografiForm frm = new yazarBiyografiForm();
            frm.Show();
        }

        private void gunun_sozu_button1_Click(object sender, EventArgs e)
        {
            gununSozuForm frm = new gununSozuForm();
            frm.Show();
        }

        private void kitap_ekle_groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}