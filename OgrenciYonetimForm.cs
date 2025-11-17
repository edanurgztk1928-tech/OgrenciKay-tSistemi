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
using OgrenciKayitSistemi.BusinessLogic;
using System.IO;
using System.Drawing;

namespace OgrenciKayitSistemi
{
    public partial class OgrenciYonetimForm : Form
    {
        private int seciliOgrenciID = 0;
        private byte[] seciliFotografBytes;


        public OgrenciYonetimForm()
        {
            InitializeComponent();
        }

        private void OgrenciYonetimForm_Load(object sender, EventArgs e)
        {
            OgrencileriListele();
        }

        private void OgrencileriListele(string aramaMetni = "")
        {

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                {
                    string query;
                    // Arama kutusu boş mu diye kontrol ediyor.
                    if (string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        // Boşsa: Tüm aktif öğrencileri getir.
                        query = "SELECT * FROM Ogrenciler WHERE Durum = 'Aktif'";
                    }
                    else
                    {
                        // Doluysa: Ad, Soyad, No veya TC'de arama yapan sorguyu hazırla.
                        query = @"SELECT * FROM Ogrenciler 
                            WHERE Durum = 'Aktif' AND 
                                (Ad LIKE @arama OR 
                                Soyad LIKE @arama OR 
                                OgrenciNo LIKE @arama OR 
                                TCKimlik LIKE @arama)";
                    }

                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);

                    // Eğer arama metni doluysa, sorguya parametreyi ekle.
                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        dataAdapter.SelectCommand.Parameters.AddWithValue("@arama", "%" + aramaMetni + "%");
                    }

                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dgvOgrenciler.DataSource = dataTable;

                    
                    if (dgvOgrenciler.Columns["OgrenciID"] != null) dgvOgrenciler.Columns["OgrenciID"].HeaderText = "ID";
                    if (dgvOgrenciler.Columns["OgrenciNo"] != null) dgvOgrenciler.Columns["OgrenciNo"].HeaderText = "Öğrenci No";
                    if (dgvOgrenciler.Columns["Ad"] != null) dgvOgrenciler.Columns["Ad"].HeaderText = "Adı";
                    if (dgvOgrenciler.Columns["Soyad"] != null) dgvOgrenciler.Columns["Soyad"].HeaderText = "Soyadı";
                    if (dgvOgrenciler.Columns["TCKimlik"] != null) dgvOgrenciler.Columns["TCKimlik"].HeaderText = "TC Kimlik";
                    if (dgvOgrenciler.Columns["DogumTarihi"] != null) dgvOgrenciler.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                    if (dgvOgrenciler.Columns["Cinsiyet"] != null) dgvOgrenciler.Columns["Cinsiyet"].HeaderText = "Cinsiyet";
                    if (dgvOgrenciler.Columns["Telefon"] != null) dgvOgrenciler.Columns["Telefon"].HeaderText = "Telefon";
                    if (dgvOgrenciler.Columns["Eposta"] != null) dgvOgrenciler.Columns["Eposta"].HeaderText = "E-posta";
                    if (dgvOgrenciler.Columns["Adres"] != null) dgvOgrenciler.Columns["Adres"].HeaderText = "Adres";
                    if (dgvOgrenciler.Columns["KayitTarihi"] != null) dgvOgrenciler.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
                    if (dgvOgrenciler.Columns["Fotograf"] != null) dgvOgrenciler.Columns["Fotograf"].Visible = false;
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenciler listelenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            //  Zorunlu alan kontrolü 
            if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text) ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTcKimlik.Text))
            {
                MessageBox.Show("Lütfen Öğrenci No, Ad, Soyad ve TC Kimlik alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                {
                    // Sorguya "Fotograf" kolonu ekledim 
                    string query = "INSERT INTO Ogrenciler (OgrenciNo, Ad, Soyad, TCKimlik, DogumTarihi, Cinsiyet, Telefon, Eposta, Adres, KayitTarihi, Fotograf) VALUES (@ogrNo, @ad, @soyad, @tc, @dogumTarihi, @cinsiyet, @telefon, @eposta, @adres, @kayitTarihi, @fotograf)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // ... Diğer parametreler aynı kalacak ...
                        command.Parameters.AddWithValue("@ogrNo", txtOgrenciNo.Text);
                        command.Parameters.AddWithValue("@ad", txtAd.Text);
                        command.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                        command.Parameters.AddWithValue("@tc", txtTcKimlik.Text);
                        command.Parameters.AddWithValue("@dogumTarihi", dtpDogumTarihi.Value);
                        command.Parameters.AddWithValue("@cinsiyet", cmbCinsiyet.SelectedItem?.ToString() ?? "");
                        command.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                        command.Parameters.AddWithValue("@eposta", txtEposta.Text);
                        command.Parameters.AddWithValue("@adres", txtAdres.Text);
                        command.Parameters.AddWithValue("@kayitTarihi", DateTime.Now);

                        // Fotoğraf parametresi
                        if (seciliFotografBytes != null)
                        {
                            command.Parameters.AddWithValue("@fotograf", seciliFotografBytes);
                        }
                        else
                        {
                            // Eğer fotoğraf seçilmediyse, veritabanına NULL gönderiyoruz.
                            command.Parameters.AddWithValue("@fotograf", DBNull.Value);
                        }

                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                MessageBox.Show("Öğrenci başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                FormuTemizle();
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
            
        }

        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
    {
        DataGridViewRow secilenSatir = dgvOgrenciler.Rows[e.RowIndex];

        seciliOgrenciID = Convert.ToInt32(secilenSatir.Cells["OgrenciID"].Value);
        txtOgrenciNo.Text = secilenSatir.Cells["OgrenciNo"].Value.ToString();
        txtAd.Text = secilenSatir.Cells["Ad"].Value.ToString();
        txtSoyad.Text = secilenSatir.Cells["Soyad"].Value.ToString();
        txtTcKimlik.Text = secilenSatir.Cells["TCKimlik"].Value.ToString();
        txtTelefon.Text = secilenSatir.Cells["Telefon"].Value.ToString();
        txtEposta.Text = secilenSatir.Cells["Eposta"].Value.ToString();
        txtAdres.Text = secilenSatir.Cells["Adres"].Value.ToString();

        string cinsiyet = secilenSatir.Cells["Cinsiyet"].Value.ToString();
        if (cinsiyet == "Erkek")
        {
            cmbCinsiyet.SelectedIndex = 0;
        }
        else if (cinsiyet == "Kadın")
        {
            cmbCinsiyet.SelectedIndex = 1;
        }
        else
        {
            cmbCinsiyet.SelectedIndex = -1;
        }

        if (secilenSatir.Cells["DogumTarihi"].Value != DBNull.Value)
        {
            dtpDogumTarihi.Value = Convert.ToDateTime(secilenSatir.Cells["DogumTarihi"].Value);
        }

        if (secilenSatir.Cells["Fotograf"].Value != DBNull.Value)
        {
            byte[] fotografBytes = (byte[])secilenSatir.Cells["Fotograf"].Value;
            using (MemoryStream ms = new MemoryStream(fotografBytes))
            {
                pictureBoxOgrenci.Image = Image.FromStream(ms);
            }
            seciliFotografBytes = fotografBytes;
        }
        else
        {
            pictureBoxOgrenci.Image = null;
            seciliFotografBytes = null;
        }
    }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {


            // 1. ADIM: Bir öğrencinin seçili olup olmadığını kontrol et.
            // seciliOgrenciID, CellClick olayında set ediliyor. Eğer 0 ise, kimse seçilmemiştir.
            if (seciliOgrenciID == 0)
            {
                MessageBox.Show("Lütfen silmek için bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Metodun geri kalanını çalıştırmadan çık.
            }

            // 2. ADIM: Kullanıcıya silme işlemini onayla. Bu, yanlışlıkla silmeleri önler.
            DialogResult onay = MessageBox.Show("Seçili öğrenciyi silmek istediğinizden emin misiniz? Bu işlem öğrenciyi pasif duruma getirecektir.", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Eğer kullanıcı "Evet" demezse, işlemi iptal et.
            if (onay != DialogResult.Yes)
            {
                return;
            }

            // 3. ADIM: Silme (Durumu Güncelleme) işlemini yap.
            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                {
                    // Komutumuz bir DELETE değil, bir UPDATE komutudur (Soft Delete).
                    string query = "UPDATE Ogrenciler SET Durum = 'Pasif' WHERE OgrenciID = @id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // SQL Injection'a karşı koruma için parametre kullanıyoruz.
                        command.Parameters.AddWithValue("@id", seciliOgrenciID);

                        connection.Open();
                        command.ExecuteNonQuery(); // Komutu çalıştır.
                        connection.Close();
                    }
                }

                MessageBox.Show("Öğrenci başarıyla silindi (pasif duruma getirildi).", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. ADIM: Listeyi ve formu yenile.
                OgrencileriListele(); // Liste güncellenir ve pasif olan öğrenci kaybolur.
                FormuTemizle();      // Form temizlenir.
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci silinirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void FormuTemizle()
        {
            txtOgrenciNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTcKimlik.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();

            // ComboBox ve DateTimePicker'ı varsayılan değerlerine döndürelim.
            cmbCinsiyet.SelectedIndex = -1; // Hiçbir şeyin seçili olmamasını sağlar.
            dtpDogumTarihi.Value = DateTime.Now; // Tarihi bugüne ayarlar.

            // PictureBox'ı temizleyelim (eğer doluysa).
            pictureBoxOgrenci.Image = null;
            seciliFotografBytes = null;

            // Seçili öğrenci ID'sini sıfırlayalım ki yanlışlıkla güncelleme/silme yapılmasın.
            seciliOgrenciID = 0;

            // İmleci (focus) ilk kontrole, yani Öğrenci No'ya getirelim.
            txtOgrenciNo.Focus();

        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {

            if (seciliOgrenciID == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir öğrenci seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text) ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTcKimlik.Text) ||
                cmbCinsiyet.SelectedItem == null)
            {
                MessageBox.Show("Lütfen yıldızlı alanları doldurun: Öğrenci No, Ad, Soyad, TC Kimlik ve Cinsiyet.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                {
                    string query = @"UPDATE Ogrenciler SET 
                                OgrenciNo = @ogrNo, Ad = @ad, Soyad = @soyad, TCKimlik = @tc, 
                                DogumTarihi = @dogumTarihi, Cinsiyet = @cinsiyet, Telefon = @telefon, 
                                Eposta = @eposta, Adres = @adres, Fotograf = @fotograf 
                             WHERE OgrenciID = @id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ogrNo", txtOgrenciNo.Text);
                        command.Parameters.AddWithValue("@ad", txtAd.Text);
                        command.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                        command.Parameters.AddWithValue("@tc", txtTcKimlik.Text);
                        command.Parameters.AddWithValue("@dogumTarihi", dtpDogumTarihi.Value);
                        command.Parameters.AddWithValue("@cinsiyet", cmbCinsiyet.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                        command.Parameters.AddWithValue("@eposta", txtEposta.Text);
                        command.Parameters.AddWithValue("@adres", txtAdres.Text);
                        command.Parameters.AddWithValue("@id", seciliOgrenciID);

                        if (seciliFotografBytes != null)
                        {
                            command.Parameters.AddWithValue("@fotograf", seciliFotografBytes);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@fotograf", DBNull.Value);
                        }

                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                MessageBox.Show("Öğrenci bilgileri başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OgrencileriListele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            OgrencileriListele(txtArama.Text);
        }

        private void btnFotografSec_Click(object sender, EventArgs e)
        {
            // Dosya seçme penceresi oluşturuyoruz.
            OpenFileDialog ofd = new OpenFileDialog();

            // Pencerede sadece resim dosyalarının görünmesini sağlıyoruz.
            ofd.Filter = "Resim Dosyaları (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            // Pencere açıldığında "Tamam" butonuna basılırsa...
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Seçilen resmi PictureBox'ta göster.
                pictureBoxOgrenci.Image = new Bitmap(ofd.FileName);

                // Seçilen resim dosyasını byte dizisine çevirip saklıyoruz.
                // Veritabanına bu byte dizisini kaydedeceğiz.
                seciliFotografBytes = File.ReadAllBytes(ofd.FileName);
            }
        }

        private void OgrenciYonetimForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); //Programı kapatmak için uygulamaya çıkış yaptırdım
        }
    }
}


