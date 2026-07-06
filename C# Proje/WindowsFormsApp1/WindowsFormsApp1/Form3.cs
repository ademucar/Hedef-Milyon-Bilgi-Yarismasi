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

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        string baglantiCumlesi = @"Server=.\SQLEXPRESS; Database=MilyonerDB; Trusted_Connection=True;";

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Eğer tasarım ekranında doğru şıkkı seçmek için bir ComboBox (comboBox1) eklediysen
            // içini burada A, B, C, D olarak dolduruyoruz:
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] { "A", "B", "C", "D" });

            // Form açıldığında verileri DataGridView'e listele
            SorularıListele();
        }

        private void SorularıListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT ID, SoruMetni, CevapA, CevapB, CevapC, CevapD, DogruSIK FROM Sorular", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        // --- YANLIŞLIKLA ÇİFT TIKLANIP OLUŞAN BOŞ METODLAR ---
        // (Tasarım ekranının hata vermemesi için silinmeden burada kalmalılar)
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }


        // --- YENİ EKLENECEK BUTON KODLARI ---
        // DİKKAT: Bu kodların çalışması için tasarım ekranına dönüp "Ekle" butonuna (button1) 
        // ve "Sil" butonuna (button2) çift tıklayarak bu metodların içini doldurmalısın.

        // SORU EKLEME BUTONU 
        private void button1_Click(object sender, EventArgs e)
        {
            // Soru kısmı boş mu diye kontrol et
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Lütfen soruyu boş bırakmayın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO Sorular (SoruMetni, CevapA, CevapB, CevapC, CevapD, DogruSIK) VALUES (@soru, @a, @b, @c, @d, @dogru)", baglanti);

                komut.Parameters.AddWithValue("@soru", textBox1.Text);
                komut.Parameters.AddWithValue("@a", textBox2.Text);
                komut.Parameters.AddWithValue("@b", textBox3.Text);
                komut.Parameters.AddWithValue("@c", textBox4.Text);
                komut.Parameters.AddWithValue("@d", textBox5.Text);
                komut.Parameters.AddWithValue("@dogru", comboBox1.Text); // ComboBox'tan doğru şıkkı alır

                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Yeni soru başarıyla eklendi!", "Başarılı");
            SorularıListele(); // Listeyi yenile

            // İşlem bitince kutuları temizle
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1;
        }

        // SORU SİLME BUTONU
        private void button2_Click(object sender, EventArgs e)
        {
            // DataGridView'den bir satır seçilmiş mi kontrol et
            if (dataGridView1.CurrentRow != null)
            {
                int secilenID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                DialogResult cevap = MessageBox.Show("Bu soruyu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                    {
                        baglanti.Open();
                        SqlCommand komut = new SqlCommand("DELETE FROM Sorular WHERE ID = @id", baglanti);
                        komut.Parameters.AddWithValue("@id", secilenID);
                        komut.ExecuteNonQuery();
                    }
                    MessageBox.Show("Soru silindi.", "Bilgi");
                    SorularıListele(); // Silme işleminden sonra tabloyu yenile
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için tablodan bir soru seçin.", "Uyarı");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
    }
}