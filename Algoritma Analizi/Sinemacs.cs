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
    public partial class Sinemacs : Form
    {
        private readonly string film, salon, seans;
        private readonly HashSet<string> secilen = new HashSet<string>();

        // Program tek günlük satış yapar: rezervasyonlar bugünün seansları içindir
        private readonly DateTime tarih = DateTime.Today;

        public Sinemacs(string film, string salon, string seans)
        {
            InitializeComponent();
            this.film = label5.Text = film;
            this.salon = label6.Text = salon;
            this.seans = label7.Text = seans;

            SirayiHazirla(groupBox1, "A");
            SirayiHazirla(groupBox2, "B");
            SirayiHazirla(groupBox3, "C");
            button31.BackColor = Color.LightGreen;
            button32.BackColor = Color.IndianRed;
            radioButton1.Checked = true;
            textBox1.ReadOnly = true;
            btnBiletAyır.Click += BiletAyir_Click;
            Yenile();
        }

        private void SirayiHazirla(GroupBox grup, string sira)
        {
            foreach (Button koltuk in grup.Controls.OfType<Button>())
            {
                koltuk.Tag = sira + koltuk.Text;
                koltuk.Click += Koltuk_Click;
            }
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            string no = (string)((Button)sender).Tag;
            if (!secilen.Remove(no)) secilen.Add(no);
            Yenile();
        }

        private void Yenile()
        {
            var dolu = new HashSet<string>(Depo.DoluKoltuklar(film, salon, seans, tarih));
            foreach (Button koltuk in new[] { groupBox1, groupBox2, groupBox3 }.SelectMany(g => g.Controls.OfType<Button>()))
            {
                string no = (string)koltuk.Tag;
                koltuk.Enabled = !dolu.Contains(no);
                koltuk.BackColor = dolu.Contains(no) ? Color.IndianRed : secilen.Contains(no) ? Color.Gold : Color.LightGreen;
            }
            textBox1.Text = string.Join(", ", secilen.OrderBy(k => k));
        }

        private void BiletAyir_Click(object sender, EventArgs e)
        {
            string adSoyad = (textBox2.Text.Trim() + " " + textBox3.Text.Trim()).Trim();
            if (secilen.Count == 0 || adSoyad.Length == 0)
            {
                MessageBox.Show("Koltuk seçin, ad ve soyad yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Aynı seans iki pencerede açık olabilir; kaydetmeden önce yeniden bakılır
            if (secilen.Overlaps(Depo.DoluKoltuklar(film, salon, seans, tarih)))
            {
                MessageBox.Show("Seçtiğiniz koltuklardan biri az önce doldu.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                secilen.Clear();
                Yenile();
                return;
            }

            int ucret = radioButton2.Checked ? 50 : 100;
            foreach (string koltuk in secilen)
            {
                Depo.Veri.Rezervasyonlar.Add(new Rezervasyon
                {
                    KullaniciAdi = Depo.Aktif.KullaniciAdi, AdSoyad = adSoyad, Film = film, Salon = salon,
                    Seans = seans, Tarih = tarih, Koltuk = koltuk, Ucret = ucret
                });
            }
            Depo.Kaydet();
            MessageBox.Show(secilen.Count + " bilet ayrıldı. Toplam: " + secilen.Count * ucret + " TL", "Bilet ayrıldı");
            Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void button33_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
