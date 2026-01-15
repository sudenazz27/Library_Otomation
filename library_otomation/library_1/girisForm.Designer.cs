namespace library_1
{
    partial class girisForm
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(girisForm));
            this.panelGlass = new System.Windows.Forms.Panel();
            this.giris_label1 = new System.Windows.Forms.Label();
            this.kullanicitextBox1 = new System.Windows.Forms.TextBox();
            this.sifretextBox2 = new System.Windows.Forms.TextBox();
            this.kullanıcılabel2 = new System.Windows.Forms.Label();
            this.sifrelabel2 = new System.Windows.Forms.Label();
            this.girisbutton1 = new System.Windows.Forms.Button();
            this.sonuc_label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelGlass.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // panelGlass
            // 
            this.panelGlass.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panelGlass.Controls.Add(this.giris_label1);
            this.panelGlass.Controls.Add(this.kullanicitextBox1);
            this.panelGlass.Controls.Add(this.sifretextBox2);
            this.panelGlass.Controls.Add(this.kullanıcılabel2);
            this.panelGlass.Controls.Add(this.sifrelabel2);
            this.panelGlass.Controls.Add(this.girisbutton1);
            this.panelGlass.Controls.Add(this.sonuc_label1);
            this.panelGlass.Location = new System.Drawing.Point(150, 75);
            this.panelGlass.Name = "panelGlass";
            this.panelGlass.Size = new System.Drawing.Size(500, 320);
            this.panelGlass.TabIndex = 0;
            this.panelGlass.Tag = "Glass";
            // 
            // giris_label1
            // 
            this.giris_label1.AutoSize = true;
            this.giris_label1.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.giris_label1.Location = new System.Drawing.Point(19, 16);
            this.giris_label1.Name = "giris_label1";
            this.giris_label1.Size = new System.Drawing.Size(462, 54);
            this.giris_label1.TabIndex = 0;
            this.giris_label1.Tag = "Title";
            this.giris_label1.Text = "RAFRAF KÜTÜPHANESİ";
            // 
            // kullanicitextBox1
            // 
            this.kullanicitextBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.kullanicitextBox1.Location = new System.Drawing.Point(200, 100);
            this.kullanicitextBox1.Name = "kullanicitextBox1";
            this.kullanicitextBox1.Size = new System.Drawing.Size(200, 22);
            this.kullanicitextBox1.TabIndex = 1;
            // 
            // sifretextBox2
            // 
            this.sifretextBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.sifretextBox2.Location = new System.Drawing.Point(200, 150);
            this.sifretextBox2.Name = "sifretextBox2";
            this.sifretextBox2.PasswordChar = '*';
            this.sifretextBox2.Size = new System.Drawing.Size(200, 22);
            this.sifretextBox2.TabIndex = 2;
            this.sifretextBox2.TextChanged += new System.EventHandler(this.sifretextBox2_TextChanged);
            // 
            // kullanıcılabel2
            // 
            this.kullanıcılabel2.AutoSize = true;
            this.kullanıcılabel2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.kullanıcılabel2.Location = new System.Drawing.Point(35, 97);
            this.kullanıcılabel2.Name = "kullanıcılabel2";
            this.kullanıcılabel2.Size = new System.Drawing.Size(132, 25);
            this.kullanıcılabel2.TabIndex = 3;
            this.kullanıcılabel2.Text = "Kullanıcı Adı :";
            // 
            // sifrelabel2
            // 
            this.sifrelabel2.AutoSize = true;
            this.sifrelabel2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.sifrelabel2.Location = new System.Drawing.Point(35, 150);
            this.sifrelabel2.Name = "sifrelabel2";
            this.sifrelabel2.Size = new System.Drawing.Size(63, 25);
            this.sifrelabel2.TabIndex = 4;
            this.sifrelabel2.Text = "Şifre :";
            // 
            // girisbutton1
            // 
            this.girisbutton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.girisbutton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.girisbutton1.Location = new System.Drawing.Point(180, 210);
            this.girisbutton1.Name = "girisbutton1";
            this.girisbutton1.Size = new System.Drawing.Size(160, 50);
            this.girisbutton1.TabIndex = 5;
            this.girisbutton1.Text = "Giriş";
            this.girisbutton1.UseVisualStyleBackColor = false;
            this.girisbutton1.Click += new System.EventHandler(this.girisbutton1_Click);
            // 
            // sonuc_label1
            // 
            this.sonuc_label1.AutoSize = true;
            this.sonuc_label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.sonuc_label1.Location = new System.Drawing.Point(150, 270);
            this.sonuc_label1.Name = "sonuc_label1";
            this.sonuc_label1.Size = new System.Drawing.Size(0, 23);
            this.sonuc_label1.TabIndex = 6;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(688, 345);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 125);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 63);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(12, 345);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(100, 125);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(44, 75);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(100, 55);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 4;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(675, 12);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(100, 70);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 5;
            this.pictureBox5.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label1.Location = new System.Drawing.Point(184, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(417, 31);
            this.label1.TabIndex = 7;
            this.label1.Tag = "Title";
            this.label1.Text = "\"RAFRAF: Kitapların buluşma noktası!\"";
            // 
            // girisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelGlass);
            this.Name = "girisForm";
            this.Text = "Library Automation - Login";
            this.Load += new System.EventHandler(this.girisForm1_Load);
            this.panelGlass.ResumeLayout(false);
            this.panelGlass.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Panel panelGlass;
        public System.Windows.Forms.Label giris_label1;
        public System.Windows.Forms.TextBox kullanicitextBox1;
        public System.Windows.Forms.TextBox sifretextBox2;
        public System.Windows.Forms.Label kullanıcılabel2;
        public System.Windows.Forms.Label sifrelabel2;
        public System.Windows.Forms.Button girisbutton1;
        public System.Windows.Forms.Label sonuc_label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        public System.Windows.Forms.Label label1;
    }
}
