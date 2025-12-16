using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RandevuTakipOtomasyonu
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmMusteri fr = new FrmMusteri();
            fr.Show(); // Müşteri formunu açar
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRandevuPanel_Click(object sender, EventArgs e)
        {
            FrmRandevu fr = new FrmRandevu();
            fr.Show(); // Randevu formunu açar
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Programı tamamen kapatır
        }

        private void btnRenk_Click(object sender, EventArgs e)
        {
            // Windows'un renk paletini açıyoruz
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                // Seçilen rengi formun arka planına uyguluyoruz
                this.BackColor = colorDialog1.Color;
            }
        }
    }
}
