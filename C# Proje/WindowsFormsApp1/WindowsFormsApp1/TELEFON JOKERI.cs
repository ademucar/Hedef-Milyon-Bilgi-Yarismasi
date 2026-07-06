using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form4 : Form // Telefon rehberi ekranımızın temel Form sınıfı.
    {
        // Ana oyun formuna (Form1) oyuncunun kimi seçtiğini iletebilmek için public (diğer formlardan erişilebilir) bir değişken tanımlıyoruz.
        public string SecilenKisi = "";

        public Form4()
        {
            InitializeComponent(); // Form üzerindeki bileşenleri (butonlar, arkaplan vb.) bellekte oluşturup çizen standart metot.

            // Formun boyutu çalışma zamanında değişirse (büyütülür/küçültülürse) butonların kaymasını engellemek için Resize (Yeniden Boyutlandırma) olayını dinlemeye alıyoruz.
            this.Resize += Form4_Resize;
        }

        // FORM AÇILDIĞINDA ÇALIŞACAK KODLAR
        private void Form4_Load(object sender, EventArgs e)
        {
            CenterLabels(); // Form ilk yüklendiğinde butonları arka plan grafiğine göre tam merkeze oturtacak hizalama metodumuzu çağırıyoruz.
        }

        // FORM BOYUTU DEĞİŞTİĞİNDE ÇALIŞACAK KODLAR
        private void Form4_Resize(object sender, EventArgs e)
        {
            CenterLabels(); // Ekran her boyut değiştirdiğinde koordinatları tekrar hesaplatıp butonların yerini güncelliyoruz (Responsive Tasarım Mantığı).
        }

        // BUTONLARI MATEMATİKSEL OLARAK EKRANIN ORTASINA HİZALAYAN ÖZEL METODUMUZ
        private void CenterLabels()
        {
            // Ekranın iç genişliğinin (ClientSize.Width) tam yarısını alarak X (yatay) eksenindeki kesin merkez noktasını buluyoruz.
            int centerX = this.ClientSize.Width / 2;

            // Ekranın o anki toplam yüksekliğini Y (dikey) eksenindeki hesaplamalar için bir değişkene alıyoruz.
            int totalHeight = this.ClientSize.Height;

            // --- 1. YATAYDA (X EKSENİNDE) ORTALAMA ---
            // Sadece merkeze koymak yetmez, butonun kendi genişliğinin yarısını da çıkarıyoruz ki butonun sol köşesi değil, tam göbeği merkeze otursun.
            button1.Left = centerX - (button1.Width / 2);
            button2.Left = centerX - (button2.Width / 2);
            button3.Left = centerX - (button3.Width / 2);

            // --- 2. DİKEY (Y EKSENİNDE) DAĞILIM ---
            // Butonların arkadaki altıgen tasarıma kusursuz oturması için ekran yüksekliğinin belirli yüzdelerini (oranlarını) kullanıyoruz.
            button2.Top = (int)(totalHeight * 0.21); // İkinci butonu ekran yüksekliğinin %21'lik üst dilimine yerleştir.
            button3.Top = (int)(totalHeight * 0.45); // Üçüncü butonu ekran yüksekliğinin %45'lik (hemen hemen orta) dilimine yerleştir.
            button1.Top = (int)(totalHeight * 0.67); // Birinci butonu ekran yüksekliğinin %67'lik alt dilimine yerleştir.
        }

        // 1. KİŞİ (GÜRKAN KAPLAN) SEÇİLDİĞİNDE
        private void button1_Click(object sender, EventArgs e)
        {
            SecilenKisi = "GÜRKAN KAPLAN"; // Form1'den okunacak olan genel (public) değişkene bu ismi kaydediyoruz.
            this.Close(); // Seçim yapıldığı an rehber penceresini kapatıp arka planda bekleyen oyuna (Form1) dönüş yapıyoruz.
        }

        // 2. KİŞİ (BÜLENT SAKA) SEÇİLDİĞİNDE
        private void button2_Click(object sender, EventArgs e)
        {
            SecilenKisi = "BÜLENT SAKA"; // Değişkene Bülent Saka'yı ata.
            this.Close(); // Pencereyi kapat ve oyuna dön.
        }

        // 3. KİŞİ (ALPER ODABAŞ) SEÇİLDİĞİNDE
        private void button3_Click(object sender, EventArgs e)
        {
            SecilenKisi = "ALPER ODABAŞ"; // Değişkene Alper Odabaş'ı ata.
            this.Close(); // Pencereyi kapat ve oyuna dön.
        }
    }
}