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
    public partial class AnaSayfa : Form
    {
        public AnaSayfa(string kullaniciAdi)
        {
            InitializeComponent();
            lblHosgeldiniz.Text = $"Hoş geldiniz, {kullaniciAdi}!";
            button2.Click += Rezervasyonlarim_Click;
        }

        private void AnaSayfa_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new rYapcs().Show();
        }

        private void Rezervasyonlarim_Click(object sender, EventArgs e)
        {
            var liste = Depo.Veri.Rezervasyonlar
                .Where(r => r.KullaniciAdi == Depo.Aktif.KullaniciAdi)
                .OrderByDescending(r => r.Tarih)
                .Select(r => r.ToString())
                .ToList();
            MessageBox.Show(liste.Count == 0 ? "Henüz rezervasyonunuz yok." : string.Join("\n", liste), "Rezervasyonlarım");
        }
    }
}
