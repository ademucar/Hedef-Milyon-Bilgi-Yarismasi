using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Windows'un form ve buton gibi görsel araçlarını kullanmamızı sağlayan temel kütüphane.

namespace WindowsFormsApp1
{
    public partial class Form2 : Form // Ana menümüzün miras aldığı temel Form sınıfı.
    {
        // --- 1. GLOBAL DEĞİŞKENLER ---
        // Arka planda çalacak olan efsane yarışma müziğimizi projenin kaynaklarından çekip oynatıcı nesnemize yüklüyoruz.
        System.Media.SoundPlayer oynatici = new System.Media.SoundPlayer(Properties.Resources.milyon_ses);

        // Müziğin çalıp çalmadığını hafızada tutacağımız mantıksal (boolean) anahtarımız. İlk açılışta çaldığı için 'true' yapıyoruz.
        bool muzikCaliyor = true;

        public Form2()
        {
            InitializeComponent(); // Ana menüdeki tüm butonları ve arka planı ekrana çizen standart başlatma metodu.
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Tasarım ekranında logoya yanlışlıkla çift tıklandığı için oluşan boş tıklama olayı (Event).
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Etikete tıklanma durumu (İçi boş bırakıldı çünkü herhangi bir işlem yapmasını istemiyoruz).
        }

        // OYUNA BAŞLA BUTONU (Button1)
        private void button1_Click(object sender, EventArgs e)
        {
            oynatici.Stop(); // Yarışmaya geçerken menü müziğini tamamen susturuyoruz ki kafa karıştırmasın.

            // Oyunun asıl motoru olan Form1'i bellekte yeni bir nesne (oyunEkrani) olarak üretiyoruz.
            Form1 oyunEkrani = new Form1();
            oyunEkrani.Show(); // Oyun formunu ekranda görünür yapıyoruz.

            // Bulunduğumuz giriş ekranını kapatmak yerine gizliyoruz (Hide), böylece arka planda bekleyebiliyor.
            this.Hide();
        }

        // EMEĞİ GEÇENLER BUTONU (Button2)
        private void button2_Click(object sender, EventArgs e)
        {
            Form7 emegiGecenlerEkrani = new Form7(); // Form7'den yeni bir pencere oluşturuyoruz.

            // ShowDialog() kullanıyoruz ki credits ekranı açıkken oyuncu arkadaki ana menü butonlarına tıklayamasın.
            emegiGecenlerEkrani.ShowDialog();
        }

        // ÇIKIŞ BUTONU (Button3)
        private void button3_Click_1(object sender, EventArgs e)
        {
            Application.Exit(); // Uygulamayı arka plandaki tüm görevleriyle birlikte komple kapatan komut.
        }

        // FORM YÜKLENDİĞİNDE (Açıldığında)
        private void Form2_Load(object sender, EventArgs e)
        {
            oynatici.PlayLooping(); // Menü açılır açılmaz müziğin sürekli olarak (döngü halinde) çalmasını sağlıyoruz.
        }

        // LİDERLİK TABLOSU BUTONU (Button4)
        private void button4_Click(object sender, EventArgs e)
        {
            Form5 liderlikEkrani = new Form5(); // Skorların olduğu Form5'i belleğe alıyoruz.

            // Tablo penceresi kapanmadan menüde başka işlem yapılmasını engellemek için diyalog olarak açıyoruz.
            liderlikEkrani.ShowDialog();
        }

        // AYARLAR / YÖNETİCİ GİRİŞİ BUTONU (Button5)
        private void button5_Click(object sender, EventArgs e)
        {
            // Yeni bir form (tasarım) sayfası eklemek yerine, C# kodlarıyla dinamik (çalışma zamanlı) bir form üretiyoruz.
            Form sifreEkrani = new Form();
            sifreEkrani.Width = 300; // Pencere genişliği.
            sifreEkrani.Height = 220; // Pencere yüksekliği.
            sifreEkrani.Text = "Yönetici Girişi"; // Pencerenin üst başlığı.
            sifreEkrani.FormBorderStyle = FormBorderStyle.FixedDialog; // Kenarlarından tutup büyütülmesini engelliyoruz.
            sifreEkrani.StartPosition = FormStartPosition.CenterParent; // Tam ana menünün ortasında açılmasını sağlıyoruz.
            sifreEkrani.MinimizeBox = false; // Simge durumuna küçültme butonunu gizliyoruz.
            sifreEkrani.MaximizeBox = false; // Tam ekran yapma butonunu gizliyoruz.

            // Kullanıcıdan bilgi alacağımız metin kutularını ve etiketlerini kodla oluşturup koordinatlarını (Left, Top) veriyoruz.
            Label kullaniciYazi = new Label() { Left = 20, Top = 20, Width = 250, Text = "Kullanıcı Adı:" };
            TextBox kullaniciKutusu = new TextBox() { Left = 20, Top = 45, Width = 240 };

            Label sifreYazi = new Label() { Left = 20, Top = 80, Width = 250, Text = "Şifre:" };
            TextBox sifreKutusu = new TextBox() { Left = 20, Top = 105, Width = 240, PasswordChar = '*' }; // Şifre girerken ekranda karakter yerine yıldız (*) çıkmasını sağlıyoruz.

            Button tamamButonu = new Button() { Text = "Giriş", Left = 160, Top = 140, Width = 100 }; // Giriş butonumuzu yaratıyoruz.

            // --- KONTROL MEKANİZMASI ---
            // Lambda (=>) ifadesiyle "Giriş" butonuna basıldığında anında çalışacak olan doğruluğu kontrol eden kısa metot.
            tamamButonu.Click += (s, args) =>
            {
                // Kullanıcı adını 'admin', şifreyi '1234' olarak kontrol ediyoruz (Hardcoded doğrulama).
                if (kullaniciKutusu.Text == "admin" && sifreKutusu.Text == "1234")
                {
                    // BİLGİLER DOĞRUYSA: Diyalog sonucunu 'OK' olarak işaretleyip şifre penceresini kapatıyoruz.
                    sifreEkrani.DialogResult = DialogResult.OK;
                }
                else
                {
                    // BİLGİLER YANLIŞSA: Formu kapatmıyoruz, hata mesajı verip tekrar denemesini istiyoruz.
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre girdiniz!", "Güvenlik Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    sifreKutusu.Clear(); // Güvenlik için yanlış girilen şifre kutusunu boşaltıyoruz.
                    kullaniciKutusu.Focus(); // Oyuncunun tekrar tıklamasına gerek kalmasın diye imleci direkt kullanıcı adı kutusuna taşıyoruz.
                }
            };

            // Kodla ürettiğimiz tüm bu araçları (TextBox, Button) dinamik formumuzun içine fiziksel olarak ekliyoruz.
            sifreEkrani.Controls.Add(kullaniciYazi);
            sifreEkrani.Controls.Add(kullaniciKutusu);
            sifreEkrani.Controls.Add(sifreYazi);
            sifreEkrani.Controls.Add(sifreKutusu);
            sifreEkrani.Controls.Add(tamamButonu);
            sifreEkrani.AcceptButton = tamamButonu; // Klavyeden 'Enter' tuşuna basıldığında otomatik olarak 'tamamButonu'nun çalışmasını sağlıyoruz.

            // Şifre penceresini ekranda gösteriyoruz. Eğer kapandığında dönen sonuç 'OK' ise (yani şifre doğru bilindiyse)...
            if (sifreEkrani.ShowDialog() == DialogResult.OK)
            {
                AYARLAR ayarlarEkrani = new AYARLAR(); // Ayarlar formunu bellekte oluştur.
                ayarlarEkrani.ShowDialog(); // Admin paneline (Ayarlar ekranına) giriş yap!
            }
        }

        // NASIL OYNANIR BUTONU (Button6)
        private void button6_Click(object sender, EventArgs e)
        {
            Form6 nasilOynanirEkrani = new Form6(); // Form6'yı (Kurallar ekranını) oluşturuyoruz.

            // Kuralları okurken arkadaki menüye müdahale edilemesin diye Dialog olarak açıyoruz.
            nasilOynanirEkrani.ShowDialog();
        }

        // SES AÇMA/KAPATMA BUTONU (Button7)
        private void button7_Click(object sender, EventArgs e)
        {
            // Global 'muzikCaliyor' değişkenini kontrol ederek sesin anlık durumunu anlıyoruz (Durum/State Yönetimi).
            if (muzikCaliyor == true)
            {
                oynatici.Stop(); // Çalıyorsa durdur.
                muzikCaliyor = false; // Sistemin hatırlaması için değişkeni false olarak güncelliyoruz.
            }
            else
            {
                oynatici.PlayLooping(); // Duruyorsa tekrar baştan ve döngülü çalmaya başlat.
                muzikCaliyor = true; // Sistemin hatırlaması için değişkeni true olarak güncelliyoruz.
            }
        }
    }
}