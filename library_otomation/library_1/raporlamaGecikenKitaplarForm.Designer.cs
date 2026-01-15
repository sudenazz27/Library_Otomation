namespace library_1
{
    partial class raporlamaGecikenKitaplarForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(raporlamaGecikenKitaplarForm));
            this.raporlama_geciken_dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.raporlama_geciken_dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // raporlama_geciken_dataGridView1
            // 
            this.raporlama_geciken_dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.raporlama_geciken_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.raporlama_geciken_dataGridView1.Location = new System.Drawing.Point(127, 108);
            this.raporlama_geciken_dataGridView1.Name = "raporlama_geciken_dataGridView1";
            this.raporlama_geciken_dataGridView1.RowHeadersWidth = 51;
            this.raporlama_geciken_dataGridView1.RowTemplate.Height = 24;
            this.raporlama_geciken_dataGridView1.Size = new System.Drawing.Size(543, 239);
            this.raporlama_geciken_dataGridView1.TabIndex = 0;
            // 
            // raporlamaGecikenKitaplarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(749, 450);
            this.Controls.Add(this.raporlama_geciken_dataGridView1);
            this.Name = "raporlamaGecikenKitaplarForm";
            this.Text = "raporlamaGecikenKitaplarForm";
            this.Load += new System.EventHandler(this.raporlamaGecikenKitaplarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.raporlama_geciken_dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView raporlama_geciken_dataGridView1;
    }
}