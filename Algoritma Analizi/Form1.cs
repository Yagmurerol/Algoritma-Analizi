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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textSifre.UseSystemPasswordChar = true;
            AcceptButton = btnGiris;
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textKullanıcıAdı.Text.Trim();
            string sifre = textSifre.Text;
            Kullanici kullanici = Depo.Bul(kullaniciAdi);

            // İlk kurulum: yönetici şifresini kodda tutmak yerine ilk giren belirler
            if (kullanici == null && kullaniciAdi == Depo.YoneticiAdi && !Depo.Veri.Kullanicilar.Any(k => k.Yonetici))
            {
                if (MessageBox.Show("Henüz yönetici yok. Yazdığınız şifre yönetici şifresi olsun mu?", "İlk kurulum",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                string hata = Depo.KullaniciEkle(kullaniciAdi, "Yönetici", sifre, true);
                if (hata != null)
                {
                    MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                kullanici = Depo.Bul(kullaniciAdi);
            }

            if (kullanici == null || !Depo.SifreDogru(kullanici, sifre))
            {
                MessageBox.Show("Hatalı şifre veya kullanıcı adı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textSifre.Clear();
                textSifre.Focus();
                return;
            }

            Depo.Aktif = kullanici;
            textSifre.Clear();
            if (kullanici.Yonetici) new Admin().Show();
            else new AnaSayfa(kullanici.KullaniciAdi).Show();
            Hide();
        }

        private void linkKayıt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Kayıt().Show();
            Hide();
        }
    }
}
