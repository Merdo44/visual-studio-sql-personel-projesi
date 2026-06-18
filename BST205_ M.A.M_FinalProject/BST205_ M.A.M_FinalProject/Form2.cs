using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BST205__M.A.M_FinalProject
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        string connectionString = "Data Source=LAPTOP-V9OFPDJR\\SQLEXPRESS;Initial Catalog=PersonelDB;Integrated Security=True;Trust Server Certificate=True"; // Veritabanı bağlantı dizesi
        SqlDataAdapter da = new SqlDataAdapter(); // SqlDataAdapter nesnesi, veritabanından veri almak ve güncellemek için kullanılır
        DataSet ds = new DataSet(); // DataSet nesnesi, verileri bellekte tutmak için kullanılır
        public void BilgileriGoster()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString)) // Veritabanı bağlantısını oluşturur
            {
                da = new SqlDataAdapter("SELECT*FROM Personeller", baglanti); // Personeller tablosundan tüm verileri alır
                ds = new DataSet(); // Yeni bir DataSet oluşturur
                baglanti.Open(); // Bağlantıyı açar
                da.Fill(ds, "Personeller"); // DataAdapter ile verileri DataSet'e doldurur
                dataGridView1.DataSource = ds.Tables["Personeller"]; // DataGridView'e DataSet'teki Personeller tablosunu atar
                baglanti.Close(); // Bağlantıyı kapatır 
            }
        }
        public void BilgileriGosterBirim()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString)) // Veritabanı bağlantısını oluşturur
            {
                da = new SqlDataAdapter("SELECT*FROM Birim", baglanti); // Birim tablosundan tüm verileri alır
                ds = new DataSet(); // Yeni bir DataSet oluşturur
                baglanti.Open(); // Bağlantıyı açar
                da.Fill(ds, "Birim"); // DataAdapter ile verileri DataSet'e doldurur
                dataGridView2.DataSource = ds.Tables["Birim"]; // DataGridView2'e DataSet'teki Birim tablosunu atar
                baglanti.Close(); // Bağlantıyı kapatır 
            }
        }
        private void BirimleriYukle() // Birim listesini ComboBox'a yükler
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open(); // Veritabanı bağlantısını açar
                SqlCommand cmd = new SqlCommand("SELECT BirimID, Ad FROM Birim", baglanti); // Birim tablosundan BirimID ve Ad sütunlarını seçer
                SqlDataReader dr = cmd.ExecuteReader(); // Sorguyu çalıştırır ve sonuçları okuyucuya atar

                Dictionary<int, string> birimListesi = new Dictionary<int, string>(); // BirimID ve Ad değerlerini tutacak bir sözlük oluşturur

                while (dr.Read()) // Okuyucu ile verileri okur
                {
                    birimListesi.Add((int)dr["BirimID"], dr["Ad"].ToString()); // BirimID ve Ad değerlerini sözlüğe ekler
                }
                dr.Close(); // Okuyucuyu kapatır

                cmbBirim.DataSource = new BindingSource(birimListesi, null); // ComboBox için veri kaynağı olarak sözlüğü kullanır
                cmbBirim.DisplayMember = "Value"; // ComboBox'ta gösterilecek değer olarak Ad'ı kullanır
                cmbBirim.ValueMember = "Key"; // ComboBox'un arka plan değerleri olarak BirimID'yi kullanır
            }
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            BilgileriGoster();
            BirimleriYukle();
            BilgileriGosterBirim();
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int personelID)) // Personel ID'nin geçerli bir tamsayı olup olmadığını kontrol eder
            {
                MessageBox.Show("Geçerli bir Personel ID girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            DialogResult cevap = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question); // Kullanıcıdan silme işlemi için onay alır
            if (cevap != DialogResult.Yes) // Kullanıcı "Evet" seçeneğini seçmediyse işlemi iptal eder
                return;
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open(); // Veritabanı bağlantısını açar
                SqlCommand VeriSil = new SqlCommand("DELETE FROM Personeller WHERE ID = @ID", baglanti); // Personeller tablosundan belirtilen ID'ye sahip kaydı silmek için SQL komutu hazırlar
                VeriSil.Parameters.AddWithValue("@ID", txtID.Text); // Silinecek kaydın ID'sini parametre olarak ekler
                int silID = VeriSil.ExecuteNonQuery(); // Komutu çalıştırır ve etkilenen satır sayısını alır

                if (silID > 0) // Eğer etkilenen satır sayısı 0'dan büyükse, yani silme işlemi başarılı olduysa
                {
                    MessageBox.Show("Veri Silindi", "Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Silinecek veri bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            txtID.Text = "";
            BilgileriGoster();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            Form1 anaSayfa = new Form1();
            anaSayfa.Show();
            this.Hide();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int personelID)) // Personel ID'nin geçerli bir tamsayı olup olmadığını kontrol eder
            {
                MessageBox.Show("Geçerli bir Personel ID girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open();
                string komutGuncelle = "UPDATE Personeller SET Ad = @Ad, Soyad = @Soyad, girisTarihi=@girisTarihi, cikisTarihi = @cikisTarihi, Durum = @Durum WHERE ID = @ID"; // Personeller tablosunda belirtilen ID'ye sahip kaydı güncellemek için SQL komutu hazırlar
                SqlCommand VeriGuncelle = new SqlCommand(komutGuncelle, baglanti); // Güncelleme komutunu SqlCommand nesnesine atar
                VeriGuncelle.Parameters.AddWithValue("@ID", personelID); // Güncellenecek kaydın ID'sini parametre olarak ekler
                VeriGuncelle.Parameters.AddWithValue("@Ad", txtAd.Text); // Ad alanını güncellemek için parametre olarak ekler
                VeriGuncelle.Parameters.AddWithValue("@Soyad", txtSoyad.Text); // Soyad alanını güncellemek için parametre olarak ekler

                if (DateTime.TryParse(txtGirisTarihi.Text, out DateTime GirisTarihi)) // Giriş tarihi alanının geçerli bir tarih olup olmadığını kontrol eder
                {
                    VeriGuncelle.Parameters.AddWithValue("@GirisTarihi", GirisTarihi);
                }
                else
                {
                    VeriGuncelle.Parameters.AddWithValue("@GirisTarihi", DBNull.Value);
                }

                if (DateTime.TryParse(txtCikisTarihi.Text, out DateTime cikisTarihi)) // Çıkış tarihi alanının geçerli bir tarih olup olmadığını kontrol eder
                {
                    VeriGuncelle.Parameters.AddWithValue("@cikisTarihi", cikisTarihi);
                }
                else
                {
                    VeriGuncelle.Parameters.AddWithValue("@cikisTarihi", DBNull.Value);
                }
                VeriGuncelle.Parameters.AddWithValue("@Durum", chkDurum.Checked ? 1 : 0); // Durum alanını kontrol eder ve 1 (aktif) veya 0 (pasif) olarak ayarlar
                VeriGuncelle.ExecuteNonQuery(); // Güncelleme komutunu çalıştırır ve etkilenen satır sayısını alır
                int guncelleID = VeriGuncelle.ExecuteNonQuery(); // Komutu çalıştırır ve etkilenen satır sayısını alır

                if (guncelleID > 0) // Eğer etkilenen satır sayısı 0'dan büyükse, yani güncelleme işlemi başarılı olduysa
                {
                    MessageBox.Show("Veri Güncellendi", "Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show("Güncellenecek veri bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
            }
            txtID.Text = "";
            txtAd.Text = "";
            txtSoyad.Text = "";
            txtGirisTarihi.Text = "";
            txtCikisTarihi.Text = ""; // Tüm metin kutularını temizler
            BilgileriGoster();
        }
    }
}
