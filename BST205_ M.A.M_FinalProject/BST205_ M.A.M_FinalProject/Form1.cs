using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BST205__M.A.M_FinalProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string connectionString = "Data Source=LAPTOP-V9OFPDJR\\SQLEXPRESS;Initial Catalog=PersonelDB;Integrated Security=True;Trust Server Certificate=True"; //Veritabaný baðlantýsý yapar 
        private void Form1_Load(object sender, EventArgs e)
        {
            BilgileriGoster(); //Satfa yüklendiðinde Personel listesindeki bilgileri gösterir
            BilgileriGosterBirim();

            txtGirisTarihi.Text = DateTime.Today.ToString("yyyy-MM-dd"); //Giriþ tarihi için varsayýlan olarak bugünün tarihini kullanýr

            using (SqlConnection baglanti = new SqlConnection(connectionString)) // Veritabaný baðlantýsýný açar ve otomatik olarak kapatýr
            {
                baglanti.Open();

                // 1. ComboBox - Birim listesini doldur
                SqlCommand cmd = new SqlCommand("SELECT BirimID, Ad FROM Birim", baglanti); // Birim tablosundan BirimID ve Ad sütunlarýný seçer
                SqlDataReader dr = cmd.ExecuteReader(); // Sorguyu çalýþtýrýr ve sonuçlarý okuyucuya atar

                Dictionary<int, string> birimListesi = new Dictionary<int, string>(); // BirimID ve Ad deðerlerini tutacak bir sözlük oluþturur
                while (dr.Read()) // Okuyucu ile verileri okur
                {
                    birimListesi.Add((int)dr["BirimID"], dr["Ad"].ToString()); // BirimID ve Ad deðerlerini sözlüðe ekler
                }
                dr.Close(); // Okuyucuyu kapatýr

                cmbBirim.DataSource = new BindingSource(birimListesi, null); // ComboBox için veri kaynaðý olarak sözlüðü kullanýr
                cmbBirim.DisplayMember = "Value"; // ComboBox'ta gösterilecek deðer olarak Ad'ý kullanýr
                cmbBirim.ValueMember = "Key"; // ComboBox'un arka plan deðerleri olarak BirimID'yi kullanýr

                // 2. Toplam personel
                SqlCommand toplamKomut = new SqlCommand("SELECT COUNT(*) FROM Personeller", baglanti); // Personeller tablosundaki toplam personel sayýsýný alýr
                int toplamPersonel = (int)toplamKomut.ExecuteScalar(); // Sorguyu çalýþtýrýr ve sonucu alýr
                lblToplamPersonel.Text = "Toplam Personel Sayýsý: " + toplamPersonel; // Toplam personel sayýsýný label'a atar

                // 3. Ortalama süre
                SqlCommand ortCmd = new SqlCommand("SELECT AVG(DATEDIFF(DAY, girisTarihi, cikisTarihi)) FROM Personeller WHERE cikisTarihi IS NOT NULL", baglanti); // Personeller tablosunda girisTarihi ve cikisTarihi arasýndaki ortalama süreyi alýr
                object ortResult = ortCmd.ExecuteScalar(); // Sorguyu çalýþtýrýr ve sonucu alýr
                double ortalamaSaat = (ortResult != DBNull.Value) ? Convert.ToDouble(ortResult) : 0; // Eðer sonuç null deðilse, sonucu double'a çevirir, aksi halde 0 atar
                lblOrtalamaSaat.Text = "Ortalama Çalýþma Süresi: " + Math.Round(ortalamaSaat, 1) + " saat"; // Ortalama süreyi label'a atar ve bir ondalýk basamakla yuvarlar
            }

        }
        public void BilgileriGoster()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                SqlDataAdapter da2 = new SqlDataAdapter("SELECT ID, BirimID, Ad, Soyad, girisTarihi, Durum  FROM Personeller", baglanti); // Personeller tablosundan tüm verileri alýr
                DataSet ds2 = new DataSet(); // Yeni bir DataSet oluþturur
                baglanti.Open();
                da2.Fill(ds2, "Personeller"); // DataAdapter ile verileri DataSet'e doldurur
                dataGridView2.DataSource = ds2.Tables["Personeller"]; // DataGridView'e DataSet'teki Personeller tablosunu atar
            }
        }
        public void BilgileriGosterBirim()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                // 4. Birim bazlý personel sayýsý
                SqlDataAdapter da1 = new SqlDataAdapter(@"SELECT b.Ad AS BirimAdý, COUNT(p.ID) AS PersonelSayýsý FROM Personeller p JOIN Birim b ON p.BirimID = b.BirimID GROUP BY b.Ad", baglanti); // Personeller tablosunu Birim tablosuyla birleþtirerek her birimin personel sayýsýný alýr
                DataTable dt1 = new DataTable(); // Sonuçlarý tutacak bir DataTable oluþturur
                da1.Fill(dt1); // Sorgu sonucunu DataTable'a doldurur
                dataGridView1.DataSource = dt1; // DataGridView'e DataTable'ý atar
            }
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            //Ad boþ býkalýlmamasý için
            if (string.IsNullOrWhiteSpace(txtAd.Text)) // Ad alanýnýn boþ veya sadece boþluk karakterlerinden oluþup oluþmadýðýný kontrol eder
            {
                MessageBox.Show("Lütfen adýnýzý girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //Soyad boþ býkalýlmamasý için
            if (string.IsNullOrWhiteSpace(txtSoyad.Text)) // Soyad alanýnýn boþ veya sadece boþluk karakterlerinden oluþup oluþmadýðýný kontrol eder
            {
                MessageBox.Show("Lütfen soyadýnýzý girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int birimID = ((KeyValuePair<int, string>)cmbBirim.SelectedItem).Key; // ComboBox'tan seçilen birimin ID'sini alýr

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO Personeller (BirimID, Ad, Soyad, girisTarihi, cikisTarihi, Durum) VALUES (@BirimID, @Ad, @Soyad, @Giris, NULL, @Durum)", baglanti); // Personeller tablosuna yeni bir kayýt eklemek için SQL komutu hazýrlar

                komut.Parameters.AddWithValue("@BirimID", birimID); // Seçilen birimin ID'sini parametre olarak ekler
                komut.Parameters.AddWithValue("@Ad", txtAd.Text);
                komut.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
                komut.Parameters.AddWithValue("@Durum", chkDurum.Checked ? 1 : 0);  // Durum alanýný kontrol eder ve 1 (aktif) veya 0 (pasif) olarak ayarlar

                DateTime girisTarihi;
                if (!DateTime.TryParse(txtGirisTarihi.Text, out girisTarihi)) // Giriþ tarihi alanýnýn geçerli bir tarih olup olmadýðýný kontrol eder
                {
                    MessageBox.Show("Tarih formatý hatalýdýr. Örnek: 2025-06-01", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                komut.Parameters.AddWithValue("@Giris", girisTarihi);

                komut.ExecuteNonQuery(); // Sorguyu çalýþtýrýr ve veritabanýna yeni personel kaydýný ekler
            }

            MessageBox.Show("Kayýt baþarýyla eklendi.", "Tamamlandý", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            BilgileriGoster(); // Personel listesini günceller
            BilgileriGosterBirim(); // Birim bazlý personel sayýsýný günceller
            txtAd.Text = "";
            txtSoyad.Text = ""; // Ad ve Soyad alanlarýný temizler
        }

        private void btnGecis_Click(object sender, EventArgs e)
        {
            Form2 digerSayfa = new Form2();
            digerSayfa.Show();
            this.Hide(); 
        }

        private void cmbBirim_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
