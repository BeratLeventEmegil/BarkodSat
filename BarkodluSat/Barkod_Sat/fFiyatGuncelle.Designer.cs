namespace BarkodSat
{
    partial class fFiyatGuncelle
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
            this.lSandart1 = new BarkodSat.lSandart();
            this.tBarkod = new BarkodSat.tStandart();
            this.lBarkod = new BarkodSat.lSandart();
            this.lUrunAdi = new BarkodSat.lSandart();
            this.lMevcutFiyat = new BarkodSat.lSandart();
            this.lSandart2 = new BarkodSat.lSandart();
            this.lSandart3 = new BarkodSat.lSandart();
            this.lSandart4 = new BarkodSat.lSandart();
            this.tYeniFiyat = new BarkodSat.tNumeric();
            this.bKaydet = new System.Windows.Forms.Button();
            this.lSandart5 = new BarkodSat.lSandart();
            this.lKullanici = new BarkodSat.lSandart();
            this.SuspendLayout();
            // 
            // lSandart1
            // 
            this.lSandart1.AutoSize = true;
            this.lSandart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lSandart1.ForeColor = System.Drawing.Color.Black;
            this.lSandart1.Location = new System.Drawing.Point(7, 18);
            this.lSandart1.Name = "lSandart1";
            this.lSandart1.Size = new System.Drawing.Size(155, 24);
            this.lSandart1.TabIndex = 0;
            this.lSandart1.Text = "Barkod Okutunuz";
            // 
            // tBarkod
            // 
            this.tBarkod.BackColor = System.Drawing.Color.White;
            this.tBarkod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tBarkod.Location = new System.Drawing.Point(12, 46);
            this.tBarkod.Name = "tBarkod";
            this.tBarkod.Size = new System.Drawing.Size(269, 30);
            this.tBarkod.TabIndex = 0;
            this.tBarkod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tBarkod_KeyDown);
            // 
            // lBarkod
            // 
            this.lBarkod.AutoSize = true;
            this.lBarkod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lBarkod.ForeColor = System.Drawing.Color.DarkCyan;
            this.lBarkod.Location = new System.Drawing.Point(114, 95);
            this.lBarkod.Name = "lBarkod";
            this.lBarkod.Size = new System.Drawing.Size(17, 25);
            this.lBarkod.TabIndex = 2;
            this.lBarkod.Text = " ";
            // 
            // lUrunAdi
            // 
            this.lUrunAdi.AutoSize = true;
            this.lUrunAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lUrunAdi.ForeColor = System.Drawing.Color.DarkCyan;
            this.lUrunAdi.Location = new System.Drawing.Point(114, 129);
            this.lUrunAdi.Name = "lUrunAdi";
            this.lUrunAdi.Size = new System.Drawing.Size(17, 25);
            this.lUrunAdi.TabIndex = 3;
            this.lUrunAdi.Text = " ";
            // 
            // lMevcutFiyat
            // 
            this.lMevcutFiyat.AutoSize = true;
            this.lMevcutFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lMevcutFiyat.ForeColor = System.Drawing.Color.DarkCyan;
            this.lMevcutFiyat.Location = new System.Drawing.Point(114, 163);
            this.lMevcutFiyat.Name = "lMevcutFiyat";
            this.lMevcutFiyat.Size = new System.Drawing.Size(18, 25);
            this.lMevcutFiyat.TabIndex = 4;
            this.lMevcutFiyat.Text = " ";
            // 
            // lSandart2
            // 
            this.lSandart2.AutoSize = true;
            this.lSandart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart2.ForeColor = System.Drawing.Color.DarkCyan;
            this.lSandart2.Location = new System.Drawing.Point(12, 95);
            this.lSandart2.Name = "lSandart2";
            this.lSandart2.Size = new System.Drawing.Size(74, 25);
            this.lSandart2.TabIndex = 5;
            this.lSandart2.Text = "Barkod";
            // 
            // lSandart3
            // 
            this.lSandart3.AutoSize = true;
            this.lSandart3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart3.ForeColor = System.Drawing.Color.DarkCyan;
            this.lSandart3.Location = new System.Drawing.Point(12, 129);
            this.lSandart3.Name = "lSandart3";
            this.lSandart3.Size = new System.Drawing.Size(88, 25);
            this.lSandart3.TabIndex = 6;
            this.lSandart3.Text = "Ürün Adı";
            // 
            // lSandart4
            // 
            this.lSandart4.AutoSize = true;
            this.lSandart4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart4.ForeColor = System.Drawing.Color.DarkCyan;
            this.lSandart4.Location = new System.Drawing.Point(12, 163);
            this.lSandart4.Name = "lSandart4";
            this.lSandart4.Size = new System.Drawing.Size(54, 25);
            this.lSandart4.TabIndex = 7;
            this.lSandart4.Text = "Fiyat";
            // 
            // tYeniFiyat
            // 
            this.tYeniFiyat.BackColor = System.Drawing.Color.White;
            this.tYeniFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tYeniFiyat.Location = new System.Drawing.Point(17, 268);
            this.tYeniFiyat.Name = "tYeniFiyat";
            this.tYeniFiyat.Size = new System.Drawing.Size(145, 30);
            this.tYeniFiyat.TabIndex = 1;
            this.tYeniFiyat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // bKaydet
            // 
            this.bKaydet.BackColor = System.Drawing.Color.YellowGreen;
            this.bKaydet.FlatAppearance.BorderColor = System.Drawing.Color.YellowGreen;
            this.bKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bKaydet.ForeColor = System.Drawing.Color.White;
            this.bKaydet.Location = new System.Drawing.Point(172, 268);
            this.bKaydet.Name = "bKaydet";
            this.bKaydet.Size = new System.Drawing.Size(109, 30);
            this.bKaydet.TabIndex = 2;
            this.bKaydet.Text = "Kaydet";
            this.bKaydet.UseVisualStyleBackColor = false;
            this.bKaydet.Click += new System.EventHandler(this.bKaydet_Click);
            // 
            // lSandart5
            // 
            this.lSandart5.AutoSize = true;
            this.lSandart5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lSandart5.ForeColor = System.Drawing.Color.Black;
            this.lSandart5.Location = new System.Drawing.Point(12, 240);
            this.lSandart5.Name = "lSandart5";
            this.lSandart5.Size = new System.Drawing.Size(91, 25);
            this.lSandart5.TabIndex = 18;
            this.lSandart5.Text = "Yeni fiyat";
            // 
            // lKullanici
            // 
            this.lKullanici.AutoSize = true;
            this.lKullanici.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lKullanici.ForeColor = System.Drawing.Color.Black;
            this.lKullanici.Location = new System.Drawing.Point(7, 348);
            this.lKullanici.Name = "lKullanici";
            this.lKullanici.Size = new System.Drawing.Size(71, 18);
            this.lKullanici.TabIndex = 0;
            this.lKullanici.Text = "Kullanıcı";
            // 
            // fFiyatGuncelle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(320, 381);
            this.Controls.Add(this.lSandart5);
            this.Controls.Add(this.bKaydet);
            this.Controls.Add(this.tYeniFiyat);
            this.Controls.Add(this.lSandart4);
            this.Controls.Add(this.lSandart3);
            this.Controls.Add(this.lSandart2);
            this.Controls.Add(this.lMevcutFiyat);
            this.Controls.Add(this.lUrunAdi);
            this.Controls.Add(this.lBarkod);
            this.Controls.Add(this.tBarkod);
            this.Controls.Add(this.lKullanici);
            this.Controls.Add(this.lSandart1);
            this.MaximumSize = new System.Drawing.Size(338, 428);
            this.MinimumSize = new System.Drawing.Size(338, 428);
            this.Name = "fFiyatGuncelle";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fiyat Güncelle";
            this.Load += new System.EventHandler(this.fFiyatGuncelle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private lSandart lSandart1;
        private tStandart tBarkod;
        private lSandart lBarkod;
        private lSandart lUrunAdi;
        private lSandart lMevcutFiyat;
        private lSandart lSandart2;
        private lSandart lSandart3;
        private lSandart lSandart4;
        private tNumeric tYeniFiyat;
        private System.Windows.Forms.Button bKaydet;
        private lSandart lSandart5;
        internal lSandart lKullanici;
    }
}