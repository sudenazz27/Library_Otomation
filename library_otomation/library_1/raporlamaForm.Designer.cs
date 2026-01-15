namespace library_1
{
    partial class raporlamaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(raporlamaForm));
            this.raporlama_en_cok_alinan_kitaplar_button1 = new System.Windows.Forms.Button();
            this.raporlama_kategori_button3 = new System.Windows.Forms.Button();
            this.raporlama_geciker_kitaplar_Button2 = new System.Windows.Forms.Button();
            this.raporlama_aktiflik_button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // raporlama_en_cok_alinan_kitaplar_button1
            // 
            this.raporlama_en_cok_alinan_kitaplar_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.raporlama_en_cok_alinan_kitaplar_button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.raporlama_en_cok_alinan_kitaplar_button1.Location = new System.Drawing.Point(525, 87);
            this.raporlama_en_cok_alinan_kitaplar_button1.Name = "raporlama_en_cok_alinan_kitaplar_button1";
            this.raporlama_en_cok_alinan_kitaplar_button1.Size = new System.Drawing.Size(239, 56);
            this.raporlama_en_cok_alinan_kitaplar_button1.TabIndex = 0;
            this.raporlama_en_cok_alinan_kitaplar_button1.Text = "En Çok Alınan Kitaplar";
            this.raporlama_en_cok_alinan_kitaplar_button1.UseVisualStyleBackColor = false;
            this.raporlama_en_cok_alinan_kitaplar_button1.Click += new System.EventHandler(this.raporlama_en_cok_alinan_kitaplar_button1_Click);
            // 
            // raporlama_kategori_button3
            // 
            this.raporlama_kategori_button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.raporlama_kategori_button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.raporlama_kategori_button3.Location = new System.Drawing.Point(235, 255);
            this.raporlama_kategori_button3.Name = "raporlama_kategori_button3";
            this.raporlama_kategori_button3.Size = new System.Drawing.Size(239, 53);
            this.raporlama_kategori_button3.TabIndex = 1;
            this.raporlama_kategori_button3.Text = "Kategori Bazlı Kitaplar";
            this.raporlama_kategori_button3.UseVisualStyleBackColor = false;
            this.raporlama_kategori_button3.Click += new System.EventHandler(this.raporlama_kategori_button3_Click);
            // 
            // raporlama_geciker_kitaplar_Button2
            // 
            this.raporlama_geciker_kitaplar_Button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.raporlama_geciker_kitaplar_Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.raporlama_geciker_kitaplar_Button2.Location = new System.Drawing.Point(363, 171);
            this.raporlama_geciker_kitaplar_Button2.Name = "raporlama_geciker_kitaplar_Button2";
            this.raporlama_geciker_kitaplar_Button2.Size = new System.Drawing.Size(239, 56);
            this.raporlama_geciker_kitaplar_Button2.TabIndex = 2;
            this.raporlama_geciker_kitaplar_Button2.Text = "Geciken Kitaplar";
            this.raporlama_geciker_kitaplar_Button2.UseVisualStyleBackColor = false;
            this.raporlama_geciker_kitaplar_Button2.Click += new System.EventHandler(this.raporlama_geciker_kitaplar_Button2_Click);
            // 
            // raporlama_aktiflik_button1
            // 
            this.raporlama_aktiflik_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.raporlama_aktiflik_button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.raporlama_aktiflik_button1.Location = new System.Drawing.Point(56, 335);
            this.raporlama_aktiflik_button1.Name = "raporlama_aktiflik_button1";
            this.raporlama_aktiflik_button1.Size = new System.Drawing.Size(239, 52);
            this.raporlama_aktiflik_button1.TabIndex = 3;
            this.raporlama_aktiflik_button1.Text = "Üye Aktifliği";
            this.raporlama_aktiflik_button1.UseVisualStyleBackColor = false;
            this.raporlama_aktiflik_button1.Click += new System.EventHandler(this.raporlama_aktiflik_button1_Click);
            // 
            // raporlamaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(776, 417);
            this.Controls.Add(this.raporlama_aktiflik_button1);
            this.Controls.Add(this.raporlama_geciker_kitaplar_Button2);
            this.Controls.Add(this.raporlama_kategori_button3);
            this.Controls.Add(this.raporlama_en_cok_alinan_kitaplar_button1);
            this.Name = "raporlamaForm";
            this.Text = "raporlamaForm";
            this.Load += new System.EventHandler(this.raporlamaForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button raporlama_en_cok_alinan_kitaplar_button1;
        private System.Windows.Forms.Button raporlama_kategori_button3;
        private System.Windows.Forms.Button raporlama_geciker_kitaplar_Button2;
        private System.Windows.Forms.Button raporlama_aktiflik_button1;
    }
}