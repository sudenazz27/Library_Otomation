namespace library_1
{
    partial class raporlamaKategoriKitaplarıForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(raporlamaKategoriKitaplarıForm));
            this.raporlama_kategori_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.raporlama_kategori_dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // raporlama_kategori_dataGridView1
            // 
            this.raporlama_kategori_dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.raporlama_kategori_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.raporlama_kategori_dataGridView1.Location = new System.Drawing.Point(27, 12);
            this.raporlama_kategori_dataGridView1.Name = "raporlama_kategori_dataGridView1";
            this.raporlama_kategori_dataGridView1.RowHeadersWidth = 51;
            this.raporlama_kategori_dataGridView1.RowTemplate.Height = 24;
            this.raporlama_kategori_dataGridView1.Size = new System.Drawing.Size(417, 386);
            this.raporlama_kategori_dataGridView1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(450, 129);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(323, 269);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // raporlamaKategoriKitaplarıForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(748, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.raporlama_kategori_dataGridView1);
            this.Name = "raporlamaKategoriKitaplarıForm";
            this.Text = "raporlamaKategoriKitaplarıForm";
            this.Load += new System.EventHandler(this.raporlamaKategoriKitaplarıForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.raporlama_kategori_dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView raporlama_kategori_dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}