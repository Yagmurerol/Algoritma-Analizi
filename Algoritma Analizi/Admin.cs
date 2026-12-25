using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritma_Analizi
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            btnKullanıcılar.Click += btnKullanıcılar_Click;
        }

        private void btnRezervasyonlar_Click(object sender, EventArgs e)
        {
            new Rezervasyonlar().Show();
        }

        private void btnFilmEkle_Click(object sender, EventArgs e)
        {
            new FilmEkle().Show();
        }

        private void btnKullanıcıEkle_Click(object sender, EventArgs e)
        {
            new KullaniciEkle().Show();
        }

        private void btnKullanıcılar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(string.Join("\n", Depo.Veri.Kullanicilar.Select(k => k.KullaniciAdi + " - " + k.AdSoyad)), "Kullanıcılar");
        }
    }
}
