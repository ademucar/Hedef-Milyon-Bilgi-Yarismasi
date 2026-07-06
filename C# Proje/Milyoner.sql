-- MilyonerDB adındaki veritabanımızın içine girmemizi ve işlemleri bunun üzerinde yapmamızı sağlar.
USE MilyonerDB;
GO

-- Eğer veritabanında daha önceden 'Sorular' adında bir tablo varsa, hata almamak (çakışmayı önlemek) için onu tamamen siler.
DROP TABLE IF EXISTS Sorular;
GO

-- Projemizin ana bilgi kaynağı olan 'Sorular' tablosunu oluşturuyoruz.
CREATE TABLE Sorular (
    -- IDENTITY(1,1): Her eklenen soruya 1'den başlayarak otomatik artan benzersiz bir numara verir. 
    -- PRIMARY KEY: Bu numaranın eşsiz olduğunu (Birincil Anahtar) ve veritabanının kalbi olduğunu belirtir.
    ID int IDENTITY(1,1) PRIMARY KEY,
    
    -- Sorunun metnini tutacağımız alan. MAX diyerek karakter sınırını kaldırıyoruz ki uzun sorular sığabilsin. (nvarchar: Türkçe karakter destekli metin)
    SoruMetni nvarchar(MAX), 
    
    -- A, B, C ve D şıklarının metinlerini tutacağımız, maksimum 250 karakterlik metin alanları.
    CevapA nvarchar(250),
    CevapB nvarchar(250),
    CevapC nvarchar(250),
    CevapD nvarchar(250),
    
    -- Sorunun doğru cevabını (sadece 'A', 'B', 'C' veya 'D' harfi olarak) tutacağımız kısa alan.
    DogruSIK nvarchar(5), 
    
    -- Oyunun zorluk algoritması için sorunun seviyesini (Kolay, Orta, Zor) tutacağımız alan.
    Zorluk nvarchar(20)
);
GO

-- Aynı şekilde, çakışmayı önlemek için eski 'Skorlar' tablosu varsa onu da sil.
DROP TABLE IF EXISTS Skorlar;
GO

-- Liderlik tablomuzda yarışmacıların kayıtlarını tutacağımız tabloyu inşa ediyoruz.
CREATE TABLE Skorlar (
    -- Her skor kaydına otomatik benzersiz bir ID veriyoruz.
    Id INT PRIMARY KEY IDENTITY(1,1),
    
    -- Yarışmacının adını tutacak maksimum 50 karakterlik metin alanı.
    OyuncuAdi NVARCHAR(50),
    
    -- Oyuncunun kazandığı ödül miktarını küsuratsız olarak tutacak tam sayı (Integer) alanı.
    KazanilanPara INT,
    
    -- DEFAULT GETDATE(): Skor kaydedilirken biz C# tarafından tarih göndermesek bile, SQL Server o anki bilgisayar saatini otomatik olarak bu alana yazar.
    Tarih DATETIME DEFAULT GETDATE()
);
GO

-- INSERT INTO: Az önce oluşturduğumuz 'Sorular' tablosunun belirlediğimiz sütunlarına (sırasıyla) veri ekleme komutu.
INSERT INTO Sorular (SoruMetni, CevapA, CevapB, CevapC, CevapD, DogruSIK, Zorluk)
VALUES
-- Buradan itibaren her bir parantez içi (), veritabanına tek bir satır (row) olarak eklenecek olan soruyu temsil eder.
('2010-2011 Türkiye Süper Lig şampiyonu hangi takımdır?', 'Trabzonspor', 'Eskişehirspor', 'Beşiktaş', 'Galatasaray', 'A', 'Kolay'),
('Aşağıdaki futbolculardan hangisi Trabzonspor''da oynamamıştır?', 'Fabian Ernest', 'Alanzinho', 'Yattara', 'Gustavo Colman', 'A', 'Kolay'),
('Trabzonspor kaç yılında kurulmuştur?', '1966', '1961', '1963', '1968', 'A', 'Kolay'),
('Trabzonspor''un forma renkleri nelerdir?', 'Bordo-Mavi', 'Sarı-Lacivert', 'Kırmızı-Beyaz', 'Yeşil-Siyah', 'A', 'Kolay'),
('Trabzon hangi denizin kıyısında yer alır?', 'Karadeniz', 'Ege Denizi', 'Marmara Denizi', 'Akdeniz', 'A', 'Kolay'),
('Akçaabat hangi şehrin ilçesidir?', 'Trabzon', 'Rize', 'Giresun', 'Ordu', 'A', 'Kolay'),
('Ormanların kralı olarak bilinen hayvan hangisidir?', 'Aslan', 'Kaplan', 'Fil', 'Leopar', 'A', 'Kolay'),
('Su kaç derecede kaynar?', '100°C', '80°C', '90°C', '95°C', 'A', 'Kolay'),
('Dünya''nın uydusu hangisidir?', 'Ay', 'Güneş', 'Mars', 'Jüpiter', 'A', 'Kolay'),
('Türkiye hangi kıtalarda yer alır?', 'Asya ve Avrupa', 'Yalnızca Asya', 'Yalnızca Avrupa', 'Afrika ve Asya', 'A', 'Kolay'),
('Türkiye Cumhuriyeti''nin para birimi nedir?', 'Türk Lirası', 'Dolar', 'Euro', 'Dinar', 'A', 'Kolay'),
('Güneş''e en yakın gezegen hangisidir?', 'Merkür', 'Venüs', 'Dünya', 'Mars', 'A', 'Kolay'),


('Gökkuşağında kaç farklı renk bulunur?', '5', '7', '6', '8', 'B', 'Kolay'),
('Başkenti Paris olan ülke hangisidir?', 'İtalya', 'Fransa', 'Almanya', 'İspanya', 'B', 'Kolay'),
('Atatürk hangi yılda doğmuştur?', '1878', '1881', '1880', '1885', 'B', 'Kolay'),
('Dünya''nın şekli neye benzer?', 'Düz bir levha', 'Küre', 'Kare', 'Silindir', 'B', 'Kolay'),
('Su formülündeki H harfi hangi elementi temsil eder?', 'Helyum', 'Hidrojen', 'Hafniyum', 'Holmiyum', 'B', 'Kolay'),
('Türk bayrağının renkleri nelerdir?', 'Mavi-Beyaz', 'Kırmızı-Beyaz', 'Yeşil-Beyaz', 'Kırmızı-Sarı', 'B', 'Kolay'),
('En büyük kara hayvanı hangisidir?', 'Zürafa', 'Fil', 'Gergedan', 'Hipopotam', 'B', 'Kolay'),
('Başkenti Londra olan ülke hangisidir?', 'Avustralya', 'İngiltere', 'Kanada', 'İrlanda', 'B', 'Kolay'),
('Kızıl Gezegen olarak bilinen gezegen hangisidir?', 'Jüpiter', 'Mars', 'Satürn', 'Venüs', 'B', 'Kolay'),
('Nefes almamızı sağlayan organ hangisidir?', 'Karaciğer', 'Akciğer', 'Böbrek', 'Kalp', 'B', 'Kolay'),
('Başkenti Berlin olan ülke hangisidir?', 'Avusturya', 'Almanya', 'İsviçre', 'Hollanda', 'B', 'Kolay'),


('Dünyanın en büyük okyanusu hangisidir?', 'Atlantik', 'Hint', 'Pasifik', 'Arktik', 'C', 'Kolay'),
('Sarı ve mavi renklerin karışımından elde edilen renk hangisidir?', 'Kırmızı', 'Turuncu', 'Yeşil', 'Mor', 'C', 'Kolay'),
('Hörgücüyle tanınan hayvan hangisidir?', 'Zebra', 'Zürafa', 'Deve', 'Fil', 'C', 'Kolay'),
('Cumhuriyet Bayramı hangi gün kutlanır?', '19 Mayıs', '23 Nisan', '29 Ekim', '30 Ağustos', 'C', 'Kolay'),
('Sindirime yardımcı olan organ hangisidir?', 'Beyin', 'Kalp', 'Mide', 'Akciğer', 'C', 'Kolay'),
('Suda yaşayan ve yüzgeçleri olan hayvan hangisidir?', 'Kurbağa', 'Yılan', 'Balık', 'Kaplumbağa', 'C', 'Kolay'),
('Başkenti Tokyo olan ülke hangisidir?', 'Çin', 'Güney Kore', 'Japonya', 'Vietnam', 'C', 'Kolay'),
('Bayrağında yıldız ve hilal bulunan ülke hangisidir?', 'Yunanistan', 'Brezilya', 'Türkiye', 'Japonya', 'C', 'Kolay'),
('Türkiye''nin en kalabalık şehri hangisidir?', 'Ankara', 'İzmir', 'İstanbul', 'Bursa', 'C', 'Kolay'),
('Turunçgil ailesine ait meyve hangisidir?', 'Elma', 'Armut', 'Portakal', 'Kiraz', 'C', 'Kolay'),
('Atatürk kaç yılında vefat etmiştir?', '1936', '1937', '1938', '1939', 'C', 'Kolay'),
('Türkiye''de Cumhuriyet kaç yılında ilan edilmiştir?', '1920', '1922', '1923', '1925', 'C', 'Kolay'),
('2002 FIFA Dünya Kupası''nda Türkiye kaçıncı olmuştur?', '1.', '2.', '3.', '4.', 'C', 'Kolay'),


('Okyanusta yaşayan en büyük memeli hayvan hangisidir?', 'Köpekbalığı', 'Yunus', 'Fok', 'Mavi Balina', 'D', 'Kolay'),
('Sarı ve kırmızının karışımından elde edilen renk hangisidir?', 'Mor', 'Yeşil', 'Kahverengi', 'Turuncu', 'D', 'Kolay'),
('Raket kullanılan spor dalı hangisidir?', 'Futbol', 'Basketbol', 'Voleybol', 'Tenis', 'D', 'Kolay'),
('Güneş Sistemi''nin boyut olarak en büyük gezegeni hangisidir?', 'Satürn', 'Neptün', 'Uranüs', 'Jüpiter', 'D', 'Kolay'),
('Dört eşit kenardan oluşan şekil hangisidir?', 'Dikdörtgen', 'Üçgen', 'Daire', 'Kare', 'D', 'Kolay'),
('Bal üreten hayvan hangisidir?', 'Karınca', 'Kelebek', 'Uğur Böceği', 'Arı', 'D', 'Kolay'),
('Günlerin en uzun olduğu mevsim hangisidir?', 'Kış', 'Bahar', 'Sonbahar', 'Yaz', 'D', 'Kolay'),
('Eyfel Kulesi hangi ülkededir?', 'İtalya', 'Almanya', 'Belçika', 'Fransa', 'D', 'Kolay'),
('Raylar üzerinde hareket eden araç hangisidir?', 'Araba', 'Uçak', 'Tekne', 'Tren', 'D', 'Kolay'),
('Hem çift hem de asal olan sayı hangisidir?', '1', '3', '4', '2', 'D', 'Kolay'),
('Yüzme, bisiklet ve koşunun bir arada yapıldığı spor dalı hangisidir?', 'Pentathlon', 'Dekathlon', 'Biatlon', 'Triatlon', 'D', 'Kolay'),
('Türkiye''nin kuzeyinde yer alan deniz hangisidir?', 'Ege', 'Akdeniz', 'Marmara', 'Karadeniz', 'D', 'Kolay'),
('En hızlı kara hayvanı hangisidir?', 'Aslan', 'Leopar', 'At', 'Çita', 'D', 'Kolay');

-- Ortadaki "GO" ifadesi, yukarıdaki kod bloğunun (Toplu işin - Batch) SQL tarafından bitirilip çalıştırılmasını ve alttaki koda taze bir başlangıç yapılmasını sağlar.
INSERT INTO Sorular (SoruMetni, CevapA, CevapB, CevapC, CevapD, DogruSIK, Zorluk)
VALUES

('Işığın boşluktaki hızı yaklaşık kaç km/s''dir?', '300.000', '150.000', '200.000', '250.000', 'A', 'Orta'),
('Osmanlı İmparatorluğu kaç yılında kurulmuştur?', '1299', '1071', '1243', '1354', 'A', 'Orta'),
('Yerçekimi kanununu geliştiren bilim insanı kimdir?', 'Isaac Newton', 'Galileo Galilei', 'Albert Einstein', 'Nikola Tesla', 'A', 'Orta'),
('DNA''nın açılımı nedir?', 'Deoksiribonükleik Asit', 'Dinamik Nükleer Asit', 'Difüzif Nükleotid Amino', 'Dihidro Nötr Asit', 'A', 'Orta'),
('Türkiye''nin en yüksek dağı hangisidir?', 'Ağrı', 'Erciyes', 'Kaçkar', 'Süphan', 'A', 'Orta'),
('Dünyanın en uzun nehri hangisidir?', 'Nil', 'Amazon', 'Mississippi', 'Yangtze', 'A', 'Orta'),
('Periyodik tabloda "Au" sembolüyle gösterilen element hangisidir?', 'Altın', 'Gümüş', 'Bakır', 'Alüminyum', 'A', 'Orta'),
('Sağlıklı bir insanda kaç çift kromozom bulunur?', '23', '21', '22', '24', 'A', 'Orta'),
('Dünyanın en derin gölü hangisidir?', 'Baykal Gölü', 'Hazar Gölü', 'Süperior Gölü', 'Titicaca Gölü', 'A', 'Orta'),
('İnsan vücudundaki en uzun kemik hangisidir?', 'Femur', 'Tibia', 'Radius', 'Humerus', 'A', 'Orta'),
('Dünyanın en büyük yüzölçümüne sahip ülkesi hangisidir?', 'Rusya', 'Kanada', 'ABD', 'Çin', 'A', 'Orta'),
('Eksikliği iskorbüt hastalığına neden olan vitamin hangisidir?', 'C vitamini', 'A vitamini', 'B12 vitamini', 'D vitamini', 'A', 'Orta'),
('Türkiye''nin en uzun nehri hangisidir?', 'Kızılırmak', 'Sakarya', 'Yeşilırmak', 'Fırat', 'A', 'Orta'),


('Işığın su içindeki hızı havadaki hızına göre nasıldır?', 'Daha hızlıdır', 'Daha yavaştır', 'Aynıdır', 'Bazen hızlı bazen yavaş', 'B', 'Orta'),
('Dünyanın en fazla kahve üreten ülkesi hangisidir?', 'Kolombiya', 'Brezilya', 'Etiyopya', 'Vietnam', 'B', 'Orta'),
('İnsülin hormonu üreten organ hangisidir?', 'Karaciğer', 'Pankreas', 'Böbrek', 'Dalak', 'B', 'Orta'),
('Atom numarası 79 olan element hangisidir?', 'Platin', 'Altın', 'Gümüş', 'Bakır', 'B', 'Orta'),
('Osmanlı İmparatorluğu resmen kaç yılında sona ermiştir?', '1920', '1922', '1921', '1923', 'B', 'Orta'),
('Türkiye''de çok partili sisteme kaç yılında geçilmiştir?', '1945', '1946', '1947', '1950', 'B', 'Orta'),
('Türkiye NATO''ya hangi yılda katılmıştır?', '1949', '1952', '1950', '1955', 'B', 'Orta'),
('Lozan Antlaşması kaç yılında imzalanmıştır?', '1920', '1923', '1921', '1922', 'B', 'Orta'),
('Dünyanın en fazla nüfusuna sahip ülkesi hangisidir?', 'Çin', 'Hindistan', 'ABD', 'Endonezya', 'B', 'Orta'),
('Türkiye''nin en büyük gölü hangisidir?', 'Tuz Gölü', 'Van Gölü', 'Beyşehir Gölü', 'Eğirdir Gölü', 'B', 'Orta'),
('"Petra" antik kenti hangi ülkededir?', 'İsrail', 'Ürdün', 'Suriye', 'Lübnan', 'B', 'Orta'),
('"Fe" sembolüyle gösterilen element hangisidir?', 'Flor', 'Demir', 'Fosfor', 'Fermiyum', 'B', 'Orta'),
('Dünyanın en yüksek dağı hangisidir?', 'K2', 'Everest', 'Kangchenjunga', 'Lhotse', 'B', 'Orta'),



('"Stonehenge" hangi ülkededir?', 'İrlanda', 'Fransa', 'İngiltere', 'İskoçya', 'C', 'Orta'),
('"Angkor Wat" tapınağı hangi ülkededir?', 'Tayland', 'Vietnam', 'Kamboçya', 'Myanmar', 'C', 'Orta'),
('Dünya''nın yüzeyinin yaklaşık yüzde kaçı okyanuslarla kaplıdır?', '51', '61', '71', '81', 'C', 'Orta'),
('İnsan vücudunda en fazla bulunan metal element hangisidir?', 'Demir', 'Magnezyum', 'Kalsiyum', 'Sodyum', 'C', 'Orta'),
('"Kruger Milli Parkı" hangi ülkededir?', 'Kenya', 'Tanzanya', 'Güney Afrika', 'Zimbabve', 'C', 'Orta'),
('Elektromanyetik indüksiyonu keşfeden bilim insanı kimdir?', 'James Watt', 'Nikola Tesla', 'Michael Faraday', 'André-Marie Ampère', 'C', 'Orta'),
('Dünyanın en fazla manganez rezervine sahip ülkesi hangisidir?', 'Rusya', 'Tunus', 'Güney Afrika', 'Avustralya', 'C', 'Orta'),
('Osmanlı''nın son başkenti olarak bilinen şehir hangisidir?', 'Bursa', 'Edirne', 'İstanbul', 'Konya', 'C', 'Orta'),
('Hücreyi keşfeden bilim insanı kimdir?', 'Galileo Galilei', 'Louis Pasteur', 'Robert Hooke', 'Anton van Leeuwenhoek', 'C', 'Orta'),
('"Machu Picchu" hangi ülkededir?', 'Kolombiya', 'Brezilya', 'Peru', 'Bolivya', 'C', 'Orta'),


('Penisilin''i keşfeden bilim insanı kimdir?', 'Joseph Lister', 'Louis Pasteur', 'Robert Koch', 'Alexander Fleming', 'D', 'Orta'),
('"Sirkeci Garı" hangi şehirdedir?', 'Ankara', 'İzmir', 'Bursa', 'İstanbul', 'D', 'Orta'),
('Dünyanın en fazla patates üreten ülkesi hangisidir?', 'Rusya', 'Hindistan', 'ABD', 'Çin', 'D', 'Orta'),
('"Haydarpaşa Garı" hangi şehirdedir?', 'Ankara', 'İzmit', 'Bursa', 'İstanbul', 'D', 'Orta'),
('Dünyanın en fazla çinko üreten ülkesi hangisidir?', 'Avustralya', 'Peru', 'Hindistan', 'Çin', 'D', 'Orta'),
('"Cl" sembolüyle gösterilen element hangisidir?', 'Kobalt', 'Kalsiyum', 'Krom', 'Klor', 'D', 'Orta'),
('İnsan beyni vücudun toplam enerjisinin yaklaşık yüzde kaçını tüketir?', '1', '5', '10', '20', 'D', 'Orta'),
('"Victoria Şelalesi" hangi ülkelerin sınırında bulunur?', 'Kenya ve Tanzanya', 'Mozambik ve Madagaskar', 'Angola ve Kongo', 'Zambiya ve Zimbabve', 'D', 'Orta'),
('"Iguazu Şelalesi" hangi ülkelerin sınırında bulunur?', 'Brezilya ve Peru', 'Kolombiya ve Venezuela', 'Bolivya ve Paraguay', 'Arjantin ve Brezilya', 'D', 'Orta');
 

INSERT INTO Sorular (SoruMetni, CevapA, CevapB, CevapC, CevapD, DogruSIK, Zorluk)
VALUES

('Hitit uygarlığının başkenti Hattuşa hangi ilde bulunmaktadır?', 'Çorum', 'Yozgat', 'Amasya', 'Tokat', 'A', 'Zor'),
('Formülü H2SO4 olan kimyasal bileşik hangisidir?', 'Sülfürik asit', 'Hidroklorik asit', 'Nitrik asit', 'Asetik asit', 'A', 'Zor'),
('Dünyanın en büyük tatlı su rezervi hangi ülkededir?', 'Brezilya', 'Kanada', 'Rusya', 'ABD', 'A', 'Zor'),
('"Son Teorem" ile tarihe geçen matematikçi kimdir?', 'Fermat', 'Öklid', 'Gauss', 'Euler', 'A', 'Zor'),
('Urartu uygarlığının merkezi olan "Tuşpa" günümüzde hangi şehre karşılık gelir?', 'Van', 'Ağrı', 'Bitlis', 'Muş', 'A', 'Zor'),
('Periyodik tabloda atom numarası 79 olan element hangisidir?', 'Altın', 'Platin', 'Civa', 'Kurşun', 'A', 'Zor'),
('"Schrödinger''in Kedisi" hangi bilim dalına ait bir düşünce deneyidir?', 'Kuantum mekaniği', 'Görelilik teorisi', 'Termodinamik', 'Elektromanyetizma', 'A', 'Zor'),
('"Islahat Fermanı" hangi savaşın ardından ilan edilmiştir?', 'Kırım Savaşı', 'Osmanlı-Rus Savaşı', 'Birinci Balkan Savaşı', 'Yunan Bağımsızlık Savaşı', 'A', 'Zor'),
('"Çatalhöyük" hangi dönemin yerleşim yeridir?', 'Neolitik Dönem', 'Tunç Çağı', 'Demir Çağı', 'Kalkolitik Dönem', 'A', 'Zor'),
('Başkenti Yamoussoukro olan ülke hangisidir?', 'Fildişi Sahili', 'Gana', 'Togo', 'Senegal', 'A', 'Zor'),
('"Belirsizlik İlkesi"ni ortaya koyan fizikçi kimdir?', 'Werner Heisenberg', 'Niels Bohr', 'Max Planck', 'Erwin Schrödinger', 'A', 'Zor'),
('"Gordion Antik Kenti" hangi uygarlığın başkentiydi?', 'Frig', 'Urartu', 'Hitit', 'Lidya', 'A', 'Zor'),
('"Kösedağ Savaşı" hangi iki ülke arasında gerçekleşmiştir?', 'Selçuklu-Moğol', 'Osmanlı-Moğol', 'Selçuklu-Haçlı', 'Osmanlı-Timur', 'A', 'Zor'),


('Sıvı hâldeyken elektriği ileten tek saf metal element hangisidir?', 'Galyum', 'Cıva', 'Sezyum', 'Brom', 'B', 'Zor'),
('Yaklaşık 2,71828 değerine sahip matematiksel sabit hangisidir?', 'Pi (π)', 'Euler sayısı (e)', 'Altın oran (φ)', 'Plank sabiti', 'B', 'Zor'),
('İlk kalp naklini gerçekleştiren cerrah kimdir?', '1965, Denton Cooley', 'Christiaan Barnard', 'Michael DeBakey', 'Norman Shumway', 'B', 'Zor'),
('"Ani Harabeleri" hangi Ermeni krallığının başkentiydi?', 'Urartu', 'Bagratid Ermeni Krallığı', 'Kilikya Ermeni Krallığı', 'Arşakid Ermeni Krallığı', 'B', 'Zor'),
('"Entropi her zaman artar" ilkesini ifade eden fizik kanunu hangisidir?', 'Termodinamiğin 1. Yasası', 'Termodinamiğin 2. Yasası', 'Newton''un 3. Yasası', 'Coulomb Yasası', 'B', 'Zor'),
('"Higgs Bozonu" hangi yılda deneysel olarak doğrulanmıştır?', '2008', '2012', '2010', '2014', 'B', 'Zor'),
('"Kültepe" antik kentinde bulunan tabletler hangi dilde yazılmıştır?', 'Hititçe', 'Asurca', 'Sümerce', 'Akadca', 'B', 'Zor'),
('Osmanlı''da "Mecelle" ne tür bir kanundur?', 'Osmanlı vergi kanunu', 'Osmanlı medenî kanunu', 'Osmanlı ceza kanunu', 'Osmanlı ticaret kanunu', 'B', 'Zor'),
('"Zeugma" antik kenti günümüzde hangi şehrin sınırları içindedir?', 'Adıyaman', 'Gaziantep', 'Şanlıurfa', 'Hatay', 'B', 'Zor'),
('"Öklidyen olmayan geometri" kavramını ilk kez sistematik olarak geliştiren kim ya da kimlerdir?', 'Carl Friedrich Gauss', 'Her üçü de bağımsız olarak', 'Nikolai Lobachevsky', 'Bernhard Riemann', 'B', 'Zor'),
('"Tanzimat Dönemi"nin önemli devlet adamı "Reşid Paşa"nın tam adı nedir?', 'Ahmed Reşid Paşa', 'Mustafa Reşid Paşa', 'Mehmed Reşid Paşa', 'Hüseyin Reşid Paşa', 'B', 'Zor'),
('"Kanunî" lakabıyla anılan Osmanlı padişahı kimdir?', 'II. Bayezid', 'Sultan Süleyman', 'Sultan Selim', 'III. Murad', 'B', 'Zor'),


('"Lydia" uygarlığının tarihteki en önemli katkısı nedir?', 'Alfabenin icadı', 'Demir işlemeciliği', 'Madeni paranın icadı', 'Takvimin icadı', 'C', 'Zor'),
('"Lale Devri" hangi Osmanlı padişahı döneminde yaşanmıştır?', 'II. Mustafa', 'I. Mahmud', 'III. Ahmed', 'III. Osman', 'C', 'Zor'),
('"Bir sistemin düzensizlik ölçüsü"nü ifade eden fiziksel kavram hangisidir?', 'Entalpi', 'Entalpik Değişim', 'Entropi', 'Serbest Enerji', 'C', 'Zor'),
('"Eflatun Pınar" anıtı hangi uygarlığa aittir?', 'Urartu', 'Frig', 'Hitit', 'Lidya', 'C', 'Zor'),
('"Sonsuz küçüklerin hesabı" olarak da bilinen matematiksel kavram hangisidir?', 'Cebir', 'Lineer Cebir', 'Diferansiyel Hesap (Kalkülüs)', 'İstatistik', 'C', 'Zor'),
('"Bir gazın çözünürlüğünün o gazın kısmi basıncıyla orantılı olduğunu" belirten kimyasal yasa hangisidir?', 'Raoult Yasası', 'Dalton Yasası', 'Henry Yasası', 'Graham Yasası', 'C', 'Zor'),
('"Yıldızın ışığının kütleçekimi nedeniyle kırmızıya kaymasını" ifade eden astronomi kavramı hangisidir?', 'Doppler Kayması', 'Kozmik Kızıl Kayma', 'Gravitasyonel Kızıl Kayma', 'Compton Saçılması', 'C', 'Zor'),
('"Yeniçeri Ocağı"nı lağveden Osmanlı padişahı kimdir?', 'III. Selim', 'IV. Mustafa', 'II. Mahmud', 'Abdülmecid', 'C', 'Zor'),
('"Bir maddenin ısı almadan katıdan doğrudan gaza geçmesi"ni tanımlayan kimyasal süreç hangisidir?', 'Evaporasyon', 'Kondansasyon', 'Süblimleşme', 'Füzyon', 'C', 'Zor'),
('"Alacahöyük" hangi uygarlığa ait kral mezarlarıyla bilinir?', 'Urartu', 'Frig', 'Erken Tunç Çağı (Hitit öncesi)', 'Lidya', 'C', 'Zor'),
('"Bir fotonun maddeyle etkileşiminde dalga boyunun uzamasını" açıklayan fizik kavramı hangisidir?', 'Fotoelektrik Etki', 'Çift Yarık Deneyi', 'Compton Saçılması', 'Zeeman Etkisi', 'C', 'Zor'),


('İlk Osmanlı matbaasının kurulduğu padişah dönemi hangisidir?', 'II. Mustafa', 'I. Mahmud', 'III. Mustafa', 'III. Ahmed', 'D', 'Zor'),
('"Organizmanın çevresel değişimlere karşı iç dengesini korumasını" ifade eden biyolojik kavram hangisidir?', 'Metabolizma', 'Osmoz', 'Katabolizma', 'Homeostaz', 'D', 'Zor'),
('"Birinci Meşrutiyet" hangi Osmanlı padişahı döneminde ilan edilmiştir?', 'Abdülaziz', 'V. Murad', 'Abdülmecid', 'II. Abdülhamid', 'D', 'Zor'),
('"Bir enzimin substratı için olan afinite ölçüsü"nü tanımlayan kimyasal kavram hangisidir?', 'Vmax', 'pH optimumu', 'Aktivasyon enerjisi', 'Km (Michaelis Sabiti)', 'D', 'Zor'),
('"Letoon" antik kenti hangi tanrıçaya adanmıştır?', 'Artemis', 'Athena', 'Demeter', 'Leto', 'D', 'Zor'),
('"Işığın hem dalga hem de parçacık özelliği gösterdiğini" ortaya koyan fizik deneyi hangisidir?', 'Michelson-Morley Deneyi', 'Millikan Deneyi', 'Davisson-Germer Deneyi', 'Çift Yarık Deneyi', 'D', 'Zor'),
('"Fuzuli" olarak bilinen Osmanlı bürokrat ve şairinin tam adı nedir?', 'Mehmed bin İbrahim', 'Mehmed bin Mehmed', 'Mehmed bin Ali', 'Mehmed bin Süleyman', 'D', 'Zor'),
('"Mitokondride gerçekleşen ve ATP üretimini sağlayan temel mekanizma"yı tanımlayan biyolojik süreç hangisidir?', 'Glikoliz', 'Krebs Döngüsü', 'Beta Oksidasyon', 'Oksidatif Fosforilasyon', 'D', 'Zor'),
('"Çukurova" ovasının oluşmasında rolü büyük olan iki nehir hangileridir?', 'Göksu ve Berdan', 'Manavgat ve Aksu', 'Dalaman ve Eşen', 'Seyhan ve Ceyhan', 'D', 'Zor'),
('"Yavuz" lakabıyla anılan Osmanlı padişahı kimdir?', 'II. Bayezid', 'Sultan Süleyman', 'IV. Murad', 'I. Selim', 'D', 'Zor'),
('"Perge Antik Kenti" hangi coğrafi bölgededir?', 'Ege', 'Marmara', 'İç Anadolu', 'Akdeniz', 'D', 'Zor'),
('Osmanlı''nın Akdeniz''deki hakimiyetini sona erdiren deniz savaşı hangisidir?', 'Preveze Savaşı', 'Çeşme Savaşı', 'Navarin Savaşı', 'İnebahtı Savaşı', 'D', 'Zor');
GO
-- İşlem tamamlandı.