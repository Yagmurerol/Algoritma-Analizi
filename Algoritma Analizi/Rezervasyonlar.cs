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
    public partial class Rezervasyonlar : Form
    {
        public Rezervasyonlar()
        {
            InitializeComponent();
            button1.Click += Listele_Click;
        }

        private void Rezervasyonlar_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new object[] { "Salon 1", "Salon 2", "Salon 3", "Salon 4" });
        }

        private void Listele_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            var liste = Depo.Veri.Rezervasyonlar.Where(r => r.Tarih.Date == dateTimePicker1.Value.Date
                && (comboBox1.SelectedItem == null || r.Salon == comboBox1.SelectedItem.ToString()));
            foreach (Rezervasyon r in liste.OrderBy(r => r.Seans)) listBox2.Items.Add(r);
            if (listBox2.Items.Count == 0) listBox2.Items.Add("Rezervasyon yok.");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
