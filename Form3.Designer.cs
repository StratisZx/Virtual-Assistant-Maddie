namespace Mady
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.lblTemperature = new System.Windows.Forms.Label();
            this.lbltemp = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.Waterbtn = new System.Windows.Forms.PictureBox();
            this.Modebtn = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.Exitlbl = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Waterbtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Modebtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTemperature
            // 
            this.lblTemperature.BackColor = System.Drawing.Color.SeaGreen;
            this.lblTemperature.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperature.ForeColor = System.Drawing.Color.Black;
            this.lblTemperature.Location = new System.Drawing.Point(-1, 39);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(180, 71);
            this.lblTemperature.TabIndex = 0;
            this.lblTemperature.Text = "label1";
            this.lblTemperature.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbltemp
            // 
            this.lbltemp.BackColor = System.Drawing.Color.SeaGreen;
            this.lbltemp.Font = new System.Drawing.Font("Elephant", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltemp.ForeColor = System.Drawing.Color.Black;
            this.lbltemp.Location = new System.Drawing.Point(-1, 0);
            this.lbltemp.Name = "lbltemp";
            this.lbltemp.Size = new System.Drawing.Size(180, 39);
            this.lbltemp.TabIndex = 8;
            this.lbltemp.Text = "label2";
            this.lbltemp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(59, 210);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(63, 36);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(59, 261);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(63, 36);
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(137, 169);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(48, 47);
            this.pictureBox4.TabIndex = 12;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // Waterbtn
            // 
            this.Waterbtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Waterbtn.BackgroundImage")));
            this.Waterbtn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Waterbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Waterbtn.Location = new System.Drawing.Point(137, 300);
            this.Waterbtn.Name = "Waterbtn";
            this.Waterbtn.Size = new System.Drawing.Size(48, 50);
            this.Waterbtn.TabIndex = 13;
            this.Waterbtn.TabStop = false;
            this.Waterbtn.Click += new System.EventHandler(this.Waterbtn_Click);
            // 
            // Modebtn
            // 
            this.Modebtn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Modebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Modebtn.Image = ((System.Drawing.Image)(resources.GetObject("Modebtn.Image")));
            this.Modebtn.Location = new System.Drawing.Point(212, 197);
            this.Modebtn.Name = "Modebtn";
            this.Modebtn.Size = new System.Drawing.Size(45, 49);
            this.Modebtn.TabIndex = 14;
            this.Modebtn.TabStop = false;
            this.Modebtn.Click += new System.EventHandler(this.Modebtn_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(212, 261);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(45, 45);
            this.pictureBox3.TabIndex = 15;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // Exitlbl
            // 
            this.Exitlbl.AutoSize = true;
            this.Exitlbl.BackColor = System.Drawing.Color.Brown;
            this.Exitlbl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Exitlbl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Exitlbl.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exitlbl.ForeColor = System.Drawing.Color.Black;
            this.Exitlbl.Location = new System.Drawing.Point(258, 9);
            this.Exitlbl.Name = "Exitlbl";
            this.Exitlbl.Size = new System.Drawing.Size(46, 23);
            this.Exitlbl.TabIndex = 16;
            this.Exitlbl.Text = "Exit";
            this.Exitlbl.Click += new System.EventHandler(this.Exitlbl_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lbltemp);
            this.panel1.Controls.Add(this.lblTemperature);
            this.panel1.Location = new System.Drawing.Point(73, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(184, 109);
            this.panel1.TabIndex = 17;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(316, 407);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Exitlbl);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.Modebtn);
            this.Controls.Add(this.Waterbtn);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Heating System";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Waterbtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Modebtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.Label lbltemp;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox Waterbtn;
        private System.Windows.Forms.PictureBox Modebtn;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label Exitlbl;
        private System.Windows.Forms.Panel panel1;
    }
}