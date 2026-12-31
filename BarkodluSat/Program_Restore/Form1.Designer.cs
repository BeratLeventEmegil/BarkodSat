namespace ProgramRestore
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tDosya = new System.Windows.Forms.TextBox();
            this.bSec = new System.Windows.Forms.Button();
            this.bYukle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tDosya
            // 
            this.tDosya.Location = new System.Drawing.Point(13, 14);
            this.tDosya.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tDosya.Name = "tDosya";
            this.tDosya.Size = new System.Drawing.Size(460, 30);
            this.tDosya.TabIndex = 0;
            // 
            // bSec
            // 
            this.bSec.Location = new System.Drawing.Point(486, 14);
            this.bSec.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bSec.Name = "bSec";
            this.bSec.Size = new System.Drawing.Size(83, 31);
            this.bSec.TabIndex = 1;
            this.bSec.Text = "Seç";
            this.bSec.UseVisualStyleBackColor = true;
            this.bSec.Click += new System.EventHandler(this.bSec_Click);
            // 
            // bYukle
            // 
            this.bYukle.Location = new System.Drawing.Point(486, 55);
            this.bYukle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bYukle.Name = "bYukle";
            this.bYukle.Size = new System.Drawing.Size(83, 34);
            this.bYukle.TabIndex = 2;
            this.bYukle.Text = "Yükle";
            this.bYukle.UseVisualStyleBackColor = true;
            this.bYukle.Click += new System.EventHandler(this.bYukle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(451, 40);
            this.label1.TabIndex = 3;
            this.label1.Text = "Dikkat! Bu işlemi yaptığınız zaman mevcut veriler silinecek \r\nYedekteki bilgiler " +
    "yüklenecektir.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 103);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bYukle);
            this.Controls.Add(this.bSec);
            this.Controls.Add(this.tDosya);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximumSize = new System.Drawing.Size(600, 150);
            this.MinimumSize = new System.Drawing.Size(600, 150);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Barkodlu Satış Porgramı Yedek Yükleme";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tDosya;
        private System.Windows.Forms.Button bSec;
        private System.Windows.Forms.Button bYukle;
        private System.Windows.Forms.Label label1;
    }
}

