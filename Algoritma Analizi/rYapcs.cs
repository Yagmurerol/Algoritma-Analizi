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
    public partial class rYapcs : Form
    {
        public rYapcs()
        {
            InitializeComponent();
        }

        private void rYapcs_Load(object sender, EventArgs e)
        {
            comboBoxFilmAdi.Items.AddRange(Depo.Veri.Filmler.Select(f => (object)f.Ad).ToArray());
            comboBoxSalon.Items.AddRange(new object[] { "Salon 1", "Salon 2", "Salon 3", "Salon 4" });
            comboBoxSeans.Items.AddRange(new object[] { "11:00", "13:00", "15:00", "17:00", "21:00" });
            foreach (ComboBox kutu in new[] { comboBoxFilmAdi, comboBoxSalon, comboBoxSeans })
                kutu.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnRezYap_Click(object sender, EventArgs e)
        {
            if (comboBoxFilmAdi.SelectedItem == null || comboBoxSalon.SelectedItem == null || comboBoxSeans.SelectedItem == null)
            {
                MessageBox.Show("Lütfen film, salon ve seans seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            new Sinemacs(comboBoxFilmAdi.SelectedItem.ToString(), comboBoxSalon.SelectedItem.ToString(),
                comboBoxSeans.SelectedItem.ToString()).Show();
            Close();
        }
    }
}
