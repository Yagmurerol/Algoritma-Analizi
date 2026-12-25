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
    public partial class KullaniciEkle : Form
    {
        public KullaniciEkle()
        {
            InitializeComponent();
            textSifre.UseSystemPasswordChar = true;
            textSifretekrar.UseSystemPasswordChar = true;
            btnKaydet.Click += btnKaydet_Click;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (textSifre.Text != textSifretekrar.Text)
            {
                MessageBox.Show("Girdiğiniz şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textSifretekrar.Focus();
                return;
            }

            string kullaniciAdi = textKadi.Text.Trim();
            string hata = Depo.KullaniciEkle(kullaniciAdi, (textAd.Text.Trim() + " " + textSoyad.Text.Trim()).Trim(), textSifre.Text);
            if (hata != null)
            {
                MessageBox.Show(hata, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Kayıt tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
