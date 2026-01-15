namespace library_1
{
    partial class oduncIslemleriForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(oduncIslemleriForm));
            this.odunc_islemleri_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.odunc_kitap_isim_textBox1 = new System.Windows.Forms.TextBox();
            this.odunc_uye_mail_textBox2 = new System.Windows.Forms.TextBox();
            this.kitap_isim_label1 = new System.Windows.Forms.Label();
            this.uye_mail_label2 = new System.Windows.Forms.Label();
            this.odunc_ver_button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.odunc_islemleri_dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // odunc_islemleri_dataGridView1
            // 
            this.odunc_islemleri_dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.odunc_islemleri_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.odunc_islemleri_dataGridView1.Location = new System.Drawing.Point(22, 12);
            this.odunc_islemleri_dataGridView1.Name = "odunc_islemleri_dataGridView1";
            this.odunc_islemleri_dataGridView1.RowHeadersWidth = 51;
            this.odunc_islemleri_dataGridView1.RowTemplate.Height = 24;
            this.odunc_islemleri_dataGridView1.Size = new System.Drawing.Size(609, 379);
            this.odunc_islemleri_dataGridView1.TabIndex = 0;
            this.odunc_islemleri_dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.odunc_islemleri_dataGridView1_CellContentClick);
            // 
            // odunc_kitap_isim_textBox1
            // 
            this.odunc_kitap_isim_textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.odunc_kitap_isim_textBox1.Location = new System.Drawing.Point(774, 21);
            this.odunc_kitap_isim_textBox1.Name = "odunc_kitap_isim_textBox1";
            this.odunc_kitap_isim_textBox1.Size = new System.Drawing.Size(139, 22);
            this.odunc_kitap_isim_textBox1.TabIndex = 1;
            // 
            // odunc_uye_mail_textBox2
            // 
            this.odunc_uye_mail_textBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.odunc_uye_mail_textBox2.Location = new System.Drawing.Point(774, 60);
            this.odunc_uye_mail_textBox2.Name = "odunc_uye_mail_textBox2";
            this.odunc_uye_mail_textBox2.Size = new System.Drawing.Size(139, 22);
            this.odunc_uye_mail_textBox2.TabIndex = 2;
            // 
            // kitap_isim_label1
            // 
            this.kitap_isim_label1.AutoSize = true;
            this.kitap_isim_label1.BackColor = System.Drawing.Color.Transparent;
            this.kitap_isim_label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitap_isim_label1.Location = new System.Drawing.Point(691, 27);
            this.kitap_isim_label1.Name = "kitap_isim_label1";
            this.kitap_isim_label1.Size = new System.Drawing.Size(78, 16);
            this.kitap_isim_label1.TabIndex = 3;
            this.kitap_isim_label1.Text = "Kitap İsim:";
            this.kitap_isim_label1.Click += new System.EventHandler(this.kitap_isim_label1_Click);
            // 
            // uye_mail_label2
            // 
            this.uye_mail_label2.AutoSize = true;
            this.uye_mail_label2.BackColor = System.Drawing.Color.Transparent;
            this.uye_mail_label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.uye_mail_label2.Location = new System.Drawing.Point(697, 66);
            this.uye_mail_label2.Name = "uye_mail_label2";
            this.uye_mail_label2.Size = new System.Drawing.Size(72, 16);
            this.uye_mail_label2.TabIndex = 4;
            this.uye_mail_label2.Text = "Üye Mail:";
            // 
            // odunc_ver_button1
            // 
            this.odunc_ver_button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.odunc_ver_button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.odunc_ver_button1.Location = new System.Drawing.Point(774, 99);
            this.odunc_ver_button1.Name = "odunc_ver_button1";
            this.odunc_ver_button1.Size = new System.Drawing.Size(139, 44);
            this.odunc_ver_button1.TabIndex = 5;
            this.odunc_ver_button1.Text = "Ödünç Ver";
            this.odunc_ver_button1.UseVisualStyleBackColor = false;
            this.odunc_ver_button1.Click += new System.EventHandler(this.odunc_ver_button1_Click);
            // 
            // oduncIslemleriForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1346, 561);
            this.Controls.Add(this.odunc_ver_button1);
            this.Controls.Add(this.uye_mail_label2);
            this.Controls.Add(this.kitap_isim_label1);
            this.Controls.Add(this.odunc_uye_mail_textBox2);
            this.Controls.Add(this.odunc_kitap_isim_textBox1);
            this.Controls.Add(this.odunc_islemleri_dataGridView1);
            this.Name = "oduncIslemleriForm";
            this.Text = "oduncIslemleriForm";
            this.Load += new System.EventHandler(this.oduncIslemleriForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.odunc_islemleri_dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView odunc_islemleri_dataGridView1;
        private System.Windows.Forms.TextBox odunc_kitap_isim_textBox1;
        private System.Windows.Forms.TextBox odunc_uye_mail_textBox2;
        private System.Windows.Forms.Label kitap_isim_label1;
        private System.Windows.Forms.Label uye_mail_label2;
        private System.Windows.Forms.Button odunc_ver_button1;
    }
}