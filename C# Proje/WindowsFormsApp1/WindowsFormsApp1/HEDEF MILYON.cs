using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // Veritabanına (SQL Server) bağlanabilmemizi sağlayan özel kütüphane.
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // 1. ALAN: GLOBAL DEĞİŞKENLER (Sınıf seviyesinde tanımlanıp her metottan ulaşılan veriler)
        string baglantiCumlesi = @"Server=.\SQLEXPRESS; Database=MilyonerDB; Trusted_Connection=True;"; // SQL veritabanının adresini ve erişim iznini belirten yol haritamız.
        string dogruCevap = ""; // Veritabanından çekilen doğru şıkkı (A,B,C,D) aklımızda tutacağımız değişken.

        string oyuncuAdi = ""; // Yarışmaya başlayan kişinin adını oyun sonuna kadar sakladığımız alan.
        int soruSirasi = 1; // Oyuncunun şu an kaçıncı soruyu çözdüğünü takip eden sayısal sayaç.
        int sure = 30; // İlk 5 soruda kullanılacak olan 30 saniyelik geri sayım değerimiz.
        bool joker50Kullanildi = false; // Yüzde 50 jokerinin daha önce kullanılıp kullanılmadığını hatırlayan mantıksal kilit.
        bool jokerSeyirciKullanildi = false; // Seyirci jokerinin kullanılıp kullanılmadığını tutan kilit.
        bool jokerTelefonKullanildi = false; // Telefon jokerinin kullanılıp kullanılmadığını tutan kilit.
        bool tiklamaKilidi = false; // Oyuncu bir şıkka tıkladıktan sonra diğer şıklara basmasını engelleyen güvenlik kilidi.
        List<int> cikanSorular = new List<int>(); // Aynı sorunun iki kez sorulmaması için çıkan soruların ID'lerini depoladığımız liste.

        // Oyundaki 13 sorunun para değerlerini sırasıyla tutan tamsayı dizisi (Array).
        int[] odulTablosu = { 2000, 5000, 10000, 20000, 30000, 50000, 100000, 200000, 300000, 400000, 500000, 750000, 1000000 };

        public Form1()
        {
            InitializeComponent(); // Form üzerindeki tüm görsel araçları (buton, etiket vb.) çizen ve hazırlayan standart metot.
        }

        // 2. ALAN: FORM YÜKLENİNCE ÇALIŞACAKLAR
        private void Form1_Load(object sender, EventArgs e)
        {
            // Form açılır açılmaz ekrana bir giriş kutusu getirip oyuncudan adını girmesini istiyoruz.
            oyuncuAdi = Microsoft.VisualBasic.Interaction.InputBox("Hedef Milyon'a Hoş Geldiniz!\n\nLütfen yarışmaya başlamadan önce adınızı girin:", "Yarışmacı Girişi", "");

            // Eğer oyuncu ismini boş bırakırsa veya iptale basarsa, programı en baştan yeniden başlatıyoruz.
            if (oyuncuAdi == "")
            {
                Application.Restart(); // Uygulamayı sıfırlayan komut.
            }

            // İsim başarıyla girildiyse, veritabanından ilk soruyu çekmek için metodumuzu çağırıyoruz.
            SoruGetir();
        }

        private void OdulTablosunuGuncelle()
        {
            // Ekrandaki para ağacında bulunan 13 adet etiketi, kolay yönetebilmek için tek bir dizide topluyoruz.
            System.Windows.Forms.Label[] odulLabelleri = { label15, label14, label13, label12, label11, label10, label9, label8, label7, label6, label5, label4, label3 };

            // Foreach döngüsüyle bu listedeki tüm etiketleri tek tek gezip renklerini standart beyaza çeviriyoruz.
            foreach (System.Windows.Forms.Label lbl in odulLabelleri)
            {
                lbl.ForeColor = System.Drawing.Color.White; // Metin rengini beyaz yap.
            }

            // Eğer soru sıramız 1 ile 13 arasındaysa, oyuncunun bulunduğu sorunun etiketini sarıya boyayarak vurguluyoruz.
            if (soruSirasi >= 1 && soruSirasi <= 13)
            {
                odulLabelleri[soruSirasi - 1].ForeColor = System.Drawing.Color.Yellow; // Diziler 0'dan başladığı için soruSirasi'ndan 1 çıkararak doğru etiketi buluyoruz.
            }
        }

        private void SoruGetir()
        {
            // Eğer oyuncu 13 soruyu da başarıyla geçmişse, yani sıra 14'e geldiyse oyunu bitiriyoruz.
            if (soruSirasi > 13)
            {
                MessageBox.Show("TEBRİKLER! 1 MİLYON TL KAZANDINIZ!", "BÜYÜK ÖDÜL", MessageBoxButtons.OK, MessageBoxIcon.Information); // Şampiyonluk mesajı.
                Application.Restart(); // Oyunu baştan başlat.
                return; // Metodu burada sonlandır, aşağıdaki kodları okuma.
            }

            // Yeni soru geldiğinde şık butonlarının görünürlüğünü aktif hale getiriyoruz (Jokerler gizlemiş olabilir).
            button1.Visible = true;
            button2.Visible = true;
            button3.Visible = true;
            button4.Visible = true;

            // Soru sırasına bakarak veritabanından hangi zorlukta soru çekeceğimizi belirliyoruz.
            string zorlukDerecesi = "";
            if (soruSirasi >= 1 && soruSirasi <= 5) zorlukDerecesi = "Kolay"; // İlk 5 soru kolay.
            else if (soruSirasi >= 6 && soruSirasi <= 10) zorlukDerecesi = "Orta"; // 6-10 arası orta.
            else if (soruSirasi >= 11 && soruSirasi <= 13) zorlukDerecesi = "Zor"; // 11-13 arası zor.

            // Veritabanına bağlantı açıyoruz ve using bloğu sayesinde işlem bitince otomatik kapanmasını sağlıyoruz.
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open(); // Veritabanı kapılarını aç.

                string haricTut = ""; // Daha önce çıkan soruları filtreleyeceğimiz SQL ek koşulu.
                if (cikanSorular.Count > 0)
                {
                    // Eğer listemizde daha önce çıkmış soru ID'leri varsa, bunları SQL sorgusuna "bunlar hariç" (NOT IN) diyerek ekliyoruz.
                    haricTut = " AND ID NOT IN (" + string.Join(",", cikanSorular) + ")";
                }

                // Seçilen zorlukta, çıkmış sorular hariç tutularak rastgele (NEWID) tek bir (TOP 1) soru getiren SQL sorgumuz.
                string sorgu = "SELECT TOP 1 * FROM Sorular WHERE Zorluk = @zorluk" + haricTut + " ORDER BY NEWID()";

                SqlCommand komut = new SqlCommand(sorgu, baglanti); // Sorguyu ve bağlantıyı SQL komutuna dönüştürüyoruz.
                komut.Parameters.AddWithValue("@zorluk", zorlukDerecesi); // SQL Injection saldırılarını önlemek için zorluk derecesini parametre olarak ekliyoruz.

                SqlDataReader oku = komut.ExecuteReader(); // Veritabanından gelen verileri okumak için okuyucuyu çalıştırıyoruz.

                if (oku.Read()) // Eğer okunacak bir satır (soru) bulunduysa...
                {
                    int sorununNumarasi = Convert.ToInt32(oku["ID"]); // Sorunun veritabanındaki benzersiz ID'sini alıyoruz.
                    cikanSorular.Add(sorununNumarasi); // Bir daha sorulmasın diye ID'yi hafıza listemize ekliyoruz.

                    // Veritabanından okunan soru metnini ve şıkları form üzerindeki butonlara/etiketlere yazdırıyoruz.
                    label1.Text = soruSirasi.ToString() + "-) " + oku["SoruMetni"].ToString();
                    button1.Text = oku["CevapA"].ToString();
                    button2.Text = oku["CevapB"].ToString();
                    button3.Text = oku["CevapC"].ToString();
                    button4.Text = oku["CevapD"].ToString();
                    dogruCevap = oku["DogruSIK"].ToString(); // Gelecekte karşılaştırmak için doğru şıkkı değişkene kaydediyoruz.

                    OdulTablosunuGuncelle(); // Yeni soruya geçildiği için sağdaki para ağacının rengini güncelliyoruz.
                }
            }

            // Soru numarası ilk 5'teyse süreli oyundayız demektir.
            if (soruSirasi >= 1 && soruSirasi <= 5)
            {
                sure = 30; // Süreyi her yeni soruda tekrar 30 saniyeye sıfırlıyoruz.
                label2.Text = sure.ToString(); // Kırmızı sayacımızın metnine bu sayıyı yazdırıyoruz.
                label2.Visible = true; // Sayacı ekranda görünür yapıyoruz.
                timer1.Start(); // Zamanlayıcıyı başlatıyoruz.
            }
            else
            {
                // 5. sorudan sonra süresiz bölüme geçildiği için zamanlayıcıyı tamamen durdurup gizliyoruz.
                timer1.Stop();
                label2.Visible = false;
            }
        }

        private void SkoruKaydet(int para)
        {
            // Oyuncunun kazandığı parayı Liderlik Tablosuna (veritabanına) yazdıracak olan metot.
            string baglantiCumlesi = @"Server=.\SQLEXPRESS; Database=MilyonerDB; Trusted_Connection=True;";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open(); // Bağlantıyı aç.
                SqlCommand komut = new SqlCommand("INSERT INTO Skorlar (OyuncuAdi, KazanilanPara) VALUES (@ad, @para)", baglanti); // Skorlar tablosuna yeni kayıt ekleme sorgusu.

                // İsim ve para değerlerini parametre olarak komuta ekliyoruz (Güvenlik için).
                komut.Parameters.AddWithValue("@ad", oyuncuAdi);
                komut.Parameters.AddWithValue("@para", para);

                komut.ExecuteNonQuery(); // Veriyi veritabanına fiziksel olarak yazma (çalıştırma) komutu.
            }

            // Kullanıcıya kazancını bildirip, skor tablosunu görmek isteyip istemediğini Evet/Hayır seçenekleriyle soruyoruz.
            DialogResult secim = MessageBox.Show($"Oyun Bitti! Kazandığınız Ödül: {para} TL\n\nLiderlik tablosunu görmek ister misiniz?", "Skor Kaydedildi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)
            {
                // Eğer Evet derse, 5 numaralı Liderlik Tablosu formundan yeni bir örnek oluşturuyoruz.
                Form5 tablo = new Form5();
                tablo.ShowDialog(); // Formu açıyor ve o ekran kapanana kadar arka plandaki oyunun beklemesini sağlıyoruz.
            }
        }

        private async void CevapKontrol(Button secilenButon, string secilenSik)
        {
            // Eğer kilit true ise (şu an bir cevap kontrol ediliyorsa) oyuncunun spam tıklamalarını yok sayıp metottan çıkıyoruz.
            if (tiklamaKilidi) return;

            tiklamaKilidi = true; // İlk tıklamayı algıladıktan sonra sistemi kilitliyoruz ki başka butona basılamasın.
            timer1.Stop(); // Cevap onaylandığı için süreyi durduruyoruz.

            secilenButon.ForeColor = System.Drawing.Color.Yellow; // Son kararı belli etmek için tıklanan butonun yazısını sarıya boyuyoruz.

            // Asenkron bir şekilde (uygulamanın arayüzünü dondurmadan) heyecan yaratmak için 2 saniye bekliyoruz.
            await System.Threading.Tasks.Task.Delay(2000);

            // Oyuncunun seçtiği şık ile veritabanından gelen doğru cevabı (boşlukları silip büyüterek) karşılaştırıyoruz.
            if (dogruCevap.Trim().ToUpper() == secilenSik)
            {
                secilenButon.ForeColor = System.Drawing.Color.LimeGreen; // Cevap doğruysa butonu yeşil yapıyoruz.
                await System.Threading.Tasks.Task.Delay(1000); // 1 saniye oyuncunun başarısını izlemesini sağlıyoruz.

                if (soruSirasi == 13) // Eğer doğru bilinen soru 1 Milyonluk son soruysa...
                {
                    MessageBox.Show("MUHTEŞEM BİR BAŞARI!\n\nTüm soruları doğru yanıtladınız ve TAM 1 MİLYON TL KAZANDINIZ!", "ŞAMPİYON!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SkoruKaydet(1000000); // En büyük ödülü veritabanına kaydediyoruz.
                    Application.Restart(); // Oyunu baştan başlatıyoruz.
                }
                else
                {
                    MessageBox.Show("Doğru Cevap! Yeni soruya geçiliyor...", "Tebrikler"); // Ara sorularda tebrik mesajı.

                    // Yeni soru gelmeden önce tüm şıkların renklerini tekrar beyaza sıfırlıyoruz.
                    button1.ForeColor = System.Drawing.Color.White;
                    button2.ForeColor = System.Drawing.Color.White;
                    button3.ForeColor = System.Drawing.Color.White;
                    button4.ForeColor = System.Drawing.Color.White;

                    soruSirasi++; // Oyuncuyu bir sonraki soruya geçiriyoruz.
                    tiklamaKilidi = false; // Yeni soru geldiği için buton kilidini tekrar açıyoruz.
                    SoruGetir(); // Veritabanından yeni sıradaki soruyu çekiyoruz.
                }
            }
            else // Eğer cevap yanlışsa...
            {
                secilenButon.ForeColor = System.Drawing.Color.Red; // Yanlış seçilen butonu kırmızı yapıyoruz.

                string gercekDogru = dogruCevap.Trim().ToUpper(); // Gerçek cevabın harfini temiz bir şekilde alıyoruz.

                // Hangi şık gerçekten doğruysa onu bulup oyuncuya göstermek için yeşile boyuyoruz.
                if (gercekDogru == "A") button1.ForeColor = System.Drawing.Color.LimeGreen;
                else if (gercekDogru == "B") button2.ForeColor = System.Drawing.Color.LimeGreen;
                else if (gercekDogru == "C") button3.ForeColor = System.Drawing.Color.LimeGreen;
                else if (gercekDogru == "D") button4.ForeColor = System.Drawing.Color.LimeGreen;

                await System.Threading.Tasks.Task.Delay(2000); // Kırmızı-Yeşil tablosunu oyuncunun 2 saniye hazmetmesini bekliyoruz.

                int alinacakPara = 0; // Oyuncunun cebine girecek final parası.

                if (soruSirasi == 1) // Eğer daha ilk soruda elendiyse...
                {
                    alinacakPara = 0; // Kazanç 0.
                    MessageBox.Show("İlk soruda elendiniz. Maalesef ödül kazanamadınız.", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else // 2. soru veya sonrasında elendiyse...
                {
                    int mevcutPara = odulTablosu[soruSirasi - 2]; // Geçtiği son sorunun (bir önceki sorunun) ödülünü diziden çekiyoruz.
                    alinacakPara = mevcutPara / 2; // Yanlış cevap cezası olarak garanti parayı yarı yarıya kesiyoruz.
                    MessageBox.Show($"Yanlış cevap! Doğru Cevap {gercekDogru} şıkkıydı.\nKazancınız yarıya düştü. Alacağınız ödül: {alinacakPara} TL", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                SkoruKaydet(alinacakPara); // Final parasını kaydetmek üzere metoda gönderiyoruz.
                Application.Restart(); // Oyun bittiği için ekranı sıfırlıyoruz.
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sure--; // Zamanlayıcı her tetiklendiğinde (saniyede bir) süreyi 1 eksiltiyoruz.
            label2.Text = sure.ToString(); // Ekrandaki kırmızı sayaç etiketine kalan saniyeyi yazdırıyoruz.

            if (sure == 0) // Eğer süre tamamen bittiyse...
            {
                timer1.Stop(); // Zamanlayıcıyı durduruyoruz.
                int kazanilanPara = odulTablosu[soruSirasi - 1]; // Çekilme mantığıyla aynı parayı veriyoruz (veya 0).
                MessageBox.Show($"Süre Doldu!\n\nKazanılan Ödül: {kazanilanPara} TL\nAna menüye dönmek için 'Tamam'a tıklayın.", "Zaman Bitti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Restart(); // Oyun bitirip baştan başlatıyoruz.
            }
        }

        // 5. ŞIK BUTONLARI: Hangi şıkka basılırsa o buton nesnesini ve şıkkın harfini CevapKontrol metoduna gönderiyoruz.
        private void button1_Click(object sender, EventArgs e) { CevapKontrol(button1, "A"); }
        private void button2_Click(object sender, EventArgs e) { CevapKontrol(button2, "B"); }
        private void button3_Click(object sender, EventArgs e) { CevapKontrol(button3, "C"); }
        private void button4_Click(object sender, EventArgs e) { CevapKontrol(button4, "D"); }

        private void label1_Click(object sender, EventArgs e) { } // Tasarım ekranında yanlışlıkla çift tıklanmış boş metotlar.
        private void Form1_Load_1(object sender, EventArgs e) { }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // Çarpıya basıldığında programın arka planda asılı kalmamasını, tamamen kapanmasını sağlar.
        }

        private void label2_Click(object sender, EventArgs e) { } // Boş olay metodu.

        // YARI YARIYA (50:50) JOKERİ BUTONU
        private void button5_Click(object sender, EventArgs e)
        {
            if (joker50Kullanildi) return; // Joker daha önce kullanıldıysa güvenlik amaçlı hiçbir şey yapmadan metottan çıkıyoruz.

            joker50Kullanildi = true; // Jokeri "kullanıldı" olarak işaretliyoruz.
            button5.Enabled = false; // Oyuncu bir daha tıklayamasın diye butonu karartıp devre dışı bırakıyoruz.

            Button[] tumButonlar = { button1, button2, button3, button4 }; // Tüm şık butonlarını işlemler için bir diziye topluyoruz.
            List<Button> yanlisButonlar = new List<Button>(); // Sadece yanlış olan butonları filtreleyip koyacağımız boş liste.

            // Tüm butonları tek tek tarayarak hangilerinin yanlış şık olduğunu buluyoruz.
            foreach (Button btn in tumButonlar)
            {
                string secenek = "";
                if (btn == button1) secenek = "A";
                if (btn == button2) secenek = "B";
                if (btn == button3) secenek = "C";
                if (btn == button4) secenek = "D";

                if (secenek != dogruCevap.Trim().ToUpper()) // Eğer şık doğru cevaba eşit değilse, o buton yanlıştır.
                {
                    yanlisButonlar.Add(btn); // Yanlış butonu elemek için listeye ekliyoruz.
                }
            }

            Random rnd = new Random(); // Rastgele sayı üreteci sınıfımız.
            int gizlenecek1 = rnd.Next(yanlisButonlar.Count); // Yanlış butonlar listesinden rastgele bir indeks seçiyoruz.
            yanlisButonlar[gizlenecek1].Visible = false; // Seçilen ilk yanlış şıkkı ekrandan gizliyoruz.
            yanlisButonlar.RemoveAt(gizlenecek1); // İkinci gizlemede aynı şık denk gelmesin diye sildiğimiz butonu listeden çıkarıyoruz.

            int gizlenecek2 = rnd.Next(yanlisButonlar.Count); // Kalan yanlışlardan rastgele bir tane daha seçiyoruz.
            yanlisButonlar[gizlenecek2].Visible = false; // İkinci yanlış şıkkı da ekrandan gizliyoruz.
        }

        // SEYİRCİ JOKERİ BUTONU
        private void button6_Click(object sender, EventArgs e)
        {
            if (jokerSeyirciKullanildi) return; // Jokerin ikinci kez kullanılmasını engelleyen kilit.

            jokerSeyirciKullanildi = true; // Kilit kapatıldı.
            button6.Enabled = false; // Butonu tıklanamaz yapıp karartıyoruz.
            timer1.Stop(); // Seyirci oylama yaparken oyuncunun süresinden gitmesin diye zamanı durduruyoruz.

            Random rnd = new Random();
            int dogruYuzde = rnd.Next(45, 76); // Seyirci genelde doğru bileceği için doğru şıkka %45 ile %75 arası yüksek bir oran atıyoruz.
            int kalanYuzde = 100 - dogruYuzde; // Doğru şıktan geriye kalan yüzdeyi buluyoruz (Diğer 3 şıkka dağıtmak için).

            int yanlis1Yuzde = rnd.Next(0, kalanYuzde); // Kalan yüzdenin bir kısmını birinci yanlış şıkka veriyoruz.
            kalanYuzde -= yanlis1Yuzde; // Verilen miktarı genel havuzdan düşüyoruz.
            int yanlis2Yuzde = rnd.Next(0, kalanYuzde); // Havuzda kalanın bir kısmını ikinci yanlış şıkka veriyoruz.
            int yanlis3Yuzde = kalanYuzde - yanlis2Yuzde; // Havuzun dibinde ne kaldıysa son yanlış şıkka veriyoruz ki toplam tam %100 olsun.

            int yuzdeA = 0, yuzdeB = 0, yuzdeC = 0, yuzdeD = 0; // Ekrana yazılacak nihai yüzdelerin boş değişkenleri.
            List<int> yanlisYuzdeler = new List<int> { yanlis1Yuzde, yanlis2Yuzde, yanlis3Yuzde }; // Yanlış yüzdeleri sırayla dağıtmak için listeye alıyoruz.
            int index = 0; // Yanlış yüzdeler listesinde sırayla dolaşmak için indeks sayacı.

            // Hangi şıkkın gerçekte doğru olduğunu bulup "dogruYuzde"yi ona atıyoruz, geri kalanlara sırayla yanlış yüzdeleri paylaştırıyoruz.
            if (dogruCevap.Trim().ToUpper() == "A") yuzdeA = dogruYuzde; else { yuzdeA = yanlisYuzdeler[index]; index++; }
            if (dogruCevap.Trim().ToUpper() == "B") yuzdeB = dogruYuzde; else { yuzdeB = yanlisYuzdeler[index]; index++; }
            if (dogruCevap.Trim().ToUpper() == "C") yuzdeC = dogruYuzde; else { yuzdeC = yanlisYuzdeler[index]; index++; }
            if (dogruCevap.Trim().ToUpper() == "D") yuzdeD = dogruYuzde; else { yuzdeD = yanlisYuzdeler[index]; index++; }

            // Hesaplanmış sonuçları araya satır boşlukları koyarak (\n) tek bir metin haline getiriyoruz.
            string mesaj = $"Seyirci Oylaması Sonuçlandı:\n\n" +
                           $"A Şıkkı: %{yuzdeA}\n" +
                           $"B Şıkkı: %{yuzdeB}\n" +
                           $"C Şıkkı: %{yuzdeC}\n" +
                           $"D Şıkkı: %{yuzdeD}";

            MessageBox.Show(mesaj, "Seyirci Jokeri", MessageBoxButtons.OK, MessageBoxIcon.Information); // Sonucu oyuncuya göster.

            if (soruSirasi <= 5)
            {
                timer1.Start(); // Eğer ilk 5 sorudaysak oylama bittiği an süreyi kaldığı yerden devam ettiriyoruz.
            }
        }

        // TELEFON JOKERİ BUTONU
        private void button7_Click(object sender, EventArgs e)
        {
            if (jokerTelefonKullanildi) return; // İkinci kullanımı engelleyen güvenlik kuralı.

            jokerTelefonKullanildi = true;
            button7.Enabled = false; // Butonu kapatıyoruz.
            timer1.Stop(); // Telefon görüşmesi sırasında süreyi donduruyoruz.

            Form4 rehber = new Form4(); // Telefon defterinin olduğu diğer formu bellekte oluşturuyoruz.
            rehber.ShowDialog(); // Rehber ekranı açılır ve oyuncu bir kişi seçip kapatana kadar buradaki kodlar beklemeye geçer.

            // Rehber formu kapandıktan sonra oyuncunun birini seçip seçmediğini (boş mu dolu mu) kontrol ediyoruz.
            if (!string.IsNullOrEmpty(rehber.SecilenKisi))
            {
                Random rnd = new Random();
                string tavsiyeEdilenSik = dogruCevap.Trim().ToUpper(); // Jokerin söyleyeceği şıkkı varsayılan olarak "Doğru" kabul ediyoruz.

                // Jokerlerin %100 bilmesini engellemek için %15 ihtimalli bir yanılma payı (şans) oluşturuyoruz.
                if (rnd.Next(0, 100) > 85)
                {
                    string[] siklar = { "A", "B", "C", "D" };
                    tavsiyeEdilenSik = siklar[rnd.Next(0, 4)]; // Eğer %15'lik şansa denk gelirse, 4 şıktan tamamen rastgele birini söylüyor.
                }

                // Seçilen kişinin adını ve tavsiye ettiği şıkkı tek bir mesaja birleştiriyoruz.
                string mesaj = $"[Telefon Bağlantısı Kuruldu]\n\n" +
                               $"{rehber.SecilenKisi}: Alo dostum! Bence cevap {tavsiyeEdilenSik} şıkkı.";

                MessageBox.Show(mesaj, "Telefon Jokeri", MessageBoxButtons.OK, MessageBoxIcon.Information); // Telefonda söylenenleri ekrana yansıt.
            }
            else
            {
                // Eğer oyuncu rehber ekranında kimseyi seçmeden çarpıya basıp çıkarsa hakkı yanmış olur.
                MessageBox.Show("Birini seçmeden kapattınız, jokeriniz yandı!", "Uyarı");
            }

            if (soruSirasi <= 5) timer1.Start(); // Görüşme bitince süreyi tekrar tetikliyoruz.
        }

        // ÇEKİLME BUTONU
        private void button8_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // Oyuncu parasını alıp çekilmeyi düşünürken stres olmasın diye süreyi durduruyoruz.

            int kazanilanPara = 0; // Çekilince alacağı final parası değişkeni.

            if (soruSirasi == 1)
            {
                kazanilanPara = 0; // Henüz 1. soruyu bile bilmediği için çekilirse para kazanamaz.
            }
            else
            {
                // Geçmiş olduğu sorunun ödülünü (indeks mantığından dolayı soru - 2 diyerek) ödül dizisinden alıyoruz.
                kazanilanPara = odulTablosu[soruSirasi - 2];
            }

            // Çekilme ihtimaline karşı kazanacağı parayı gösterip son bir kez onay alıyoruz (DialogResult).
            DialogResult karar = MessageBox.Show($"Şu ana kadar kazandığınız ödül: {kazanilanPara} TL.\n\nÇekilmek istediğinize emin misiniz?", "Çekilme Kararı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (karar == DialogResult.Yes) // Eğer eminim deyip çekilirse...
            {
                if (kazanilanPara > 0)
                {
                    MessageBox.Show($"Tebrikler! {kazanilanPara} TL kazandınız.", "Oyun Bitti"); // Para aldıysa tebrik et.
                    SkoruKaydet(kazanilanPara); // Kazancını skor tablosuna (veritabanına) yazdır.
                }
                else
                {
                    MessageBox.Show("Yarışmadan erken çekildiniz. Maalesef ödül kazanamadınız.", "Oyun Bitti"); // Parasız çekilme durumu.
                }

                this.Close(); // Oyunu kapatıp ana menüye dönmesini sağla.
            }
            else // Eğer çekilmekten vazgeçip "Hayır"a basarsa...
            {
                if (soruSirasi <= 5)
                {
                    timer1.Start(); // Süreli bölüme denk geliyorsa durdurduğumuz süreyi kaldığı yerden devam ettiriyoruz.
                }
            }
        }

        private void label12_Click(object sender, EventArgs e) { } // Tasarım ekranından yanlışlıkla oluşturulmuş boş metot.
    }
}