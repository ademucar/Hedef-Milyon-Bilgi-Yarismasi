using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // SQL Server ile veritabanı işlemleri (Okuma/Silme) yapabilmek için gerekli kütüphane.
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AYARLAR : Form // Soruları listelediğimiz ve sildiğimiz Admin Paneli formumuz.
    {
        // Veritabanına (MilyonerDB) bağlanmak için kullanacağımız köprü adresini global (her metottan erişilebilir) olarak tanımlıyoruz.
        string baglantiCumlesi = @"Server=.\SQLEXPRESS; Database=MilyonerDB; Trusted_Connection=True;";

        public AYARLAR()
        {
            InitializeComponent(); // Form üzerindeki bileşenleri (Butonlar, DataGridView vb.) çizen ve hazırlayan standart metot.
        }

        // FORM YÜKLENDİĞİNDE
        private void Form8_Load(object sender, EventArgs e)
        {
            // --- DATAGRIDVIEW GÖRSEL VE İŞLEVSEL TASARIMI ---
            // Liderlik tablosunda yaptığımız gibi admin paneli tablosunu da uzay/neon (Dark) temasına uygun renklendiriyoruz.
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(10, 10, 30); // Hücrelerin genel arka plan rengi.
            dataGridView1.DefaultCellStyle.ForeColor = Color.White; // Hücre içindeki yazıların rengi.

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 50); // Okumayı kolaylaştırmak için ardışık (çift/tek) satırların rengi.
            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 150, 200); // Sütun başlıklarının arka plan rengi.
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // Sütun başlıklarının yazı rengi.

            dataGridView1.BackgroundColor = Color.FromArgb(10, 10, 30); // Tabloda veri olmayan boş arka planın rengi.
            dataGridView1.GridColor = Color.FromArgb(0, 100, 150); // Satır ve sütunları ayıran çizgilerin (Grid) rengi.

            dataGridView1.AllowUserToAddRows = false; // Kullanıcının en alta tıklayarak SQL'den bağımsız yeni satır eklemesini engelliyoruz.
            dataGridView1.RowHeadersVisible = false; // En soldaki gereksiz ok sütununu gizliyoruz.
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Tıklandığında sadece hücreyi değil, tüm satırı boydan boya seç.

            dataGridView1.EnableHeadersVisualStyles = false; // Kendi renklerimizin Windows'un standart tasarımını ezmesi için görsel stilleri kapatıyoruz.
            dataGridView1.ClearSelection(); // İlk açıldığında otomatik seçili gelen ilk satırın vurgusunu kaldırıyoruz.

            // Satır seçildiğinde Windows'un attığı mavi rengi iptal edip tablonun kendi neon renklerinin korunmasını sağlıyoruz.
            dataGridView1.DefaultCellStyle.SelectionBackColor = dataGridView1.DefaultCellStyle.BackColor;
            dataGridView1.DefaultCellStyle.SelectionForeColor = dataGridView1.DefaultCellStyle.ForeColor;
            dataGridView1.AlternatingRowsDefaultCellStyle.SelectionBackColor = dataGridView1.AlternatingRowsDefaultCellStyle.BackColor;
            dataGridView1.AlternatingRowsDefaultCellStyle.SelectionForeColor = dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor;

            {
                // İşlevsel ayarları ve veritabanı bağlantısını çökme ihtimaline karşı Try-Catch bloğu içine alıyoruz.
                try
                {
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // İşlevsel olarak da satır seçme modunu garantiliyoruz.
                    dataGridView1.MultiSelect = false; // Aynı anda birden fazla satır (soru) seçilip yanlışlıkla silinmesini engelliyoruz.
                    dataGridView1.ReadOnly = true; // Tablonun içine çift tıklayarak Excel gibi veri değiştirilmesini (Salt Okunur yaparak) engelliyoruz.
                    dataGridView1.AllowUserToAddRows = false; // Satır eklemeyi tekrar kilitliyoruz.
                    dataGridView1.AllowUserToDeleteRows = false; // Klavyeden 'Delete' tuşuna basarak satır silinmesini engelliyoruz (Sadece bizim butonla silinecek).
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Sütun genişliklerinin pencereye tam sığması için otomatik genişletiyoruz.

                    SorulariGetir(); // Tüm güvenlik ve tasarım ayarları bitince veritabanından soruları çekip tabloya dolduruyoruz.
                }
                catch (Exception ex)
                {
                    // Form açılırken bir hata olursa sessizce çökmesin, bize nerede hata olduğunu söylesin.
                    MessageBox.Show("Form9_Load hata:\n" + ex.ToString());
                }
            }

        }

        // VERİTABANINDAN SORULARI ÇEKEN METOT
        private void SorulariGetir()
        {
            try
            {
                // Bellek (RAM) dostu 'using' bloğu ile SQL bağlantımızı açıyoruz.
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = "SELECT * FROM Sorular"; // Sorular tablosundaki tüm verileri (kolonları) getiren basit seçme sorgusu.

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti); // SQL ile C# arasında veri taşıyan kurye nesnemiz.
                    DataTable dt = new DataTable(); // Verileri geçici olarak tutacağımız sanal tablo.

                    da.Fill(dt); // Kuryeyi (DataAdapter) çalıştırıp sanal tablomuzu dolduruyoruz.
                    dataGridView1.DataSource = dt; // Ekranda gördüğümüz grid'in veri kaynağını bu sanal tabloya bağlıyoruz.
                }

                // Ekranda ID sütunu görünmesin (Çünkü oyuncu ID'yi görmemeli, biz arka planda kullanacağız).
                if (dataGridView1.Columns.Contains("ID"))
                    dataGridView1.Columns["ID"].Visible = false;

                // Soru cümlesi genelde uzun olduğu için o sütunun genişliğini diğer şıklara göre daha büyük (250) yapıyoruz.
                if (dataGridView1.Columns.Contains("SoruMetni"))
                    dataGridView1.Columns["SoruMetni"].FillWeight = 250;
            }
            catch (Exception ex)
            {
                // Veritabanına bağlanılamazsa hata yakalayıcı devreye girer.
                MessageBox.Show("SorulariGetir hata:\n" + ex.ToString());
            }
        }

        // SEÇİLİ SORUYU SİL BUTONU (Button1)
        private void button1_Click(object sender, EventArgs e)
        {
            // Kullanıcı hiçbir satır seçmeden butona bastıysa, hata vermemek için uyar ve metottan çık (Return).
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz soruyu seçin.");
                return;
            }

            try
            {
                // Seçilen satırdaki gizli 'ID' bilgisini alıp int (sayısal) değere çeviriyoruz ki SQL'de kimi sileceğimizi bilelim.
                int secilenID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);

                // Onay kutusunda (Emin misiniz mesajında) hangi soruyu sildiğini göstermek için sorunun metnini çekiyoruz.
                string soruMetni = dataGridView1.SelectedRows[0].Cells["SoruMetni"].Value.ToString();

                // Kullanıcıya kritik (Warning) simgeli ve Evet/Hayır seçenekli bir uyarı kutusu (DialogResult) gösteriyoruz.
                DialogResult sonuc = MessageBox.Show(
                    "Seçili soruyu silmek istediğinize emin misiniz?\n\n" + soruMetni,
                    "Soru Sil",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                // Eğer kullanıcı silme işlemine "Evet" derse...
                if (sonuc == DialogResult.Yes)
                {
                    SoruyuSil(secilenID); // Bulduğumuz o gizli ID numarasını SQL silme metodumuza gönderiyoruz.
                    SorulariGetir(); // Silme işlemi bitince tablonun güncel halini göstermek için verileri SQL'den baştan çekiyoruz (Refresh).
                }
            }
            catch (Exception ex)
            {
                // Tür dönüşümü (Convert) veya hücre seçimi sırasında hata çıkarsa program çökmesin.
                MessageBox.Show("Silme işleminde hata oluştu:\n" + ex.Message);
            }
        }

        // VERİTABANINDAN FİZİKSEL SİLME İŞLEMİNİ YAPAN METOT
        private void SoruyuSil(int id)
        {
            // Yine güvenli using bloğu.
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                // Belirli bir ID'ye sahip satırı silen DELETE sorgumuz.
                string sorgu = "DELETE FROM Sorular WHERE ID = @id";

                // Hem komutu hem de bağlantıyı using içine alıyoruz ki sızıntı sıfır olsun.
                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    // Güvenlik (SQL Injection koruması) için ID değerini direkt metne eklemek yerine parametre (@id) olarak atıyoruz.
                    komut.Parameters.AddWithValue("@id", id);

                    baglanti.Open(); // Kapıyı açıyoruz.
                    komut.ExecuteNonQuery(); // Veritabanına "Sil!" komutunu fiziksel olarak işletiyoruz.
                }
            }

            MessageBox.Show("Soru başarıyla silindi."); // İşlem bitince kullanıcıya başarı mesajı veriyoruz.
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Hücrenin içine (yazıya) tıklanınca ekstra bir işlem yapmasına gerek yok.
        }

        // SORU EKLE BUTONU (Button2)
        private void button2_Click(object sender, EventArgs e)
        {
            Form9 soruEkle = new Form9(); // Yeni soru ekleme formunu (Form9) bellekte yaratıyoruz.

            // Soru ekleme penceresi açıkken arkadaki ayarlar paneline müdahale edilmesini (ShowDialog ile) engelliyoruz.
            soruEkle.ShowDialog();
        }
    }
}