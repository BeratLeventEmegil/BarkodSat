using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarkodSat
{
    public partial class fStok : Form
    {
        public fStok()
        {
            InitializeComponent();
        }

        private void bAra_Click(object sender, EventArgs e)//Arama butonun bastığımız zaman seçili olan seçeneklere göre sıralamasını sağladık
        {
            gridListe.DataSource = null;
            using (var db = new BarkodDataEntities())
            {
                if (cmbIslemTuru.Text != "")
                {
                    int urungrubu = Convert.ToInt32(cmbUrunGrubu.SelectedValue);
                    if (cmbIslemTuru.SelectedIndex == 0)
                    {
                        if (rdTumu.Checked)
                        {
                            var liste = db.Urunler.OrderBy(x => x.Miktar).ToList();
                            gridListe.DataSource = liste.Select(x => new
                            {
                                x.UrunId,x.Barkod,x.UrunAd,UrunGrubu = Islemler.GrupAdGetir(x.UrunGrup),x.Miktar
                            }).ToList();
                        }
                        else if (rdUrunGrubunaGore.Checked)
                        {
                            var liste = db.Urunler.Where(x => x.UrunGrup == urungrubu).OrderBy(x => x.Miktar).ToList();
                            gridListe.DataSource = liste.Select(x => new
                            {
                                x.UrunId, x.Barkod,x.UrunAd,UrunGrubu = Islemler.GrupAdGetir(x.UrunGrup),x.Miktar
                            }).ToList();
                        }
                        else
                        {
                            MessageBox.Show("Lütfen Filtreleme Türü'nü seçin");
                        }
                    }
                    else if (cmbIslemTuru.SelectedIndex == 1)
                    {
                        DateTime baslangic = DateTime.Parse(dateBaslangic.Value.ToShortDateString());
                        DateTime bitis = DateTime.Parse(dateBitis.Value.ToShortDateString());
                        bitis = bitis.AddDays(1);
                        if (rdTumu.Checked)
                        {
                            var liste = db.StokHareket.OrderByDescending(x => x.Tarih)
                                .Where(x => x.Tarih >= baslangic && x.Tarih <= bitis).ToList();
                            gridListe.DataSource = liste.Select(x => new
                            {
                                x.Id, x.Barkod, x.UrunAd, UrunGrubu = Islemler.GrupAdGetir(x.UrunGrup), x.Miktar, x.Tarih
                            }).ToList();
                        }
                        else if (rdUrunGrubunaGore.Checked)
                        {
                            var liste = db.StokHareket.OrderByDescending(x => x.Tarih)
                                .Where(x => x.Tarih >= baslangic && x.Tarih <= bitis && x.UrunGrup == urungrubu).ToList();
                            gridListe.DataSource = liste.Select(x => new
                            {
                                x.Id, x.Barkod, x.UrunAd, UrunGrubu = Islemler.GrupAdGetir(x.UrunGrup), x.Miktar, x.Tarih
                            }).ToList();
                        }
                        else
                        {
                            MessageBox.Show("Lütfen Filtreleme Türü'nü seçin");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen İşlem Türü'nü seçiniz");
                }
            }
            Islemler.GridDuzenle(gridListe);
        }

        BarkodDataEntities dbx = new BarkodDataEntities();
        private void fStok_Load(object sender, EventArgs e)//Form başladığında urun grubu comboboxunu doldurmak için bir kod yazdık
        {
            cmbUrunGrubu.DisplayMember = "UrunGrupAd";
            cmbUrunGrubu.ValueMember = "Id";
            cmbUrunGrubu.DataSource = dbx.UrunGrup.ToList();
        }

        private void tUrunAra_TextChanged(object sender, EventArgs e)// ürün arama kısmındaki text boxa yazdığımız ürünü ve aynı zamanda diğer seçeneklerle
            //uyumlu ürünleri bulmamızda yardımcı olacak kısım
        {
            if (tUrunAra.Text.Length>=3)
            {
                string urunad = tUrunAra.Text;
                using (var db = new BarkodDataEntities())
                {
                    if (cmbIslemTuru.SelectedIndex==0)
                    {
                        db.Urunler.Where(x => x.UrunAd.Contains(urunad)).Load();
                        gridListe.DataSource = db.Urunler.Local.ToBindingList();
                    }
                    else if (cmbIslemTuru.SelectedIndex == 1)
                    {
                        db.StokHareket.Where(x => x.UrunAd.Contains(urunad)).Load();
                        gridListe.DataSource = db.StokHareket.Local.ToBindingList();
                    }
                }
                Islemler.GridDuzenle(gridListe);
            }
        }

        private void bRaporAl_Click(object sender, EventArgs e)
        {
            if (cmbIslemTuru.SelectedIndex == 0)
            {
                Raporlar.Baslik = cmbIslemTuru.Text + " RAPORU";
                Raporlar.TarihBaslangic = dateBaslangic.Value.ToShortDateString();
                Raporlar.TarihBitis = dateBitis.Value.ToShortDateString();
                Raporlar.StokRaporu(gridListe);
            }
            else if (cmbIslemTuru.SelectedIndex == 1)
            {
                Raporlar.Baslik = cmbIslemTuru.Text + " RAPORU";
                Raporlar.TarihBaslangic = dateBaslangic.Value.ToShortDateString();
                Raporlar.TarihBitis = dateBitis.Value.ToShortDateString();
                Raporlar.StokIzlemeRaporu(gridListe);
            }
        }

        private void rdUrunGrubunaGore_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
