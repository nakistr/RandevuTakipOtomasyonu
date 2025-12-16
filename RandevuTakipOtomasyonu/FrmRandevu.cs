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
using RandevuTakipOtomasyonu;
using System.IO;




namespace RandevuTakipOtomasyonu
{
    
    public partial class FrmRandevu: Form
    {
        SqlBaglantisi bgl = new SqlBaglantisi();
        int secilenID = 0; // Tıklanan randevunun ID'sini burada tutacağız
        void musteriGetir()
        {
            // Müşterilerin Adını ve Soyadını birleştirip ComboBox'a atıyoruz
            SqlCommand komut = new SqlCommand("Select MusteriID, Ad + ' ' + Soyad as AdSoyad From Musteriler", bgl.baglanti());
            SqlDataAdapter da = new SqlDataAdapter(komut);
            System.Data.DataTable dt = new System.Data.DataTable();
            da.Fill(dt);

            cmbMusteri.ValueMember = "MusteriID"; // Arkada ID tutacağız
            cmbMusteri.DisplayMember = "AdSoyad"; // Ekranda İsim görünecek
            cmbMusteri.DataSource = dt;
        }

        void randevuListele()
        {
            
            string sorgu = "Select r.RandevuID, m.Ad, m.Soyad, r.RandevuTarihi, r.RandevuSaati, r.IslemTuru From Randevular r JOIN Musteriler m ON r.MusteriID = m.MusteriID";

            SqlCommand komut = new SqlCommand(sorgu, bgl.baglanti());

            SqlDataAdapter da = new SqlDataAdapter(komut);
            System.Data.DataTable dt = new System.Data.DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public FrmRandevu()
        {
            InitializeComponent();
        }

        private void FrmRandevu_Load(object sender, EventArgs e)
        {
            musteriGetir();  // Müşteriler kutuya dolsun
            randevuListele(); // O günün randevuları listelensin
        }

        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            randevuListele(); // Tarih değiştiği an liste yenilenir
        }

        private void btnRandevuKayit_Click(object sender, EventArgs e)
        {
         
            SqlCommand komut = new SqlCommand("insert into Randevular (MusteriID, RandevuTarihi, RandevuSaati, IslemTuru) values (@p1,@p2,@p3,@p4)", bgl.baglanti());

            komut.Parameters.AddWithValue("@p1", cmbMusteri.SelectedValue); // Seçilen kişinin ID'sini al
            komut.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@p3", mskSaat.Text);
            komut.Parameters.AddWithValue("@p4", txtIslem.Text);

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            MessageBox.Show("Randevu Oluşturuldu", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            randevuListele(); 
        
    }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
            // Tıklanan satırın indeksini al
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            // 1. ID'yi hafızaya al (Güncelleme işlemi için şart)
            secilenID = int.Parse(dataGridView1.Rows[secilen].Cells[0].Value.ToString());

            // 2. Müşteri Adını ComboBox'a yazdır
            // Tabloda Ad ve Soyad ayrı sütunlarda olduğu için birleştirip yazdırıyoruz
            string ad = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            string soyad = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            cmbMusteri.Text = ad + " " + soyad;

            // 3. Tarihi DateTimePicker'a aktar
            dtpTarih.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();

            // 4. Saati ve İşlemi kutulara doldur
            mskSaat.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtIslem.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
        
    }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenID == 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek randevuyu seçin!", "Uyarı");
                return;
            }

            // Güncelleme Sorgusu
            SqlCommand komut = new SqlCommand("Update Randevular set MusteriID=@p1, RandevuTarihi=@p2, RandevuSaati=@p3, IslemTuru=@p4 where RandevuID=@p5", bgl.baglanti());

            // Parametreleri formdan alıyoruz
            komut.Parameters.AddWithValue("@p1", cmbMusteri.SelectedValue); // Müşteriyi değiştirmiş olabilirsin
            komut.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@p3", mskSaat.Text);
            komut.Parameters.AddWithValue("@p4", txtIslem.Text);
            komut.Parameters.AddWithValue("@p5", secilenID); // Hangi randevuyu güncelleyeceğimizi buradan biliyoruz

            komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            MessageBox.Show("Randevu Başarıyla Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            randevuListele(); // Listeyi yenile ki değişikliği görelim

            // İşlem bitince ID'yi sıfırla ki karışıklık olmasın
            secilenID = 0;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // 1. Ayarlar: Pencere başlığı ve dosya türü
            saveFileDialog1.Title = "Randevu Listesini Kaydet";
            saveFileDialog1.Filter = "Metin Dosyası|*.txt|Tüm Dosyalar|*.*";
            saveFileDialog1.FileName = "Randevu_Listesi_" + DateTime.Now.ToShortDateString();

            // 2. Kullanıcı 'Kaydet' butonuna basarsa
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Dosyayı oluşturuyoruz
                StreamWriter kayit = new StreamWriter(saveFileDialog1.FileName);

                // 3. Satırları tek tek dosyaya yazıyoruz
                // (Son satır genelde boş olduğu için -1 diyoruz ki hata vermesin)
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    string satir = "";

                    // Yan yana hücreleri birleştiriyoruz
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        satir = satir + dataGridView1.Rows[i].Cells[j].Value.ToString() + " | ";
                    }

                    kayit.WriteLine(satir); // Dosyaya yaz
                }

                kayit.Close(); // Dosyayı kapat
                MessageBox.Show("Liste başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void mskSaat_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtIslem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
