namespace library_1
{
    partial class kitapForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(kitapForm));
            this.kitapdataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.kitap_adi_textBox1 = new System.Windows.Forms.TextBox();
            this.kitap_yazar_textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.kitap_stok_textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.kitap_sayfa_textBox4 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.kitap_ekle_button1 = new System.Windows.Forms.Button();
            this.kitap_ekle_groupBox1 = new System.Windows.Forms.GroupBox();
            this.menu_personel_groupBox1 = new System.Windows.Forms.GroupBox();
            this.uye_yonetımı_button1 = new System.Windows.Forms.Button();
            this.odunc_islemleri_button2 = new System.Windows.Forms.Button();
            this.raporlama_button3 = new System.Windows.Forms.Button();
            this.yazar_biyografi_button1 = new System.Windows.Forms.Button();
            this.gunun_sozu_button1 = new System.Windows.Forms.Button();
            this.yonetici_groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.kitapdataGridView1)).BeginInit();
            this.kitap_ekle_groupBox1.SuspendLayout();
            this.menu_personel_groupBox1.SuspendLayout();
            this.yonetici_groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // kitapdataGridView1
            // 
            this.kitapdataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.kitapdataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.kitapdataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.kitapdataGridView1.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.kitapdataGridView1.Location = new System.Drawing.Point(26, 102);
            this.kitapdataGridView1.Name = "kitapdataGridView1";
            this.kitapdataGridView1.RowHeadersWidth = 51;
            this.kitapdataGridView1.RowTemplate.Height = 24;
            this.kitapdataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.kitapdataGridView1.Size = new System.Drawing.Size(618, 347);
            this.kitapdataGridView1.TabIndex = 1;
            this.kitapdataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.kitapdataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(53, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Adı :";
            // 
            // kitap_adi_textBox1
            // 
            this.kitap_adi_textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.kitap_adi_textBox1.Location = new System.Drawing.Point(124, 35);
            this.kitap_adi_textBox1.Name = "kitap_adi_textBox1";
            this.kitap_adi_textBox1.Size = new System.Drawing.Size(100, 22);
            this.kitap_adi_textBox1.TabIndex = 3;
            // 
            // kitap_yazar_textBox2
            // 
            this.kitap_yazar_textBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.kitap_yazar_textBox2.Location = new System.Drawing.Point(124, 91);
            this.kitap_yazar_textBox2.Name = "kitap_yazar_textBox2";
            this.kitap_yazar_textBox2.Size = new System.Drawing.Size(100, 22);
            this.kitap_yazar_textBox2.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(53, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Yazarı :";
            // 
            // kitap_stok_textBox3
            // 
            this.kitap_stok_textBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.kitap_stok_textBox3.Location = new System.Drawing.Point(124, 197);
            this.kitap_stok_textBox3.Name = "kitap_stok_textBox3";
            this.kitap_stok_textBox3.Size = new System.Drawing.Size(100, 22);
            this.kitap_stok_textBox3.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(53, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Stok :";
            // 
            // kitap_sayfa_textBox4
            // 
            this.kitap_sayfa_textBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.kitap_sayfa_textBox4.Location = new System.Drawing.Point(124, 141);
            this.kitap_sayfa_textBox4.Name = "kitap_sayfa_textBox4";
            this.kitap_sayfa_textBox4.Size = new System.Drawing.Size(100, 22);
            this.kitap_sayfa_textBox4.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(53, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Sayfa :";
            // 
            // kitap_ekle_button1
            // 
            this.kitap_ekle_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.kitap_ekle_button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitap_ekle_button1.Location = new System.Drawing.Point(65, 236);
            this.kitap_ekle_button1.Name = "kitap_ekle_button1";
            this.kitap_ekle_button1.Size = new System.Drawing.Size(159, 61);
            this.kitap_ekle_button1.TabIndex = 10;
            this.kitap_ekle_button1.Text = "Kitap Ekle";
            this.kitap_ekle_button1.UseVisualStyleBackColor = false;
            this.kitap_ekle_button1.Click += new System.EventHandler(this.kitap_ekle_button1_Click);
            // 
            // kitap_ekle_groupBox1
            // 
            this.kitap_ekle_groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.kitap_ekle_groupBox1.Controls.Add(this.label1);
            this.kitap_ekle_groupBox1.Controls.Add(this.kitap_ekle_button1);
            this.kitap_ekle_groupBox1.Controls.Add(this.kitap_adi_textBox1);
            this.kitap_ekle_groupBox1.Controls.Add(this.kitap_stok_textBox3);
            this.kitap_ekle_groupBox1.Controls.Add(this.label2);
            this.kitap_ekle_groupBox1.Controls.Add(this.label3);
            this.kitap_ekle_groupBox1.Controls.Add(this.kitap_yazar_textBox2);
            this.kitap_ekle_groupBox1.Controls.Add(this.kitap_sayfa_textBox4);
            this.kitap_ekle_groupBox1.Controls.Add(this.label4);
            this.kitap_ekle_groupBox1.Location = new System.Drawing.Point(663, 86);
            this.kitap_ekle_groupBox1.Name = "kitap_ekle_groupBox1";
            this.kitap_ekle_groupBox1.Size = new System.Drawing.Size(276, 313);
            this.kitap_ekle_groupBox1.TabIndex = 11;
            this.kitap_ekle_groupBox1.TabStop = false;
            this.kitap_ekle_groupBox1.Enter += new System.EventHandler(this.kitap_ekle_groupBox1_Enter);
            // 
            // menu_personel_groupBox1
            // 
            this.menu_personel_groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.menu_personel_groupBox1.Controls.Add(this.uye_yonetımı_button1);
            this.menu_personel_groupBox1.Controls.Add(this.odunc_islemleri_button2);
            this.menu_personel_groupBox1.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu_personel_groupBox1.Location = new System.Drawing.Point(20, 12);
            this.menu_personel_groupBox1.Name = "menu_personel_groupBox1";
            this.menu_personel_groupBox1.Size = new System.Drawing.Size(339, 57);
            this.menu_personel_groupBox1.TabIndex = 12;
            this.menu_personel_groupBox1.TabStop = false;
            this.menu_personel_groupBox1.Text = "MENÜ";
            // 
            // uye_yonetımı_button1
            // 
            this.uye_yonetımı_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.uye_yonetımı_button1.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uye_yonetımı_button1.Location = new System.Drawing.Point(6, 14);
            this.uye_yonetımı_button1.Name = "uye_yonetımı_button1";
            this.uye_yonetımı_button1.Size = new System.Drawing.Size(164, 35);
            this.uye_yonetımı_button1.TabIndex = 13;
            this.uye_yonetımı_button1.Text = "Üye Yönetimi";
            this.uye_yonetımı_button1.UseVisualStyleBackColor = false;
            this.uye_yonetımı_button1.Click += new System.EventHandler(this.uye_yonetımı_button1_Click);
            // 
            // odunc_islemleri_button2
            // 
            this.odunc_islemleri_button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.odunc_islemleri_button2.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.odunc_islemleri_button2.Location = new System.Drawing.Point(176, 16);
            this.odunc_islemleri_button2.Name = "odunc_islemleri_button2";
            this.odunc_islemleri_button2.Size = new System.Drawing.Size(157, 35);
            this.odunc_islemleri_button2.TabIndex = 14;
            this.odunc_islemleri_button2.Text = "Ödünç İşlemleri";
            this.odunc_islemleri_button2.UseVisualStyleBackColor = false;
            this.odunc_islemleri_button2.Click += new System.EventHandler(this.odunc_islemleri_button2_Click);
            // 
            // raporlama_button3
            // 
            this.raporlama_button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.raporlama_button3.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.raporlama_button3.Location = new System.Drawing.Point(0, 12);
            this.raporlama_button3.Name = "raporlama_button3";
            this.raporlama_button3.Size = new System.Drawing.Size(149, 35);
            this.raporlama_button3.TabIndex = 15;
            this.raporlama_button3.Text = "Raporlama";
            this.raporlama_button3.UseVisualStyleBackColor = false;
            this.raporlama_button3.Click += new System.EventHandler(this.raporlama_button3_Click);
            // 
            // yazar_biyografi_button1
            // 
            this.yazar_biyografi_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.yazar_biyografi_button1.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.yazar_biyografi_button1.Location = new System.Drawing.Point(956, 14);
            this.yazar_biyografi_button1.Name = "yazar_biyografi_button1";
            this.yazar_biyografi_button1.Size = new System.Drawing.Size(200, 49);
            this.yazar_biyografi_button1.TabIndex = 16;
            this.yazar_biyografi_button1.Text = "Yazar Biyografi";
            this.yazar_biyografi_button1.UseVisualStyleBackColor = false;
            this.yazar_biyografi_button1.Click += new System.EventHandler(this.yazar_biyografi_button1_Click);
            // 
            // gunun_sozu_button1
            // 
            this.gunun_sozu_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.gunun_sozu_button1.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunun_sozu_button1.Location = new System.Drawing.Point(746, 16);
            this.gunun_sozu_button1.Name = "gunun_sozu_button1";
            this.gunun_sozu_button1.Size = new System.Drawing.Size(179, 45);
            this.gunun_sozu_button1.TabIndex = 17;
            this.gunun_sozu_button1.Text = "Günün Sözü";
            this.gunun_sozu_button1.UseVisualStyleBackColor = false;
            this.gunun_sozu_button1.Click += new System.EventHandler(this.gunun_sozu_button1_Click);
            // 
            // yonetici_groupBox1
            // 
            this.yonetici_groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.yonetici_groupBox1.Controls.Add(this.raporlama_button3);
            this.yonetici_groupBox1.Location = new System.Drawing.Point(365, 16);
            this.yonetici_groupBox1.Name = "yonetici_groupBox1";
            this.yonetici_groupBox1.Size = new System.Drawing.Size(155, 53);
            this.yonetici_groupBox1.TabIndex = 18;
            this.yonetici_groupBox1.TabStop = false;
            // 
            // kitapForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1168, 497);
            this.Controls.Add(this.yonetici_groupBox1);
            this.Controls.Add(this.gunun_sozu_button1);
            this.Controls.Add(this.yazar_biyografi_button1);
            this.Controls.Add(this.menu_personel_groupBox1);
            this.Controls.Add(this.kitap_ekle_groupBox1);
            this.Controls.Add(this.kitapdataGridView1);
            this.Name = "kitapForm";
            this.Text = "kitapForm2";
            this.Load += new System.EventHandler(this.kitapForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kitapdataGridView1)).EndInit();
            this.kitap_ekle_groupBox1.ResumeLayout(false);
            this.kitap_ekle_groupBox1.PerformLayout();
            this.menu_personel_groupBox1.ResumeLayout(false);
            this.yonetici_groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView kitapdataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox kitap_adi_textBox1;
        private System.Windows.Forms.TextBox kitap_yazar_textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox kitap_stok_textBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox kitap_sayfa_textBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button kitap_ekle_button1;
        private System.Windows.Forms.GroupBox kitap_ekle_groupBox1;
        private System.Windows.Forms.GroupBox menu_personel_groupBox1;
        private System.Windows.Forms.Button uye_yonetımı_button1;
        private System.Windows.Forms.Button odunc_islemleri_button2;
        private System.Windows.Forms.Button raporlama_button3;
        private System.Windows.Forms.Button yazar_biyografi_button1;
        private System.Windows.Forms.Button gunun_sozu_button1;
        private System.Windows.Forms.GroupBox yonetici_groupBox1;
    }
}