using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.AccessControl;

namespace BarkodSat
{
    public partial class fHizliButonUrunEkle : Form
    {
        public fHizliButonUrunEkle()
        {
            InitializeComponent();
        }

        BarkodDataEntities db = new BarkodDataEntities();

        private void tUrunAra_TextChanged(object sender, EventArgs e)
        {
            if (tUrunAra.Text != "")
            {
                gridUrunler.DataSource = db.Urunler.Where(a => a.UrunAd.Contains(tUrunAra.Text)).ToList().Select(u => new
                {
                    u.Barkod,
                    u.UrunAd,
                    u.Aciklama,
                    UrunGrubu = Islemler.GrupAdGetir(u.UrunGrup),
                    u.Birim,
                    u.Tarih,
                    u.Kullanici,
                    u.Onay,
                    u.SatisFiyat
                }).ToList();
                Islemler.GridDuzenle(gridUrunler);
            }
        }

        private void gridUrunler_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridUrunler.Rows.Count > 0)
            {
                string barkod = gridUrunler.CurrentRow.Cells["Barkod"].Value.ToString();
                string urunad = gridUrunler.CurrentRow.Cells["UrunAd"].Value.ToString();
                double fiyat = Convert.ToDouble(gridUrunler.CurrentRow.Cells["SatisFiyat"].Value.ToString());
                int id = Convert.ToInt16(lButonId.Text);
                var guncellenecek = db.HziliUrun.Find(id);
                guncellenecek.Barkod = barkod;
                guncellenecek.UrunAd = urunad;
                guncellenecek.Fiyat = fiyat;
                db.SaveChanges();
                Form1 f = (Form1)Application.OpenForms["Form1"];
                if (f != null)
                {
                    Button b = f.Controls.Find("bH" + id, true).FirstOrDefault() as Button;
                    b.Text = urunad + "\n" + fiyat.ToString("C2");
                }
            }
        }

        private void chTumu_CheckedChanged(object sender, EventArgs e)
        {
            if (chTumu.Checked)
            {
                gridUrunler.DataSource = db.Urunler.ToList().Select(u => new
                {
                    u.Barkod,
                    u.UrunAd,
                    u.Aciklama,
                    UrunGrubu = Islemler.GrupAdGetir(u.UrunGrup),
                    u.Birim,
                    u.Tarih,
                    u.Kullanici,
                    u.Onay,
                    u.SatisFiyat
                }).ToList();
                Islemler.GridDuzenle(gridUrunler);
            }
            else
            {
                gridUrunler.DataSource = null;
                gridUrunler.Rows.Clear();
            }
        }

        private void fHizliButonUrunEkle_Load(object sender, EventArgs e)
        {

        }
    }
}
