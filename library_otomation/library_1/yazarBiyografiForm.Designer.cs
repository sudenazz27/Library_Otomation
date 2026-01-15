namespace library_1
{
    partial class yazarBiyografiForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yazarBiyografiForm));
            this.yazar_biyografi_richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.yazar_biyografi_label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // yazar_biyografi_richTextBox1
            // 
            this.yazar_biyografi_richTextBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.yazar_biyografi_richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.yazar_biyografi_richTextBox1.Location = new System.Drawing.Point(100, 80);
            this.yazar_biyografi_richTextBox1.Name = "yazar_biyografi_richTextBox1";
            this.yazar_biyografi_richTextBox1.ReadOnly = true;
            this.yazar_biyografi_richTextBox1.Size = new System.Drawing.Size(410, 337);
            this.yazar_biyografi_richTextBox1.TabIndex = 0;
            this.yazar_biyografi_richTextBox1.Text = "";
            // 
            // yazar_biyografi_label1
            // 
            this.yazar_biyografi_label1.AutoSize = true;
            this.yazar_biyografi_label1.BackColor = System.Drawing.Color.Transparent;
            this.yazar_biyografi_label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.yazar_biyografi_label1.Location = new System.Drawing.Point(134, 37);
            this.yazar_biyografi_label1.Name = "yazar_biyografi_label1";
            this.yazar_biyografi_label1.Size = new System.Drawing.Size(70, 25);
            this.yazar_biyografi_label1.TabIndex = 1;
            this.yazar_biyografi_label1.Text = "label1";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(499, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(12, 12);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(100, 50);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 4;
            this.pictureBox3.TabStop = false;
            // 
            // yazarBiyografiForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(611, 447);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.yazar_biyografi_label1);
            this.Controls.Add(this.yazar_biyografi_richTextBox1);
            this.Name = "yazarBiyografiForm";
            this.Text = "yazarBiyografiForm";
            this.Load += new System.EventHandler(this.yazarBiyografiForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox yazar_biyografi_richTextBox1;
        private System.Windows.Forms.Label yazar_biyografi_label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}