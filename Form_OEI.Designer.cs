namespace PISTA
{
    partial class Form_OEI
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_OEI));
            this.label52 = new System.Windows.Forms.Label();
            this.inputkliftdumpers = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.inputmumethod = new System.Windows.Forms.ComboBox();
            this.inputmuvalue = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.TimeToFullPressure = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.DelayOfSpoilers = new System.Windows.Forms.TextBox();
            this.labelNTOtoGID = new System.Windows.Forms.Label();
            this.NTOtoGID = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.NTOtoFailed = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label53 = new System.Windows.Forms.Label();
            this.inputbrakedelay = new System.Windows.Forms.TextBox();
            this.label54 = new System.Windows.Forms.Label();
            this.label48 = new System.Windows.Forms.Label();
            this.inputreactiontime = new System.Windows.Forms.TextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.infoButton1 = new System.Windows.Forms.Button();
            this.inputCDincrement = new System.Windows.Forms.TextBox();
            this.label41 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.inputpercentweight = new System.Windows.Forms.TextBox();
            this.inputTOEI = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(840, 185);
            this.label52.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(182, 32);
            this.label52.TabIndex = 27;
            this.label52.Text = "k lift dumpers";
            // 
            // inputkliftdumpers
            // 
            this.inputkliftdumpers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputkliftdumpers.Location = new System.Drawing.Point(1028, 185);
            this.inputkliftdumpers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputkliftdumpers.Name = "inputkliftdumpers";
            this.inputkliftdumpers.Size = new System.Drawing.Size(162, 38);
            this.inputkliftdumpers.TabIndex = 8;
            this.inputkliftdumpers.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(128, 45);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(717, 46);
            this.label5.TabIndex = 33;
            this.label5.Text = "Please insert all the requested values";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button1.Location = new System.Drawing.Point(2250, 288);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 142);
            this.button1.TabIndex = 14;
            this.button1.Text = "Done";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1432, 392);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(268, 32);
            this.label3.TabIndex = 34;
            this.label3.Text = "μ braking coefficient";
            // 
            // inputmumethod
            // 
            this.inputmumethod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.inputmumethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.inputmumethod.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.inputmumethod.FormattingEnabled = true;
            this.inputmumethod.Items.AddRange(new object[] {
            "ESDU 23002 dry concrete",
            "Constant value"});
            this.inputmumethod.Location = new System.Drawing.Point(1708, 390);
            this.inputmumethod.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputmumethod.Name = "inputmumethod";
            this.inputmumethod.Size = new System.Drawing.Size(396, 39);
            this.inputmumethod.TabIndex = 12;
            this.inputmumethod.SelectedIndexChanged += new System.EventHandler(this.Inputmumethod_SelectedIndexChanged);
            // 
            // inputmuvalue
            // 
            this.inputmuvalue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputmuvalue.Enabled = false;
            this.inputmuvalue.Location = new System.Drawing.Point(1708, 445);
            this.inputmuvalue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputmuvalue.Name = "inputmuvalue";
            this.inputmuvalue.Size = new System.Drawing.Size(162, 38);
            this.inputmuvalue.TabIndex = 13;
            this.inputmuvalue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1588, 445);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 32);
            this.label6.TabIndex = 37;
            this.label6.Text = "μ value:";
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(1335, 290);
            this.label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(365, 32);
            this.label.TabIndex = 39;
            this.label.Text = "Braking time to full pressure";
            // 
            // TimeToFullPressure
            // 
            this.TimeToFullPressure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TimeToFullPressure.Location = new System.Drawing.Point(1708, 285);
            this.TimeToFullPressure.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.TimeToFullPressure.Name = "TimeToFullPressure";
            this.TimeToFullPressure.Size = new System.Drawing.Size(162, 38);
            this.TimeToFullPressure.TabIndex = 11;
            this.TimeToFullPressure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1878, 290);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(28, 32);
            this.label8.TabIndex = 40;
            this.label8.Text = "s";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(745, 275);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(277, 64);
            this.label7.TabIndex = 42;
            this.label7.Text = "Transient full spoiler \r\ndeployment";
            this.label7.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // DelayOfSpoilers
            // 
            this.DelayOfSpoilers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.DelayOfSpoilers.Location = new System.Drawing.Point(1028, 285);
            this.DelayOfSpoilers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.DelayOfSpoilers.Name = "DelayOfSpoilers";
            this.DelayOfSpoilers.Size = new System.Drawing.Size(162, 38);
            this.DelayOfSpoilers.TabIndex = 9;
            this.DelayOfSpoilers.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelNTOtoGID
            // 
            this.labelNTOtoGID.AutoSize = true;
            this.labelNTOtoGID.Location = new System.Drawing.Point(68, 187);
            this.labelNTOtoGID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelNTOtoGID.Name = "labelNTOtoGID";
            this.labelNTOtoGID.Size = new System.Drawing.Size(356, 32);
            this.labelNTOtoGID.TabIndex = 44;
            this.labelNTOtoGID.Text = "Transient NTO to GID/MXR";
            // 
            // NTOtoGID
            // 
            this.NTOtoGID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NTOtoGID.Location = new System.Drawing.Point(431, 185);
            this.NTOtoGID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NTOtoGID.Name = "NTOtoGID";
            this.NTOtoGID.Size = new System.Drawing.Size(162, 38);
            this.NTOtoGID.TabIndex = 4;
            this.NTOtoGID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(108, 289);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(316, 32);
            this.label9.TabIndex = 46;
            this.label9.Text = "Transient NTO to Failed";
            // 
            // NTOtoFailed
            // 
            this.NTOtoFailed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NTOtoFailed.Location = new System.Drawing.Point(431, 287);
            this.NTOtoFailed.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NTOtoFailed.Name = "NTOtoFailed";
            this.NTOtoFailed.Size = new System.Drawing.Size(162, 38);
            this.NTOtoFailed.TabIndex = 5;
            this.NTOtoFailed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(1195, 290);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(28, 32);
            this.label10.TabIndex = 47;
            this.label10.Text = "s";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(598, 185);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 32);
            this.label11.TabIndex = 48;
            this.label11.Text = "s";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(598, 289);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(28, 32);
            this.label12.TabIndex = 49;
            this.label12.Text = "s";
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(1875, 180);
            this.label53.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(28, 32);
            this.label53.TabIndex = 58;
            this.label53.Text = "s";
            // 
            // inputbrakedelay
            // 
            this.inputbrakedelay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputbrakedelay.Location = new System.Drawing.Point(1708, 180);
            this.inputbrakedelay.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputbrakedelay.Name = "inputbrakedelay";
            this.inputbrakedelay.Size = new System.Drawing.Size(162, 38);
            this.inputbrakedelay.TabIndex = 10;
            this.inputbrakedelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.Location = new System.Drawing.Point(1320, 180);
            this.label54.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(380, 32);
            this.label54.TabIndex = 57;
            this.label54.Text = "Extra brake application delay";
            // 
            // label48
            // 
            this.label48.AutoSize = true;
            this.label48.Location = new System.Drawing.Point(598, 502);
            this.label48.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(28, 32);
            this.label48.TabIndex = 55;
            this.label48.Text = "s";
            // 
            // inputreactiontime
            // 
            this.inputreactiontime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputreactiontime.Location = new System.Drawing.Point(431, 497);
            this.inputreactiontime.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputreactiontime.Name = "inputreactiontime";
            this.inputreactiontime.Size = new System.Drawing.Size(162, 38);
            this.inputreactiontime.TabIndex = 7;
            this.inputreactiontime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Location = new System.Drawing.Point(183, 502);
            this.label47.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(241, 32);
            this.label47.TabIndex = 54;
            this.label47.Text = "Pilot reaction time";
            // 
            // infoButton1
            // 
            this.infoButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(145)))), ((int)(((byte)(222)))));
            this.infoButton1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.infoButton1.Font = new System.Drawing.Font("Century Schoolbook", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoButton1.ForeColor = System.Drawing.Color.White;
            this.infoButton1.Location = new System.Drawing.Point(143, 387);
            this.infoButton1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.infoButton1.Name = "infoButton1";
            this.infoButton1.Size = new System.Drawing.Size(40, 40);
            this.infoButton1.TabIndex = 53;
            this.infoButton1.Text = "i";
            this.infoButton1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.infoButton1.UseVisualStyleBackColor = true;
            this.infoButton1.Click += new System.EventHandler(this.infoButton1_Click);
            // 
            // inputCDincrement
            // 
            this.inputCDincrement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputCDincrement.Location = new System.Drawing.Point(431, 392);
            this.inputCDincrement.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputCDincrement.Name = "inputCDincrement";
            this.inputCDincrement.Size = new System.Drawing.Size(162, 38);
            this.inputCDincrement.TabIndex = 6;
            this.inputCDincrement.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Location = new System.Drawing.Point(188, 395);
            this.label41.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(235, 32);
            this.label41.TabIndex = 52;
            this.label41.Text = "Δ CD Windmilling";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1450, 545);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 32);
            this.label1.TabIndex = 123;
            this.label1.Text = "% weight on brake";
            // 
            // inputpercentweight
            // 
            this.inputpercentweight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputpercentweight.Location = new System.Drawing.Point(1708, 545);
            this.inputpercentweight.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputpercentweight.Name = "inputpercentweight";
            this.inputpercentweight.Size = new System.Drawing.Size(162, 38);
            this.inputpercentweight.TabIndex = 122;
            this.inputpercentweight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // inputTOEI
            //
            this.inputTOEI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputTOEI.Location = new System.Drawing.Point(431, 600);
            this.inputTOEI.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inputTOEI.Name = "inputTOEI";
            this.inputTOEI.Size = new System.Drawing.Size(162, 38);
            this.inputTOEI.TabIndex = 124;
            this.inputTOEI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // Form_OEI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(240F, 240F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(2442, 626);
            this.Controls.Add(this.inputTOEI);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.inputpercentweight);
            this.Controls.Add(this.label53);
            this.Controls.Add(this.inputbrakedelay);
            this.Controls.Add(this.label54);
            this.Controls.Add(this.label48);
            this.Controls.Add(this.inputreactiontime);
            this.Controls.Add(this.label47);
            this.Controls.Add(this.infoButton1);
            this.Controls.Add(this.inputCDincrement);
            this.Controls.Add(this.label41);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.NTOtoFailed);
            this.Controls.Add(this.labelNTOtoGID);
            this.Controls.Add(this.NTOtoGID);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.DelayOfSpoilers);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label);
            this.Controls.Add(this.TimeToFullPressure);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.inputmuvalue);
            this.Controls.Add(this.inputmumethod);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label52);
            this.Controls.Add(this.inputkliftdumpers);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "Form_OEI";
            this.Text = "OEI Turboprop";
            this.Load += new System.EventHandler(this.Form_OEI_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox inputkliftdumpers;
        public System.Windows.Forms.ComboBox inputmumethod;
        public System.Windows.Forms.TextBox inputmuvalue;
        private System.Windows.Forms.Label label;
        public System.Windows.Forms.TextBox TimeToFullPressure;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.TextBox DelayOfSpoilers;
        private System.Windows.Forms.Label labelNTOtoGID;
        public System.Windows.Forms.TextBox NTOtoGID;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.TextBox NTOtoFailed;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label53;
        public System.Windows.Forms.TextBox inputbrakedelay;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.Label label48;
        public System.Windows.Forms.TextBox inputreactiontime;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Button infoButton1;
        public System.Windows.Forms.TextBox inputCDincrement;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox inputpercentweight;
        public System.Windows.Forms.TextBox inputTOEI;
    }
}