using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RandevuTakipOtomasyonu
{
    public partial class FrmMusteri: Form
    {
        // Bağlantı sınıfımızı çağırıyoruz 
        SqlBaglantisi bgl = new SqlBaglantisi();

        // Verileri çekip tabloya yansıtan metot
        void listele()
        {
            
            // veri çekmek için 
            System.Data.DataTable dt = new System.Data.DataTable();

            // 2. Sorguyu yaz (Tüm müşterileri getir)
            SqlDataAdapter da = new SqlDataAdapter("Select * From Musteriler", bgl.baglanti());

            // 3. Verileri doldur ve DataGridView'e aktar
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Güncelleme komutu (Update)
            SqlCommand komut = new SqlCommand("Update Musteriler set Ad=@d1, Soyad=@d2, Telefon=@d3 where TCNo=@d4", bgl.baglanti());

            komut.Parameters.AddWithValue("@d1", txtAd.Text);
            komut.Parameters.AddWithValue("@d2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@d3", txtTel.Text);
            komut.Parameters.AddWithValue("@d4", mskTC.Text);

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            MessageBox.Show("Müşteri Bilgisi Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            listele();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
        {
            listele(); // Form açılınca veriler gelsin

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Musteriler (Ad,Soyad,TCNo,Telefon) values (@p1,@p2,@p3,@p4)", bgl.baglanti());

            komut.Parameters.AddWithValue("@p1", txtAd.Text);
            komut.Parameters.AddWithValue("@p2", txtSoyad.Text);
            komut.Parameters.AddWithValue("@p3", mskTC.Text);
            komut.Parameters.AddWithValue("@p4", txtTel.Text);

            komut.ExecuteNonQuery(); // Komutu çalıştır
            bgl.baglanti().Close(); // Bağlantıyı kapat 

            MessageBox.Show("Müşteri Başarıyla Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            listele(); // Listeyi yenile ki yeni kayıt görünsün
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            // Tıklanan satırın indeksini alıyoruz
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            // Sırasıyla kutulara verileri dolduruyoruz
            // Not: Hücre sıralaması veritabanındaki sıraya göre 1, 2, 3 diye gider.
            // 0. hücre ID'dir, onu genelde göstermeyiz ama arkada tutarız.

            txtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            mskTC.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtTel.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();

            
        
    }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Silme komutu
            SqlCommand komut = new SqlCommand("Delete From Musteriler where TCNo=@k1", bgl.baglanti());

            komut.Parameters.AddWithValue("@k1", mskTC.Text);

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            MessageBox.Show("Kayıt Silindi", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            listele(); // Listeyi yenile
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            // SQL'deki "Like" komutu ile içinde geçen harfe göre arama
            SqlCommand komut = new SqlCommand("Select * From Musteriler where Ad like '%" + txtAra.Text + "%'", bgl.baglanti());

            SqlDataAdapter da = new SqlDataAdapter(komut);
            System.Data.DataTable dt = new System.Data.DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Dosya seçme penceresini açıyoruz
            openFileDialog1.ShowDialog();

            // Seçilen dosyanın yolunu (adresini) PictureBox'a veriyoruz
            // Böylece resim ekranda görünüyor
            pictureBox1.ImageLocation = openFileDialog1.FileName;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTel_TextChanged(object sender, EventArgs e)
        {

        }

        private void mskTC_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
