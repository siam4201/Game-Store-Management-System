namespace Main_UI
{
    partial class Library_List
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbl_tag3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(29, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lbl_tag3
            // 
            this.lbl_tag3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(92)))), ((int)(((byte)(104)))));
            this.lbl_tag3.Font = new System.Drawing.Font("Pixelify Sans", 9.749999F, System.Drawing.FontStyle.Bold);
            this.lbl_tag3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(195)))), ((int)(((byte)(198)))));
            this.lbl_tag3.Location = new System.Drawing.Point(35, 1);
            this.lbl_tag3.Name = "lbl_tag3";
            this.lbl_tag3.Size = new System.Drawing.Size(212, 29);
            this.lbl_tag3.TabIndex = 26;
            this.lbl_tag3.Text = "Action";
            this.lbl_tag3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_tag3.Click += new System.EventHandler(this.lbl_tag3_Click);
            // 
            // Library_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(92)))), ((int)(((byte)(104)))));
            this.Controls.Add(this.lbl_tag3);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Library_List";
            this.Size = new System.Drawing.Size(265, 30);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbl_tag3;
    }
}
