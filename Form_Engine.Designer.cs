namespace PISTA
{
    partial class Form_Engine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Engine));
            this.checkBoxCustomDeck = new System.Windows.Forms.CheckBox();
            this.panelCustomEngine = new System.Windows.Forms.Panel();
            this.InDISA_APR = new System.Windows.Forms.TextBox();
            this.inHeight_APR = new System.Windows.Forms.TextBox();
            this.inStaticThrust_APR = new System.Windows.Forms.TextBox();
            this.inThrust2_APR = new System.Windows.Forms.TextBox();
            this.inMach2_APR = new System.Windows.Forms.TextBox();
            this.inMach1_APR = new System.Windows.Forms.TextBox();
            this.inThrust1_APR = new System.Windows.Forms.TextBox();
            this.umHeight_REV = new System.Windows.Forms.ComboBox();
            this.umHeight_IDLE = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.inDISA_REV = new System.Windows.Forms.TextBox();
            this.inHeight_REV = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.inDISA_IDLE = new System.Windows.Forms.TextBox();
            this.inHeight_IDLE = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.umHeight_TO = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.inStaticThrust_TO = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.UpdateEngineDeck = new System.Windows.Forms.Button();
            this.label34 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.inDISA_TO = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.inHeight_TO = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.inThrust2_TO = new System.Windows.Forms.TextBox();
            this.inThrust1_TO = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.inMach2_TO = new System.Windows.Forms.TextBox();
            this.inMach1_TO = new System.Windows.Forms.TextBox();
            this.inStaticThrust_REV = new System.Windows.Forms.TextBox();
            this.inThrust2_REV = new System.Windows.Forms.TextBox();
            this.inThrust1_REV = new System.Windows.Forms.TextBox();
            this.inMach2_REV = new System.Windows.Forms.TextBox();
            this.inMach1_REV = new System.Windows.Forms.TextBox();
            this.inStaticThrust_IDLE = new System.Windows.Forms.TextBox();
            this.inThrust2_IDLE = new System.Windows.Forms.TextBox();
            this.inThrust1_IDLE = new System.Windows.Forms.TextBox();
            this.inMach2_IDLE = new System.Windows.Forms.TextBox();
            this.inMach1_IDLE = new System.Windows.Forms.TextBox();
            this.EnginePicture_TO = new System.Windows.Forms.PictureBox();
            this.inputNEngines = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.inputT0 = new System.Windows.Forms.TextBox();
            this.label45 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.EngineButton_TO = new System.Windows.Forms.Button();
            this.EngineButton_IDLE = new System.Windows.Forms.Button();
            this.EngineButton_REV = new System.Windows.Forms.Button();
            this.EnginePicture_IDLE = new System.Windows.Forms.PictureBox();
            this.EnginePicture_REV = new System.Windows.Forms.PictureBox();
            this.EnginePicture_APR = new System.Windows.Forms.PictureBox();
            this.label_TO = new System.Windows.Forms.Label();
            this.label_IDLE = new System.Windows.Forms.Label();
            this.label_REV = new System.Windows.Forms.Label();
            this.EngineButton_APR = new System.Windows.Forms.Button();
            this.label_APR = new System.Windows.Forms.Label();
            this.panelCustomEngine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_TO)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_IDLE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_REV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_APR)).BeginInit();
            this.SuspendLayout();
            // 
            // checkBoxCustomDeck
            // 
            this.checkBoxCustomDeck.AutoSize = true;
            this.checkBoxCustomDeck.Location = new System.Drawing.Point(1225, 265);
            this.checkBoxCustomDeck.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxCustomDeck.Name = "checkBoxCustomDeck";
            this.checkBoxCustomDeck.Size = new System.Drawing.Size(317, 36);
            this.checkBoxCustomDeck.TabIndex = 2;
            this.checkBoxCustomDeck.Text = "Custom Engine Deck";
            this.checkBoxCustomDeck.UseVisualStyleBackColor = true;
            this.checkBoxCustomDeck.CheckedChanged += new System.EventHandler(this.checkBoxCustomDeck_CheckedChanged);
            // 
            // panelCustomEngine
            // 
            this.panelCustomEngine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCustomEngine.Controls.Add(this.InDISA_APR);
            this.panelCustomEngine.Controls.Add(this.inHeight_APR);
            this.panelCustomEngine.Controls.Add(this.inMach2_APR);
            this.panelCustomEngine.Controls.Add(this.inMach1_APR);
            this.panelCustomEngine.Controls.Add(this.umHeight_REV);
            this.panelCustomEngine.Controls.Add(this.umHeight_IDLE);
            this.panelCustomEngine.Controls.Add(this.label13);
            this.panelCustomEngine.Controls.Add(this.inDISA_REV);
            this.panelCustomEngine.Controls.Add(this.inHeight_REV);
            this.panelCustomEngine.Controls.Add(this.label12);
            this.panelCustomEngine.Controls.Add(this.inDISA_IDLE);
            this.panelCustomEngine.Controls.Add(this.inHeight_IDLE);
            this.panelCustomEngine.Controls.Add(this.label11);
            this.panelCustomEngine.Controls.Add(this.umHeight_TO);
            this.panelCustomEngine.Controls.Add(this.label9);
            this.panelCustomEngine.Controls.Add(this.inStaticThrust_TO);
            this.panelCustomEngine.Controls.Add(this.label10);
            this.panelCustomEngine.Controls.Add(this.textBox2);
            this.panelCustomEngine.Controls.Add(this.UpdateEngineDeck);
            this.panelCustomEngine.Controls.Add(this.label34);
            this.panelCustomEngine.Controls.Add(this.label8);
            this.panelCustomEngine.Controls.Add(this.label6);
            this.panelCustomEngine.Controls.Add(this.inDISA_TO);
            this.panelCustomEngine.Controls.Add(this.label7);
            this.panelCustomEngine.Controls.Add(this.inHeight_TO);
            this.panelCustomEngine.Controls.Add(this.label5);
            this.panelCustomEngine.Controls.Add(this.label3);
            this.panelCustomEngine.Controls.Add(this.label4);
            this.panelCustomEngine.Controls.Add(this.inThrust2_TO);
            this.panelCustomEngine.Controls.Add(this.inThrust1_TO);
            this.panelCustomEngine.Controls.Add(this.label2);
            this.panelCustomEngine.Controls.Add(this.label1);
            this.panelCustomEngine.Controls.Add(this.inMach2_TO);
            this.panelCustomEngine.Controls.Add(this.inMach1_TO);
            this.panelCustomEngine.Controls.Add(this.inStaticThrust_REV);
            this.panelCustomEngine.Controls.Add(this.inThrust2_REV);
            this.panelCustomEngine.Controls.Add(this.inThrust1_REV);
            this.panelCustomEngine.Controls.Add(this.inMach2_REV);
            this.panelCustomEngine.Controls.Add(this.inMach1_REV);
            this.panelCustomEngine.Controls.Add(this.inStaticThrust_IDLE);
            this.panelCustomEngine.Controls.Add(this.inThrust2_IDLE);
            this.panelCustomEngine.Controls.Add(this.inThrust1_IDLE);
            this.panelCustomEngine.Controls.Add(this.inMach2_IDLE);
            this.panelCustomEngine.Controls.Add(this.inMach1_IDLE);
            this.panelCustomEngine.Controls.Add(this.inStaticThrust_APR);
            this.panelCustomEngine.Controls.Add(this.inThrust2_APR);
            this.panelCustomEngine.Controls.Add(this.inThrust1_APR);
            this.panelCustomEngine.Location = new System.Drawing.Point(1225, 635);
            this.panelCustomEngine.Margin = new System.Windows.Forms.Padding(2);
            this.panelCustomEngine.Name = "panelCustomEngine";
            this.panelCustomEngine.Size = new System.Drawing.Size(994, 692);
            this.panelCustomEngine.TabIndex = 1;
            this.panelCustomEngine.Visible = false;
            // 
            // InDISA_APR
            // 
            this.InDISA_APR.Location = new System.Drawing.Point(752, 94);
            this.InDISA_APR.Margin = new System.Windows.Forms.Padding(2);
            this.InDISA_APR.Name = "InDISA_APR";
            this.InDISA_APR.Size = new System.Drawing.Size(184, 38);
            this.InDISA_APR.TabIndex = 64;
            this.InDISA_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inHeight_APR
            // 
            this.inHeight_APR.Location = new System.Drawing.Point(220, 94);
            this.inHeight_APR.Margin = new System.Windows.Forms.Padding(2);
            this.inHeight_APR.Name = "inHeight_APR";
            this.inHeight_APR.Size = new System.Drawing.Size(184, 38);
            this.inHeight_APR.TabIndex = 63;
            this.inHeight_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inStaticThrust_APR
            // 
            this.inStaticThrust_APR.Location = new System.Drawing.Point(752, 273);
            this.inStaticThrust_APR.Margin = new System.Windows.Forms.Padding(2);
            this.inStaticThrust_APR.Name = "inStaticThrust_APR";
            this.inStaticThrust_APR.Size = new System.Drawing.Size(184, 38);
            this.inStaticThrust_APR.TabIndex = 60;
            this.inStaticThrust_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust2_APR
            // 
            this.inThrust2_APR.Location = new System.Drawing.Point(752, 453);
            this.inThrust2_APR.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust2_APR.Name = "inThrust2_APR";
            this.inThrust2_APR.Size = new System.Drawing.Size(184, 38);
            this.inThrust2_APR.TabIndex = 62;
            this.inThrust2_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach2_APR
            // 
            this.inMach2_APR.Location = new System.Drawing.Point(220, 454);
            this.inMach2_APR.Margin = new System.Windows.Forms.Padding(2);
            this.inMach2_APR.Name = "inMach2_APR";
            this.inMach2_APR.Size = new System.Drawing.Size(184, 38);
            this.inMach2_APR.TabIndex = 59;
            this.inMach2_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach1_APR
            // 
            this.inMach1_APR.Location = new System.Drawing.Point(220, 360);
            this.inMach1_APR.Margin = new System.Windows.Forms.Padding(2);
            this.inMach1_APR.Name = "inMach1_APR";
            this.inMach1_APR.Size = new System.Drawing.Size(184, 38);
            this.inMach1_APR.TabIndex = 58;
            this.inMach1_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust1_APR
            // 
            this.inThrust1_APR.Location = new System.Drawing.Point(752, 359);
            this.inThrust1_APR.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust1_APR.Name = "inThrust1_APR";
            this.inThrust1_APR.Size = new System.Drawing.Size(184, 38);
            this.inThrust1_APR.TabIndex = 61;
            this.inThrust1_APR.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // umHeight_REV
            // 
            this.umHeight_REV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.umHeight_REV.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.umHeight_REV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.umHeight_REV.FormattingEnabled = true;
            this.umHeight_REV.Items.AddRange(new object[] {
            "m",
            "ft"});
            this.umHeight_REV.Location = new System.Drawing.Point(412, 92);
            this.umHeight_REV.Margin = new System.Windows.Forms.Padding(2);
            this.umHeight_REV.Name = "umHeight_REV";
            this.umHeight_REV.Size = new System.Drawing.Size(112, 39);
            this.umHeight_REV.TabIndex = 57;
            this.umHeight_REV.TabStop = false;
            // 
            // umHeight_IDLE
            // 
            this.umHeight_IDLE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.umHeight_IDLE.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.umHeight_IDLE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.umHeight_IDLE.FormattingEnabled = true;
            this.umHeight_IDLE.Items.AddRange(new object[] {
            "m",
            "ft"});
            this.umHeight_IDLE.Location = new System.Drawing.Point(412, 95);
            this.umHeight_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.umHeight_IDLE.Name = "umHeight_IDLE";
            this.umHeight_IDLE.Size = new System.Drawing.Size(112, 39);
            this.umHeight_IDLE.TabIndex = 56;
            this.umHeight_IDLE.TabStop = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(945, 452);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(34, 32);
            this.label13.TabIndex = 41;
            this.label13.Text = "N";
            // 
            // inDISA_REV
            // 
            this.inDISA_REV.Location = new System.Drawing.Point(752, 95);
            this.inDISA_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inDISA_REV.Name = "inDISA_REV";
            this.inDISA_REV.Size = new System.Drawing.Size(184, 38);
            this.inDISA_REV.TabIndex = 50;
            this.inDISA_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inHeight_REV
            // 
            this.inHeight_REV.Location = new System.Drawing.Point(220, 95);
            this.inHeight_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inHeight_REV.Name = "inHeight_REV";
            this.inHeight_REV.Size = new System.Drawing.Size(184, 38);
            this.inHeight_REV.TabIndex = 49;
            this.inHeight_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(945, 360);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(34, 32);
            this.label12.TabIndex = 40;
            this.label12.Text = "N";
            // 
            // inDISA_IDLE
            // 
            this.inDISA_IDLE.Location = new System.Drawing.Point(752, 92);
            this.inDISA_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inDISA_IDLE.Name = "inDISA_IDLE";
            this.inDISA_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inDISA_IDLE.TabIndex = 43;
            this.inDISA_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inHeight_IDLE
            // 
            this.inHeight_IDLE.Location = new System.Drawing.Point(220, 92);
            this.inHeight_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inHeight_IDLE.Name = "inHeight_IDLE";
            this.inHeight_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inHeight_IDLE.TabIndex = 42;
            this.inHeight_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(945, 275);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 32);
            this.label11.TabIndex = 39;
            this.label11.Text = "N";
            // 
            // umHeight_TO
            // 
            this.umHeight_TO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.umHeight_TO.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.umHeight_TO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.umHeight_TO.FormattingEnabled = true;
            this.umHeight_TO.Items.AddRange(new object[] {
            "m",
            "ft"});
            this.umHeight_TO.Location = new System.Drawing.Point(410, 92);
            this.umHeight_TO.Margin = new System.Windows.Forms.Padding(2);
            this.umHeight_TO.Name = "umHeight_TO";
            this.umHeight_TO.Size = new System.Drawing.Size(112, 39);
            this.umHeight_TO.TabIndex = 38;
            this.umHeight_TO.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(572, 275);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(173, 32);
            this.label9.TabIndex = 19;
            this.label9.Text = "Static Thrust";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // inStaticThrust_TO
            // 
            this.inStaticThrust_TO.Location = new System.Drawing.Point(752, 272);
            this.inStaticThrust_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inStaticThrust_TO.Name = "inStaticThrust_TO";
            this.inStaticThrust_TO.Size = new System.Drawing.Size(184, 38);
            this.inStaticThrust_TO.TabIndex = 6;
            this.inStaticThrust_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.inStaticThrust_TO.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(132, 275);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 32);
            this.label10.TabIndex = 17;
            this.label10.Text = "Mach";
            // 
            // textBox2
            // 
            this.textBox2.Cursor = System.Windows.Forms.Cursors.Default;
            this.textBox2.Enabled = false;
            this.textBox2.Location = new System.Drawing.Point(220, 272);
            this.textBox2.Margin = new System.Windows.Forms.Padding(2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(184, 38);
            this.textBox2.TabIndex = 16;
            this.textBox2.Text = "0";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // UpdateEngineDeck
            // 
            this.UpdateEngineDeck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.UpdateEngineDeck.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateEngineDeck.Location = new System.Drawing.Point(220, 572);
            this.UpdateEngineDeck.Margin = new System.Windows.Forms.Padding(2);
            this.UpdateEngineDeck.Name = "UpdateEngineDeck";
            this.UpdateEngineDeck.Size = new System.Drawing.Size(525, 80);
            this.UpdateEngineDeck.TabIndex = 11;
            this.UpdateEngineDeck.Tag = "TO";
            this.UpdateEngineDeck.Text = "Update Engine Deck";
            this.UpdateEngineDeck.UseVisualStyleBackColor = false;
            this.UpdateEngineDeck.Click += new System.EventHandler(this.buttonUpdateEngine);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(945, 100);
            this.label34.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(45, 32);
            this.label34.TabIndex = 33;
            this.label34.Text = "°C";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(35, 202);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(184, 32);
            this.label8.TabIndex = 13;
            this.label8.Text = "Input Values";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(660, 98);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 32);
            this.label6.TabIndex = 12;
            this.label6.Text = "Δ ISA";
            // 
            // inDISA_TO
            // 
            this.inDISA_TO.Location = new System.Drawing.Point(752, 92);
            this.inDISA_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inDISA_TO.Name = "inDISA_TO";
            this.inDISA_TO.Size = new System.Drawing.Size(184, 38);
            this.inDISA_TO.TabIndex = 5;
            this.inDISA_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(118, 98);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 32);
            this.label7.TabIndex = 10;
            this.label7.Text = "Height";
            // 
            // inHeight_TO
            // 
            this.inHeight_TO.Location = new System.Drawing.Point(220, 92);
            this.inHeight_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inHeight_TO.Name = "inHeight_TO";
            this.inHeight_TO.Size = new System.Drawing.Size(184, 38);
            this.inHeight_TO.TabIndex = 3;
            this.inHeight_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 25);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(221, 32);
            this.label5.TabIndex = 8;
            this.label5.Text = "Atm Conditions";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(555, 455);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(191, 32);
            this.label3.TabIndex = 7;
            this.label3.Text = "Value2 Thrsut";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(555, 360);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(191, 32);
            this.label4.TabIndex = 6;
            this.label4.Text = "Value1 Thrust";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // inThrust2_TO
            // 
            this.inThrust2_TO.Location = new System.Drawing.Point(752, 452);
            this.inThrust2_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust2_TO.Name = "inThrust2_TO";
            this.inThrust2_TO.Size = new System.Drawing.Size(184, 38);
            this.inThrust2_TO.TabIndex = 10;
            this.inThrust2_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust1_TO
            // 
            this.inThrust1_TO.Location = new System.Drawing.Point(752, 358);
            this.inThrust1_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust1_TO.Name = "inThrust1_TO";
            this.inThrust1_TO.Size = new System.Drawing.Size(184, 38);
            this.inThrust1_TO.TabIndex = 8;
            this.inThrust1_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 455);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 32);
            this.label2.TabIndex = 3;
            this.label2.Text = "Value2 Mach";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 360);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Value1 Mach";
            // 
            // inMach2_TO
            // 
            this.inMach2_TO.Location = new System.Drawing.Point(220, 452);
            this.inMach2_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inMach2_TO.Name = "inMach2_TO";
            this.inMach2_TO.Size = new System.Drawing.Size(184, 38);
            this.inMach2_TO.TabIndex = 9;
            this.inMach2_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach1_TO
            // 
            this.inMach1_TO.Location = new System.Drawing.Point(220, 358);
            this.inMach1_TO.Margin = new System.Windows.Forms.Padding(2);
            this.inMach1_TO.Name = "inMach1_TO";
            this.inMach1_TO.Size = new System.Drawing.Size(184, 38);
            this.inMach1_TO.TabIndex = 7;
            this.inMach1_TO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inStaticThrust_REV
            // 
            this.inStaticThrust_REV.Location = new System.Drawing.Point(752, 275);
            this.inStaticThrust_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inStaticThrust_REV.Name = "inStaticThrust_REV";
            this.inStaticThrust_REV.Size = new System.Drawing.Size(184, 38);
            this.inStaticThrust_REV.TabIndex = 51;
            this.inStaticThrust_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust2_REV
            // 
            this.inThrust2_REV.Location = new System.Drawing.Point(752, 455);
            this.inThrust2_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust2_REV.Name = "inThrust2_REV";
            this.inThrust2_REV.Size = new System.Drawing.Size(184, 38);
            this.inThrust2_REV.TabIndex = 55;
            this.inThrust2_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust1_REV
            // 
            this.inThrust1_REV.Location = new System.Drawing.Point(752, 360);
            this.inThrust1_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust1_REV.Name = "inThrust1_REV";
            this.inThrust1_REV.Size = new System.Drawing.Size(184, 38);
            this.inThrust1_REV.TabIndex = 53;
            this.inThrust1_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach2_REV
            // 
            this.inMach2_REV.Location = new System.Drawing.Point(220, 455);
            this.inMach2_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inMach2_REV.Name = "inMach2_REV";
            this.inMach2_REV.Size = new System.Drawing.Size(184, 38);
            this.inMach2_REV.TabIndex = 54;
            this.inMach2_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach1_REV
            // 
            this.inMach1_REV.Location = new System.Drawing.Point(220, 360);
            this.inMach1_REV.Margin = new System.Windows.Forms.Padding(2);
            this.inMach1_REV.Name = "inMach1_REV";
            this.inMach1_REV.Size = new System.Drawing.Size(184, 38);
            this.inMach1_REV.TabIndex = 52;
            this.inMach1_REV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inStaticThrust_IDLE
            // 
            this.inStaticThrust_IDLE.Location = new System.Drawing.Point(752, 272);
            this.inStaticThrust_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inStaticThrust_IDLE.Name = "inStaticThrust_IDLE";
            this.inStaticThrust_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inStaticThrust_IDLE.TabIndex = 44;
            this.inStaticThrust_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust2_IDLE
            // 
            this.inThrust2_IDLE.Location = new System.Drawing.Point(752, 452);
            this.inThrust2_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust2_IDLE.Name = "inThrust2_IDLE";
            this.inThrust2_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inThrust2_IDLE.TabIndex = 48;
            this.inThrust2_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inThrust1_IDLE
            // 
            this.inThrust1_IDLE.Location = new System.Drawing.Point(752, 358);
            this.inThrust1_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inThrust1_IDLE.Name = "inThrust1_IDLE";
            this.inThrust1_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inThrust1_IDLE.TabIndex = 46;
            this.inThrust1_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach2_IDLE
            // 
            this.inMach2_IDLE.Location = new System.Drawing.Point(220, 452);
            this.inMach2_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inMach2_IDLE.Name = "inMach2_IDLE";
            this.inMach2_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inMach2_IDLE.TabIndex = 47;
            this.inMach2_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // inMach1_IDLE
            // 
            this.inMach1_IDLE.Location = new System.Drawing.Point(220, 358);
            this.inMach1_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.inMach1_IDLE.Name = "inMach1_IDLE";
            this.inMach1_IDLE.Size = new System.Drawing.Size(184, 38);
            this.inMach1_IDLE.TabIndex = 45;
            this.inMach1_IDLE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // EnginePicture_TO
            // 
            this.EnginePicture_TO.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.EnginePicture_TO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.EnginePicture_TO.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EnginePicture_TO.InitialImage = null;
            this.EnginePicture_TO.Location = new System.Drawing.Point(60, 635);
            this.EnginePicture_TO.Margin = new System.Windows.Forms.Padding(2);
            this.EnginePicture_TO.Name = "EnginePicture_TO";
            this.EnginePicture_TO.Size = new System.Drawing.Size(1074, 692);
            this.EnginePicture_TO.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.EnginePicture_TO.TabIndex = 19;
            this.EnginePicture_TO.TabStop = false;
            this.EnginePicture_TO.Visible = false;
            this.EnginePicture_TO.Click += new System.EventHandler(this.EnginePicture_TO_Click);
            // 
            // inputNEngines
            // 
            this.inputNEngines.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputNEngines.Location = new System.Drawing.Point(2055, 138);
            this.inputNEngines.Margin = new System.Windows.Forms.Padding(2);
            this.inputNEngines.Name = "inputNEngines";
            this.inputNEngines.Size = new System.Drawing.Size(162, 38);
            this.inputNEngines.TabIndex = 1;
            this.inputNEngines.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(1798, 140);
            this.label29.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(253, 32);
            this.label29.TabIndex = 37;
            this.label29.Text = "Number of engines";
            // 
            // inputT0
            // 
            this.inputT0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputT0.Location = new System.Drawing.Point(1530, 135);
            this.inputT0.Margin = new System.Windows.Forms.Padding(2);
            this.inputT0.Name = "inputT0";
            this.inputT0.Size = new System.Drawing.Size(162, 38);
            this.inputT0.TabIndex = 0;
            this.inputT0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Location = new System.Drawing.Point(1192, 140);
            this.label45.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(333, 32);
            this.label45.TabIndex = 34;
            this.label45.Text = " T0 Single Engine ISA SL\r\n";
            this.label45.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Location = new System.Drawing.Point(1700, 138);
            this.label44.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(34, 32);
            this.label44.TabIndex = 36;
            this.label44.Text = "N";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(2350, 578);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 142);
            this.button2.TabIndex = 12;
            this.button2.Text = "Done";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // EngineButton_TO
            // 
            this.EngineButton_TO.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.EngineButton_TO.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EngineButton_TO.Location = new System.Drawing.Point(62, 348);
            this.EngineButton_TO.Margin = new System.Windows.Forms.Padding(2);
            this.EngineButton_TO.Name = "EngineButton_TO";
            this.EngineButton_TO.Size = new System.Drawing.Size(405, 135);
            this.EngineButton_TO.TabIndex = 38;
            this.EngineButton_TO.Text = "Max Takeoff Rating";
            this.EngineButton_TO.UseVisualStyleBackColor = true;
            this.EngineButton_TO.Visible = false;
            this.EngineButton_TO.Click += new System.EventHandler(this.EngineButton_TO_Click);
            // 
            // EngineButton_IDLE
            // 
            this.EngineButton_IDLE.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.EngineButton_IDLE.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EngineButton_IDLE.Location = new System.Drawing.Point(810, 348);
            this.EngineButton_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.EngineButton_IDLE.Name = "EngineButton_IDLE";
            this.EngineButton_IDLE.Size = new System.Drawing.Size(672, 135);
            this.EngineButton_IDLE.TabIndex = 39;
            this.EngineButton_IDLE.Text = "Ground Idle Rating";
            this.EngineButton_IDLE.UseVisualStyleBackColor = true;
            this.EngineButton_IDLE.Visible = false;
            this.EngineButton_IDLE.Click += new System.EventHandler(this.EngineButton_IDLE_Click);
            // 
            // EngineButton_REV
            // 
            this.EngineButton_REV.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.EngineButton_REV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EngineButton_REV.Location = new System.Drawing.Point(1545, 348);
            this.EngineButton_REV.Margin = new System.Windows.Forms.Padding(2);
            this.EngineButton_REV.Name = "EngineButton_REV";
            this.EngineButton_REV.Size = new System.Drawing.Size(672, 135);
            this.EngineButton_REV.TabIndex = 40;
            this.EngineButton_REV.Text = "Max Reverse Rating";
            this.EngineButton_REV.UseVisualStyleBackColor = true;
            this.EngineButton_REV.Visible = false;
            this.EngineButton_REV.Click += new System.EventHandler(this.EngineButton_REV_Click);
            // 
            // EnginePicture_IDLE
            // 
            this.EnginePicture_IDLE.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.EnginePicture_IDLE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.EnginePicture_IDLE.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EnginePicture_IDLE.InitialImage = null;
            this.EnginePicture_IDLE.Location = new System.Drawing.Point(60, 635);
            this.EnginePicture_IDLE.Margin = new System.Windows.Forms.Padding(2);
            this.EnginePicture_IDLE.Name = "EnginePicture_IDLE";
            this.EnginePicture_IDLE.Size = new System.Drawing.Size(1074, 692);
            this.EnginePicture_IDLE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.EnginePicture_IDLE.TabIndex = 41;
            this.EnginePicture_IDLE.TabStop = false;
            this.EnginePicture_IDLE.Visible = false;
            this.EnginePicture_IDLE.Click += new System.EventHandler(this.EnginePicture_IDLE_Click);
            // 
            // EnginePicture_REV
            // 
            this.EnginePicture_REV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.EnginePicture_REV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.EnginePicture_REV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EnginePicture_REV.InitialImage = null;
            this.EnginePicture_REV.Location = new System.Drawing.Point(60, 635);
            this.EnginePicture_REV.Margin = new System.Windows.Forms.Padding(2);
            this.EnginePicture_REV.Name = "EnginePicture_REV";
            this.EnginePicture_REV.Size = new System.Drawing.Size(1074, 692);
            this.EnginePicture_REV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.EnginePicture_REV.TabIndex = 42;
            this.EnginePicture_REV.TabStop = false;
            this.EnginePicture_REV.Visible = false;
            this.EnginePicture_REV.Click += new System.EventHandler(this.EnginePicture_REV_Click);
            //
            // EnginePicture_APR
            //
            this.EnginePicture_APR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.EnginePicture_APR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.EnginePicture_APR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EnginePicture_APR.InitialImage = null;
            this.EnginePicture_APR.Location = new System.Drawing.Point(60, 635);
            this.EnginePicture_APR.Margin = new System.Windows.Forms.Padding(2);
            this.EnginePicture_APR.Name = "EnginePicture_APR";
            this.EnginePicture_APR.Size = new System.Drawing.Size(1074, 692);
            this.EnginePicture_APR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.EnginePicture_APR.TabIndex = 43;
            this.EnginePicture_APR.TabStop = false;
            this.EnginePicture_APR.Visible = false;
            //
            // label_TO
            // 
            this.label_TO.AutoSize = true;
            this.label_TO.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_TO.Location = new System.Drawing.Point(852, 552);
            this.label_TO.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_TO.Name = "label_TO";
            this.label_TO.Size = new System.Drawing.Size(611, 76);
            this.label_TO.TabIndex = 43;
            this.label_TO.Text = "Max Takeoff Rating";
            // 
            // label_IDLE
            // 
            this.label_IDLE.AutoSize = true;
            this.label_IDLE.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_IDLE.Location = new System.Drawing.Point(865, 552);
            this.label_IDLE.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_IDLE.Name = "label_IDLE";
            this.label_IDLE.Size = new System.Drawing.Size(589, 76);
            this.label_IDLE.TabIndex = 44;
            this.label_IDLE.Text = "Ground Idle Rating";
            this.label_IDLE.Visible = false;
            // 
            // label_REV
            // 
            this.label_REV.AutoSize = true;
            this.label_REV.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_REV.Location = new System.Drawing.Point(845, 552);
            this.label_REV.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_REV.Name = "label_REV";
            this.label_REV.Size = new System.Drawing.Size(636, 76);
            this.label_REV.TabIndex = 45;
            this.label_REV.Text = "Max Reverse Rating";
            this.label_REV.Visible = false;
            // 
            // EngineButton_APR
            // 
            this.EngineButton_APR.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.EngineButton_APR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EngineButton_APR.Location = new System.Drawing.Point(480, 348);
            this.EngineButton_APR.Margin = new System.Windows.Forms.Padding(2);
            this.EngineButton_APR.Name = "EngineButton_APR";
            this.EngineButton_APR.Size = new System.Drawing.Size(213, 135);
            this.EngineButton_APR.TabIndex = 46;
            this.EngineButton_APR.Text = "APR";
            this.EngineButton_APR.UseVisualStyleBackColor = true;
            this.EngineButton_APR.Visible = false;
            // 
            // label_APR
            // 
            this.label_APR.AutoSize = true;
            this.label_APR.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.1F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_APR.Location = new System.Drawing.Point(759, 552);
            this.label_APR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label_APR.Name = "label_APR";
            this.label_APR.Size = new System.Drawing.Size(804, 76);
            this.label_APR.TabIndex = 47;
            this.label_APR.Text = "Automatic Power Reserve";
            this.label_APR.Visible = false;
            // 
            // Form_Engine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(240F, 240F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(2557, 1380);
            this.Controls.Add(this.label_APR);
            this.Controls.Add(this.EngineButton_APR);
            this.Controls.Add(this.label_REV);
            this.Controls.Add(this.label_IDLE);
            this.Controls.Add(this.label_TO);
            this.Controls.Add(this.EnginePicture_APR);
            this.Controls.Add(this.EnginePicture_REV);
            this.Controls.Add(this.EnginePicture_IDLE);
            this.Controls.Add(this.EngineButton_REV);
            this.Controls.Add(this.EngineButton_IDLE);
            this.Controls.Add(this.EngineButton_TO);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.inputNEngines);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.inputT0);
            this.Controls.Add(this.label45);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.EnginePicture_TO);
            this.Controls.Add(this.panelCustomEngine);
            this.Controls.Add(this.checkBoxCustomDeck);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "Form_Engine";
            this.Text = "Engine";
            this.Load += new System.EventHandler(this.Form_Propulsion_Load);
            this.panelCustomEngine.ResumeLayout(false);
            this.panelCustomEngine.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_TO)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_IDLE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_REV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnginePicture_APR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelCustomEngine;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button UpdateEngineDeck;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.PictureBox EnginePicture_TO;
        private System.Windows.Forms.Label label34;
        public System.Windows.Forms.TextBox inputNEngines;
        private System.Windows.Forms.Label label29;
        public System.Windows.Forms.TextBox inputT0;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox umHeight_TO;
        public System.Windows.Forms.TextBox inHeight_TO;
        public System.Windows.Forms.TextBox inMach2_TO;
        public System.Windows.Forms.TextBox inMach1_TO;
        public System.Windows.Forms.TextBox inThrust2_TO;
        public System.Windows.Forms.TextBox inThrust1_TO;
        public System.Windows.Forms.TextBox inDISA_TO;
        public System.Windows.Forms.TextBox inStaticThrust_TO;
        public System.Windows.Forms.CheckBox checkBoxCustomDeck;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button EngineButton_TO;
        private System.Windows.Forms.Button EngineButton_IDLE;
        private System.Windows.Forms.Button EngineButton_REV;
        public System.Windows.Forms.TextBox inStaticThrust_IDLE;
        public System.Windows.Forms.TextBox inDISA_IDLE;
        public System.Windows.Forms.TextBox inHeight_IDLE;
        public System.Windows.Forms.TextBox inThrust2_IDLE;
        public System.Windows.Forms.TextBox inThrust1_IDLE;
        public System.Windows.Forms.TextBox inMach2_IDLE;
        public System.Windows.Forms.TextBox inMach1_IDLE;
        public System.Windows.Forms.TextBox inStaticThrust_REV;
        public System.Windows.Forms.TextBox inDISA_REV;
        public System.Windows.Forms.TextBox inHeight_REV;
        public System.Windows.Forms.TextBox inThrust2_REV;
        public System.Windows.Forms.TextBox inThrust1_REV;
        public System.Windows.Forms.TextBox inMach2_REV;
        public System.Windows.Forms.TextBox inMach1_REV;
        private System.Windows.Forms.PictureBox EnginePicture_IDLE;
        private System.Windows.Forms.PictureBox EnginePicture_REV;
        private System.Windows.Forms.ComboBox umHeight_REV;
        private System.Windows.Forms.ComboBox umHeight_IDLE;
        private System.Windows.Forms.Label label_TO;
        private System.Windows.Forms.Label label_IDLE;
        private System.Windows.Forms.Label label_REV;
        private System.Windows.Forms.Button EngineButton_APR;
        private System.Windows.Forms.Label label_APR;
        public System.Windows.Forms.TextBox inStaticThrust_APR;
        public System.Windows.Forms.TextBox inThrust2_APR;
        public System.Windows.Forms.TextBox inMach2_APR;
        public System.Windows.Forms.TextBox inMach1_APR;
        public System.Windows.Forms.TextBox inThrust1_APR;
        public System.Windows.Forms.TextBox InDISA_APR;
        public System.Windows.Forms.TextBox inHeight_APR;
        private System.Windows.Forms.PictureBox EnginePicture_APR;
    }
}