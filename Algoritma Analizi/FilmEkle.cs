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
    public partial class FilmEkle : Form
    {
        public FilmEkle()
        {
            InitializeComponent();
            Listele();
        }

        private void Listele()
        {
            listBox1.Items.Clear();
            foreach (Film film in Depo.Veri.Filmler) listBox1.Items.Add(film);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ad = txtFilmAdı.Text.Trim();
            if (ad.Length == 0 || Depo.Veri.Filmler.Any(f => string.Equals(f.Ad, ad, StringComparison.CurrentCultureIgnoreCase)))
            {
                MessageBox.Show("Film adı boş olamaz ve listede olmamalı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RadioButton salon = new[] { radioButton1, radioButton2, radioButton3, radioButton4 }.FirstOrDefault(r => r.Checked);
            Depo.Veri.Filmler.Add(new Film
            {
                Ad = ad,
                Yonetmen = txtYönetmen.Text.Trim(),
                Konu = txtKonu.Text.Trim(),
                Oyuncular = txtOyuncular.Text.Trim(),
                Salon = salon == null ? null : salon.Text
            });
            Depo.Kaydet();
            Listele();

            foreach (TextBox kutu in new[] { txtFilmAdı, txtKonu, txtOyuncular, txtYönetmen }) kutu.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
