using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OgrenciKayitSistemi.BusinessLogic;

namespace OgrenciKayitSistemi
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {

            // 1. ADIM: Metin kutularının boş olup olmadığını kontrol et.
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                {
                    // 2. ADIM: Veritabanında eşleşen kullanıcıyı ara.
                    // NOT: Güvenlik için normalde şifreler hash'lenir, bu projede basitlik için düz metin kontrolü yapıyoruz.
                    string query = "SELECT * FROM Kullanicilar WHERE KullaniciAdi = @kullaniciAdi AND Sifre = @sifre";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@kullaniciAdi", txtKullaniciAdi.Text);
                        command.Parameters.AddWithValue("@sifre", txtSifre.Text); // Staj projesi olduğu için hash'leme eklenmedi.

                        connection.Open();

                        // SqlDataReader, sorgudan dönen sonuçları satır satır okumamızı sağlar.
                        SqlDataReader reader = command.ExecuteReader();

                        // 3. ADIM: Sonucu kontrol et.
                        if (reader.HasRows) // Eğer sorgu en az bir satır döndürdüyse, kullanıcı bilgileri doğrudur.
                        {
                            MessageBox.Show("Giriş başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Bu giriş formunu gizle.
                            this.Hide();

                            // Ana formu (OgrenciYonetimForm) oluştur ve göster.
                            OgrenciYonetimForm anaForm = new OgrenciYonetimForm();
                            anaForm.Show();
                        }
                        else // Eşleşen kayıt bulunamadıysa...
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        reader.Close();
                        connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısında bir hata oluştu: " + ex.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
    

