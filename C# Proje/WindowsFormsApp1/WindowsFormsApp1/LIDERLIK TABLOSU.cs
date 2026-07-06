using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // SQL Server ile haberleşmemizi sağlayan özel veritabanı kütüphanesini projeye dahil ediyoruz.

namespace WindowsFormsApp1
{
    public partial class Form5 : Form // Liderlik Tablosu ekranımızın sınıfı.
    {
        // Veritabanına (MilyonerDB) bağlanmak için yol haritamızı (Connection String) formun en üstünde global olarak tanımlıyoruz.
        string baglantiCumlesi = @"Server=.\SQLEXPRESS; Database=MilyonerDB; Trusted_Connection=True;";

        public Form5()
        {
            InitializeComponent(); // Form üzerindeki ızgarayı (DataGridView) ve diğer araçları ekrana çizen metot.
        }

        // FORM YÜKLENDİĞİNDE
        private void Form5_Load(object sender, EventArgs e)
        {
            SkorlariYukle(); // Form açılır açılmaz skorları SQL'den çekip tabloya dolduracak olan metodumuzu tetikliyoruz.
        }

        // LİDERLİK TABLOSUNU DOLDURAN ÖZEL METOT
        public void SkorlariYukle()
        {
            // Try-Catch bloğu: Veritabanına bağlanılamazsa veya bir hata çıkarsa programın çökmesini engeller, güvenli bir şekilde hatayı yakalar.
            try
            {
                // Bağlantı nesnemizi 'using' bloğu içinde oluşturuyoruz ki veriyi çektikten sonra bağlantı otomatik olarak kapatılsın (Memory Leak önlemi).
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    // SQL Sorgumuz: En yüksek parayı kazanan (ORDER BY KazanilanPara DESC) ilk 10 kişiyi (TOP 10) getirir. 
                    // Sütun başlıkları çirkin durmasın diye 'AS [Yarışmacı]' diyerek isimlendirmeleri (Alias) SQL tarafında yapıyoruz.
                    string sorgu = "SELECT TOP 10 OyuncuAdi AS [Yarışmacı], KazanilanPara AS [Ödül], Tarih FROM Skorlar ORDER BY KazanilanPara DESC, Tarih DESC";

                    // SqlDataAdapter: Veritabanı ile programımız (DataTable) arasında veri taşıyan köprü görevi görür.
                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);

                    // DataTable: SQL'den gelen verileri programın hafızasında (RAM) geçici olarak tutacağımız sanal tablo.
                    DataTable dt = new DataTable();

                    // Köprüyü çalıştırıp sanal tablomuzu SQL'den gelen o ilk 10 kişiyle dolduruyoruz.
                    da.Fill(dt);

                    // Ekranda gördüğümüz DataGridView (ızgara) nesnesinin veri kaynağını, az önce doldurduğumuz bu sanal tabloya bağlıyoruz.
                    dataGridView1.DataSource = dt;

                    // --- DATAGRIDVIEW GÖRSEL ÖZELLEŞTİRME (UI TASARIMI) ---
                    // Tablonun genel arka plan rengini uzay/neon konseptine uygun olarak koyu lacivert (10, 10, 30) yapıyoruz.
                    dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(10, 10, 30);
                    // İçindeki yazıların rengini belirgin olması için beyaz yapıyoruz.
                    dataGridView1.DefaultCellStyle.ForeColor = Color.White;

                    // Satırların daha rahat okunabilmesi için bir satırı koyu, diğer satırı bir tık daha açık renk (Zebra deseni) yapıyoruz.
                    dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 50);
                    dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;

                    // En üstteki başlık (Sütun isimleri) satırının arka planını parlak mavi yapıyoruz.
                    dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 150, 200);
                    dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // Başlık yazı rengi.

                    dataGridView1.BackgroundColor = Color.FromArgb(10, 10, 30); // Izgaranın boş kalan (veri olmayan) kısmının arka plan rengi.
                    dataGridView1.GridColor = Color.FromArgb(0, 100, 150); // Satır ve sütunları ayıran o ince çizgilerin (Grid) rengi.

                    dataGridView1.AllowUserToAddRows = false; // Kullanıcının tablonun en altına tıklayıp yeni boş bir satır eklemesini engelliyoruz.
                    dataGridView1.RowHeadersVisible = false; // Tablonun en solunda çıkan gereksiz boş seçici ok sütununu tamamen gizliyoruz.
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Bir hücreye tıklanınca sadece o hücreyi değil, bütün satırı boydan boya seçmesini sağlıyoruz.

                    dataGridView1.EnableHeadersVisualStyles = false; // İşletim sisteminin varsayılan başlık tasarımını ezip, kendi verdiğimiz renklerin geçerli olmasını sağlıyoruz.
                    dataGridView1.ClearSelection(); // Form açıldığında en üstteki satırın otomatik olarak mavi seçili gelmesini (Focus) engelliyoruz.

                    // Windows'un satır seçildiğinde attığı o çirkin standart mavi vurgu rengini iptal edip, satırın kendi orijinal renginde kalmasını sağlıyoruz.
                    dataGridView1.DefaultCellStyle.SelectionBackColor = dataGridView1.DefaultCellStyle.BackColor;
                    dataGridView1.DefaultCellStyle.SelectionForeColor = dataGridView1.DefaultCellStyle.ForeColor;
                    dataGridView1.AlternatingRowsDefaultCellStyle.SelectionBackColor = dataGridView1.AlternatingRowsDefaultCellStyle.BackColor;
                    dataGridView1.AlternatingRowsDefaultCellStyle.SelectionForeColor = dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor;
                }
            }
            catch (Exception ex)
            {
                // Eğer SQL Server kapalıysa veya şifre yanlışsa program çökmek yerine bu hatayı yakalayıp kibarca ekranda gösterir.
                MessageBox.Show("Skorlar yüklenirken hata oluştu: " + ex.Message);
            }
        }

        // ÇIKIŞ/KAPAT ETİKETİ
        private void label1_Click(object sender, EventArgs e)
        {
            this.Close(); // Tasarım ekranındaki 'X' veya 'Geri' yazısına (label) tıklandığında sadece bu tablo formunu kapatır.
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Hücrenin içine tıklandığında özel bir işlem yapmıyoruz, o yüzden boş bırakıldı.
        }
    }
}