namespace PISTA
{
    partial class Form_Start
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Start));
            this.buttonTO = new System.Windows.Forms.Button();
            this.buttonLG = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonTO
            // 
            this.buttonTO.BackColor = System.Drawing.Color.White;
            this.buttonTO.BackgroundImage = global::PISTA.Properties.Resources.takeoff_icon;
            this.buttonTO.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.buttonTO.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTO.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTO.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonTO.Location = new System.Drawing.Point(22, 239);
            this.buttonTO.Margin = new System.Windows.Forms.Padding(1);
            this.buttonTO.Name = "buttonTO";
            this.buttonTO.Size = new System.Drawing.Size(264, 55);
            this.buttonTO.TabIndex = 0;
            this.buttonTO.UseVisualStyleBackColor = true;
            this.buttonTO.Click += new System.EventHandler(this.buttonTO_Click);
            // 
            // buttonLG
            // 
            this.buttonLG.BackColor = System.Drawing.Color.White;
            this.buttonLG.BackgroundImage = global::PISTA.Properties.Resources.landing_icon;
            this.buttonLG.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.buttonLG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonLG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLG.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLG.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonLG.Location = new System.Drawing.Point(311, 239);
            this.buttonLG.Margin = new System.Windows.Forms.Padding(1);
            this.buttonLG.Name = "buttonLG";
            this.buttonLG.Size = new System.Drawing.Size(264, 55);
            this.buttonLG.TabIndex = 5;
            this.buttonLG.UseVisualStyleBackColor = true;
            this.buttonLG.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 158);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(542, 24);
            this.label1.TabIndex = 7;
            this.label1.Text = "Performance Integration Software for Takeoff and lAnding";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PISTA.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(86, 30);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(96, 107);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Image = global::PISTA.Properties.Resources.PISTA;
            this.pictureBox2.Location = new System.Drawing.Point(180, 30);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(1);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(326, 108);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 352);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(530, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "By owning or using this software, you acknowledge that you have read and agree to" +
    " the BSD 3-Clause License";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::PISTA.Properties.Resources.license;
            this.pictureBox3.Location = new System.Drawing.Point(550, 352);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(1);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(13, 13);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 13;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // Form_Start
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(603, 379);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonLG);
            this.Controls.Add(this.buttonTO);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(1);
            this.MaximizeBox = false;
            this.Name = "Form_Start";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PISTA - Pista Integration Software for Takeoff and lAnding";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonTO;
        private System.Windows.Forms.Button buttonLG;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}