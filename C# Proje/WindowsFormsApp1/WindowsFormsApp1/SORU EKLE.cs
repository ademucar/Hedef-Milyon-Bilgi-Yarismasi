using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // Veritabanına (SQL Server) veri eklemek (INSERT) için gerekli kütüphanemiz.
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form9 : Form // Yeni Soru Ekleme ekranımızın sınıfı.
    {
        // Veritabanına bağlanmak için global yol haritamız.
        string baglantiCumlesi = @"Server=.\SQLEXPRESS; Database=MilyonerDB; Trusted_Connection=True;";

        // Kullanıcı aksini seçene kadar varsayılan (default) zorluk seviyesini 'Orta' olarak belirliyoruz.
        string secilenZorluk = "Orta";

        public Form9()
        {
            InitializeComponent(); // Form üzerindeki metin kutularını ve butonları çizen standart başlatıcı.
        }

        // FORM YÜKLENDİĞİNDE
        private void Form9_Load(object sender, EventArgs e)
        {
            // Form açılır açılmaz içinde eskiden kalan bir metin varsa diye tüm kutuları (TextBox) temizliyoruz.
            // textBox1.Clear(); // ID sütunu SQL'de 'Identity' (Otomatik artan) olduğu için bizim göndermemize gerek yok, bu yüzden kapalı (yorum satırı).
            textBox2.Clear(); // Soru metni
            textBox3.Clear(); // A şıkkı
            textBox4.Clear(); // B şıkkı
            textBox5.Clear(); // C şıkkı
            textBox6.Clear(); // D şıkkı
            textBox7.Clear(); // Doğru Şık harfi

            // Butonların üzerindeki yazıları kodla (Run-time) belirliyoruz. Bu yöntem, tasarım ekranında hata yapılsa bile programın doğru çalışmasını garantiler.
            button1.Text = "KOLAY";
            button2.Text = "ORTA";
            button3.Text = "ZOR";
            button4.Text = "TEMİZLE";
            button5.Text = "KAYDET";

            // Form açılışında zorluk 'Orta' olduğu için, Orta butonunun sarı çerçeveli gelmesi adına metodumuzu tetikliyoruz.
            ZorlukSec("Orta");
        }

        // KOLAY ZORLUK BUTONU (Button1)
        private void button1_Click(object sender, EventArgs e)
        {
            ZorlukSec("Kolay"); // Seçimi 'Kolay' yap ve ilgili butonu sarıya boya.
        }

        // ORTA ZORLUK BUTONU (Button2)
        private void button2_Click(object sender, EventArgs e)
        {
            ZorlukSec("Orta"); // Seçimi 'Orta' yap ve ilgili butonu sarıya boya.
        }

        // ZOR ZORLUK BUTONU (Button3)
        private void button3_Click(object sender, EventArgs e)
        {
            ZorlukSec("Zor"); // Seçimi 'Zor' yap ve ilgili butonu sarıya boya.
        }

        // KULLANICI DENEYİMİ (UX) - SEÇİLİ ZORLUK BUTONUNU VURGULAYAN ÖZEL METOT
        private void ZorlukSec(string zorluk)
        {
            secilenZorluk = zorluk; // Global değişkenimizi tıklanan butona göre güncelliyoruz.

            // Hangi butona tıklandıysa onun etrafına 1 piksel kalınlığında sarı çerçeve (Border) çiziyoruz, diğerlerinin çerçevesini sıfırlıyoruz.
            if (zorluk == "Kolay")
            {
                button1.FlatAppearance.BorderColor = Color.Yellow; // Kolay butonuna sarı çerçeve ver.
                button1.FlatAppearance.BorderSize = 1; // Çerçeve kalınlığını 1 yap (Görünür kıl).
                button2.FlatAppearance.BorderSize = 0; // Orta butonunun çerçevesini sil.
                button3.FlatAppearance.BorderSize = 0; // Zor butonunun çerçevesini sil.
            }
            if (zorluk == "Orta")
            {
                button2.FlatAppearance.BorderColor = Color.Yellow;
                button2.FlatAppearance.BorderSize = 1;
                button1.FlatAppearance.BorderSize = 0;
                button3.FlatAppearance.BorderSize = 0;
            }
            if (zorluk == "Zor")
            {
                button3.FlatAppearance.BorderColor = Color.Yellow;
                button3.FlatAppearance.BorderSize = 1;
                button2.FlatAppearance.BorderSize = 0;
                button1.FlatAppearance.BorderSize = 0;
            }
        }

        // KAYDET BUTONU (Button5)
        private void button5_Click(object sender, EventArgs e)
        {
            // KULLANICI HATALARINI ÖNLEME (Data Validation)
            // Trim() metodu çok önemlidir: Kullanıcı boşluk tuşuna basıp yanlışlıkla boşluk (space) girdiyse, Trim bu boşlukları tıraşlar ve veritabanına temiz veri gider.
            string soru = textBox2.Text.Trim();
            string a = textBox3.Text.Trim();
            string b = textBox4.Text.Trim();
            string c = textBox5.Text.Trim();
            string d = textBox6.Text.Trim();

            // Doğru şıkkı hem boşluklardan arındırıyoruz hem de (ToUpper) büyük harfe çeviriyoruz ki oyuncu küçük 'a' yazsa bile sistem büyük 'A' olarak kaydetsin.
            string dogruSik = textBox7.Text.Trim().ToUpper();

            // 1. KONTROL: Herhangi bir alan boş bırakılmış mı?
            if (soru == "" || a == "" || b == "" || c == "" || d == "" || dogruSik == "")
            {
                MessageBox.Show("Tüm Alanlar Doldurulmalı !."); // Uyarı ver.
                return; // Alan boşsa aşağıdaki SQL kodlarına hiç girme, metodu burada kes.
            }

            // 2. KONTROL: Doğru şık kutusuna X, Y, Z gibi saçma harfler girilmiş mi?
            if (dogruSik != "A" && dogruSik != "B" && dogruSik != "C" && dogruSik != "D")
            {
                MessageBox.Show("Doğru Şık Sadece A, B, C Veya D Olabilir."); // Uyarı ver.
                return; // Metodu kes.
            }

            // 3. KONTROL: VERİTABANINA YAZMA İŞLEMİ (Try-Catch ile güvenli bölgede yapıyoruz)
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open(); // Bağlantıyı açıyoruz.

                    // SQL'e veri ekleme (INSERT INTO) sorgumuz. @ işaretiyle parametre kullanacağımızı belirtiyoruz.
                    string sorgu = @"INSERT INTO Sorular
                    (SoruMetni, CevapA, CevapB, CevapC, CevapD, DogruSIK, Zorluk)
                    VALUES
                    (@SoruMetni, @CevapA, @CevapB, @CevapC, @CevapD, @DogruSIK, @Zorluk)";

                    // SqlCommand nesnesini de using bloğuna alıyoruz ki işlem bitince RAM'den tamamen silinsin.
                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        // SQL INJECTION KORUMASI: TextBox'tan gelen verileri direkt SQL cümlesine yazmak yerine parametrelerle (@) ekliyoruz. Bu en güvenli kodlama standardıdır.
                        komut.Parameters.AddWithValue("@SoruMetni", soru);
                        komut.Parameters.AddWithValue("@CevapA", a);
                        komut.Parameters.AddWithValue("@CevapB", b);
                        komut.Parameters.AddWithValue("@CevapC", c);
                        komut.Parameters.AddWithValue("@CevapD", d);
                        komut.Parameters.AddWithValue("@DogruSIK", dogruSik);
                        komut.Parameters.AddWithValue("@Zorluk", secilenZorluk);

                        // Komutu veritabanında çalıştırıyoruz. ExecuteNonQuery, etkilenen satır sayısını döndürür. (Başarılıysa 1 döner).
                        int sonuc = komut.ExecuteNonQuery();

                        if (sonuc > 0)
                        {
                            // Eğer 0'dan fazla satır etkilendiyse işlem başarılı demektir.
                            MessageBox.Show("Soru Başarıyla Eklendi.");
                            AlanlariTemizle(); // Yeni soru yazılabilmesi için kutuları tertemiz yapıyoruz.
                        }
                        else
                        {
                            MessageBox.Show("Soru Eklenemedi."); // SQL bir hata vermedi ama veri de eklenemedi durumu.
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                // Bağlantı koparsa veya veritabanı yanıt vermezse programın çökmesini engeller.
                MessageBox.Show("Hata oluştu:\n" + hata.Message);
            }
        }

        // TEMİZLE BUTONU (Button4)
        private void button4_Click(object sender, EventArgs e)
        {
            AlanlariTemizle(); // Tekrar tekrar kod yazmamak için oluşturduğumuz temizlik metodunu çağırıyoruz.
        }

        // EKRANI SIFIRLAYAN YARDIMCI METOT
        private void AlanlariTemizle()
        {
            // Tüm metin kutularının içini boşaltır.
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();

            ZorlukSec("Orta"); // Zorluk butonunu varsayılan (default) olan Orta'ya geri çeker.

            textBox2.Focus(); // Fareyle tıklamaya gerek kalmasın diye imleci direkt 'Soru Metni' kutusuna (textBox2) odaklar (İyi bir UX detayıdır).
        }

        private void textBox7_TextChanged(object sender, EventArgs e) { } // Tasarımda yanlışlıkla oluşturulmuş boş olaylar.
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}