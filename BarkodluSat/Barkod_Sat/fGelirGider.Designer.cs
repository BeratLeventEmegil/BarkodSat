namespace BarkodSat
{
    partial class fGelirGider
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
            this.lGelirGider = new BarkodSat.lSandart();
            this.cmbOdemeTuru = new System.Windows.Forms.ComboBox();
            this.lSandart2 = new BarkodSat.lSandart();
            this.lSandart3 = new BarkodSat.lSandart();
            this.lSandart4 = new BarkodSat.lSandart();
            this.tAçıklama = new BarkodSat.tStandart();
            this.lSandart5 = new BarkodSat.lSandart();
            this.dateTarih = new System.Windows.Forms.DateTimePicker();
            this.lSandart6 = new BarkodSat.lSandart();
            this.bEkle = new BarkodSat.bStandart();
            this.tNakit = new BarkodSat.tNumeric();
            this.tKart = new BarkodSat.tNumeric();
            this.SuspendLayout();
            // 
            // lGelirGider
            // 
            this.lGelirGider.AutoSize = true;
            this.lGelirGider.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lGelirGider.ForeColor = System.Drawing.Color.Black;
            this.lGelirGider.Location = new System.Drawing.Point(12, 9);
            this.lGelirGider.Name = "lGelirGider";
            this.lGelirGider.Size = new System.Drawing.Size(90, 25);
            this.lGelirGider.TabIndex = 0;
            this.lGelirGider.Text = "lStandart";
            // 
            // cmbOdemeTuru
            // 
            this.cmbOdemeTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTuru.FormattingEnabled = true;
            this.cmbOdemeTuru.Items.AddRange(new object[] {
            "Nakit",
            "Kart",
            "Nakit-Kart"});
            this.cmbOdemeTuru.Location = new System.Drawing.Point(17, 99);
            this.cmbOdemeTuru.Name = "cmbOdemeTuru";
            this.cmbOdemeTuru.Size = new System.Drawing.Size(295, 24);
            this.cmbOdemeTuru.TabIndex = 0;
            this.cmbOdemeTuru.SelectedIndexChanged += new System.EventHandler(this.cmbOdemeTuru_SelectedIndexChanged);
            // 
            // lSandart2
            // 
            this.lSandart2.AutoSize = true;
            this.lSandart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart2.ForeColor = System.Drawing.Color.Black;
            this.lSandart2.Location = new System.Drawing.Point(12, 71);
            this.lSandart2.Name = "lSandart2";
            this.lSandart2.Size = new System.Drawing.Size(123, 25);
            this.lSandart2.TabIndex = 3;
            this.lSandart2.Text = "Ödeme Türü";
            // 
            // lSandart3
            // 
            this.lSandart3.AutoSize = true;
            this.lSandart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart3.ForeColor = System.Drawing.Color.Black;
            this.lSandart3.Location = new System.Drawing.Point(12, 148);
            this.lSandart3.Name = "lSandart3";
            this.lSandart3.Size = new System.Drawing.Size(56, 25);
            this.lSandart3.TabIndex = 6;
            this.lSandart3.Text = "Nakit";
            // 
            // lSandart4
            // 
            this.lSandart4.AutoSize = true;
            this.lSandart4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart4.ForeColor = System.Drawing.Color.Black;
            this.lSandart4.Location = new System.Drawing.Point(180, 148);
            this.lSandart4.Name = "lSandart4";
            this.lSandart4.Size = new System.Drawing.Size(48, 25);
            this.lSandart4.TabIndex = 7;
            this.lSandart4.Text = "Kart";
            // 
            // tAçıklama
            // 
            this.tAçıklama.BackColor = System.Drawing.Color.White;
            this.tAçıklama.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tAçıklama.Location = new System.Drawing.Point(17, 257);
            this.tAçıklama.Multiline = true;
            this.tAçıklama.Name = "tAçıklama";
            this.tAçıklama.Size = new System.Drawing.Size(295, 107);
            this.tAçıklama.TabIndex = 3;
            // 
            // lSandart5
            // 
            this.lSandart5.AutoSize = true;
            this.lSandart5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart5.ForeColor = System.Drawing.Color.Black;
            this.lSandart5.Location = new System.Drawing.Point(12, 229);
            this.lSandart5.Name = "lSandart5";
            this.lSandart5.Size = new System.Drawing.Size(92, 25);
            this.lSandart5.TabIndex = 9;
            this.lSandart5.Text = "Açıklama";
            // 
            // dateTarih
            // 
            this.dateTarih.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTarih.Location = new System.Drawing.Point(17, 418);
            this.dateTarih.Name = "dateTarih";
            this.dateTarih.Size = new System.Drawing.Size(295, 24);
            this.dateTarih.TabIndex = 4;
            // 
            // lSandart6
            // 
            this.lSandart6.AutoSize = true;
            this.lSandart6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart6.ForeColor = System.Drawing.Color.Black;
            this.lSandart6.Location = new System.Drawing.Point(12, 390);
            this.lSandart6.Name = "lSandart6";
            this.lSandart6.Size = new System.Drawing.Size(57, 25);
            this.lSandart6.TabIndex = 11;
            this.lSandart6.Text = "Tarih";
            // 
            // bEkle
            // 
            this.bEkle.BackColor = System.Drawing.Color.Tomato;
            this.bEkle.FlatAppearance.BorderColor = System.Drawing.Color.Tomato;
            this.bEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bEkle.ForeColor = System.Drawing.Color.White;
            this.bEkle.Location = new System.Drawing.Point(182, 446);
            this.bEkle.Margin = new System.Windows.Forms.Padding(1);
            this.bEkle.Name = "bEkle";
            this.bEkle.Size = new System.Drawing.Size(130, 75);
            this.bEkle.TabIndex = 5;
            this.bEkle.Text = "Ekle";
            this.bEkle.UseVisualStyleBackColor = false;
            this.bEkle.Click += new System.EventHandler(this.bEkle_Click);
            // 
            // tNakit
            // 
            this.tNakit.BackColor = System.Drawing.Color.White;
            this.tNakit.Enabled = false;
            this.tNakit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tNakit.Location = new System.Drawing.Point(17, 176);
            this.tNakit.Name = "tNakit";
            this.tNakit.Size = new System.Drawing.Size(140, 30);
            this.tNakit.TabIndex = 1;
            this.tNakit.Text = "0";
            this.tNakit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tKart
            // 
            this.tKart.BackColor = System.Drawing.Color.White;
            this.tKart.Enabled = false;
            this.tKart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tKart.Location = new System.Drawing.Point(182, 176);
            this.tKart.Name = "tKart";
            this.tKart.Size = new System.Drawing.Size(130, 30);
            this.tKart.TabIndex = 2;
            this.tKart.Text = "0";
            this.tKart.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // fGelirGider
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(358, 569);
            this.Controls.Add(this.tKart);
            this.Controls.Add(this.tNakit);
            this.Controls.Add(this.bEkle);
            this.Controls.Add(this.lSandart6);
            this.Controls.Add(this.dateTarih);
            this.Controls.Add(this.lSandart5);
            this.Controls.Add(this.tAçıklama);
            this.Controls.Add(this.lSandart4);
            this.Controls.Add(this.lSandart3);
            this.Controls.Add(this.lSandart2);
            this.Controls.Add(this.cmbOdemeTuru);
            this.Controls.Add(this.lGelirGider);
            this.MaximumSize = new System.Drawing.Size(376, 616);
            this.MinimumSize = new System.Drawing.Size(306, 616);
            this.Name = "fGelirGider";
            this.ShowIcon = false;
            this.Text = "Gelir-Gider İşlemleri";
            this.Load += new System.EventHandler(this.fGelirGider_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private lSandart lGelirGider;
        private System.Windows.Forms.ComboBox cmbOdemeTuru;
        private lSandart lSandart2;
        private lSandart lSandart3;
        private lSandart lSandart4;
        private tStandart tAçıklama;
        private lSandart lSandart5;
        private System.Windows.Forms.DateTimePicker dateTarih;
        private lSandart lSandart6;
        private bStandart bEkle;
        private tNumeric tNakit;
        private tNumeric tKart;
    }
}