namespace OgrenciKayitSistemi
{
    partial class OgrenciYonetimForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbOgrenciBilgileri = new System.Windows.Forms.GroupBox();
            this.pictureBoxOgrenci = new System.Windows.Forms.PictureBox();
            this.btnFotografSec = new System.Windows.Forms.Button();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOgrenciNo = new System.Windows.Forms.Label();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.txtOgrenciNo = new System.Windows.Forms.TextBox();
            this.txtTcKimlik = new System.Windows.Forms.TextBox();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblTcKimlik = new System.Windows.Forms.Label();
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lblArama = new System.Windows.Forms.Label();
            this.gbOgrenciBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOgrenci)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.SuspendLayout();
            // 
            // gbOgrenciBilgileri
            // 
            this.gbOgrenciBilgileri.Controls.Add(this.pictureBoxOgrenci);
            this.gbOgrenciBilgileri.Controls.Add(this.btnFotografSec);
            this.gbOgrenciBilgileri.Controls.Add(this.txtAdres);
            this.gbOgrenciBilgileri.Controls.Add(this.cmbCinsiyet);
            this.gbOgrenciBilgileri.Controls.Add(this.lblAdres);
            this.gbOgrenciBilgileri.Controls.Add(this.txtEposta);
            this.gbOgrenciBilgileri.Controls.Add(this.btnTemizle);
            this.gbOgrenciBilgileri.Controls.Add(this.txtTelefon);
            this.gbOgrenciBilgileri.Controls.Add(this.lblEposta);
            this.gbOgrenciBilgileri.Controls.Add(this.dtpDogumTarihi);
            this.gbOgrenciBilgileri.Controls.Add(this.lblOgrenciNo);
            this.gbOgrenciBilgileri.Controls.Add(this.btnSil);
            this.gbOgrenciBilgileri.Controls.Add(this.lblTelefon);
            this.gbOgrenciBilgileri.Controls.Add(this.btnGuncelle);
            this.gbOgrenciBilgileri.Controls.Add(this.txtOgrenciNo);
            this.gbOgrenciBilgileri.Controls.Add(this.txtTcKimlik);
            this.gbOgrenciBilgileri.Controls.Add(this.lblCinsiyet);
            this.gbOgrenciBilgileri.Controls.Add(this.btnEkle);
            this.gbOgrenciBilgileri.Controls.Add(this.txtSoyad);
            this.gbOgrenciBilgileri.Controls.Add(this.lblAd);
            this.gbOgrenciBilgileri.Controls.Add(this.lblDogumTarihi);
            this.gbOgrenciBilgileri.Controls.Add(this.txtAd);
            this.gbOgrenciBilgileri.Controls.Add(this.lblSoyad);
            this.gbOgrenciBilgileri.Controls.Add(this.lblTcKimlik);
            this.gbOgrenciBilgileri.Location = new System.Drawing.Point(12, 12);
            this.gbOgrenciBilgileri.Name = "gbOgrenciBilgileri";
            this.gbOgrenciBilgileri.Size = new System.Drawing.Size(591, 574);
            this.gbOgrenciBilgileri.TabIndex = 0;
            this.gbOgrenciBilgileri.TabStop = false;
            this.gbOgrenciBilgileri.Text = "Öğrenci Bilgileri";
            // 
            // pictureBoxOgrenci
            // 
            this.pictureBoxOgrenci.Location = new System.Drawing.Point(6, 40);
            this.pictureBoxOgrenci.Name = "pictureBoxOgrenci";
            this.pictureBoxOgrenci.Size = new System.Drawing.Size(192, 234);
            this.pictureBoxOgrenci.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxOgrenci.TabIndex = 20;
            this.pictureBoxOgrenci.TabStop = false;
            // 
            // btnFotografSec
            // 
            this.btnFotografSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFotografSec.Location = new System.Drawing.Point(6, 292);
            this.btnFotografSec.Name = "btnFotografSec";
            this.btnFotografSec.Size = new System.Drawing.Size(192, 45);
            this.btnFotografSec.TabIndex = 25;
            this.btnFotografSec.Text = "Fotoğraf Seç";
            this.btnFotografSec.UseVisualStyleBackColor = true;
            this.btnFotografSec.Click += new System.EventHandler(this.btnFotografSec_Click);
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(377, 386);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(149, 22);
            this.txtAdres.TabIndex = 17;
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Items.AddRange(new object[] {
            "Erkek",
            "Kadın"});
            this.cmbCinsiyet.Location = new System.Drawing.Point(377, 241);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.Size = new System.Drawing.Size(149, 24);
            this.cmbCinsiyet.TabIndex = 19;
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdres.Location = new System.Drawing.Point(292, 386);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(64, 20);
            this.lblAdres.TabIndex = 10;
            this.lblAdres.Text = "Adres:";
            // 
            // txtEposta
            // 
            this.txtEposta.Location = new System.Drawing.Point(377, 336);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(149, 22);
            this.txtEposta.TabIndex = 16;
            // 
            // btnTemizle
            // 
            this.btnTemizle.AutoSize = true;
            this.btnTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTemizle.Location = new System.Drawing.Point(428, 530);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(98, 35);
            this.btnTemizle.TabIndex = 24;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(377, 292);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(149, 22);
            this.txtTelefon.TabIndex = 15;
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEposta.Location = new System.Drawing.Point(274, 338);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(82, 20);
            this.lblEposta.TabIndex = 9;
            this.lblEposta.Text = "E-Posta:";
            // 
            // dtpDogumTarihi
            // 
            this.dtpDogumTarihi.Location = new System.Drawing.Point(377, 195);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(200, 22);
            this.dtpDogumTarihi.TabIndex = 18;
            // 
            // lblOgrenciNo
            // 
            this.lblOgrenciNo.AutoSize = true;
            this.lblOgrenciNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOgrenciNo.Location = new System.Drawing.Point(246, 40);
            this.lblOgrenciNo.Name = "lblOgrenciNo";
            this.lblOgrenciNo.Size = new System.Drawing.Size(110, 20);
            this.lblOgrenciNo.TabIndex = 2;
            this.lblOgrenciNo.Text = "Öğrenci No:";
            // 
            // btnSil
            // 
            this.btnSil.AutoSize = true;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(289, 530);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 35);
            this.btnSil.TabIndex = 23;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTelefon.Location = new System.Drawing.Point(279, 294);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(77, 20);
            this.lblTelefon.TabIndex = 8;
            this.lblTelefon.Text = "Telefon:";
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.AutoSize = true;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(127, 530);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(107, 35);
            this.btnGuncelle.TabIndex = 22;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // txtOgrenciNo
            // 
            this.txtOgrenciNo.Location = new System.Drawing.Point(377, 38);
            this.txtOgrenciNo.Name = "txtOgrenciNo";
            this.txtOgrenciNo.Size = new System.Drawing.Size(149, 22);
            this.txtOgrenciNo.TabIndex = 11;
            // 
            // txtTcKimlik
            // 
            this.txtTcKimlik.Location = new System.Drawing.Point(377, 155);
            this.txtTcKimlik.Name = "txtTcKimlik";
            this.txtTcKimlik.Size = new System.Drawing.Size(149, 22);
            this.txtTcKimlik.TabIndex = 14;
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCinsiyet.Location = new System.Drawing.Point(273, 241);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(83, 20);
            this.lblCinsiyet.TabIndex = 7;
            this.lblCinsiyet.Text = "Cinsiyet:";
            // 
            // btnEkle
            // 
            this.btnEkle.AutoSize = true;
            this.btnEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.Location = new System.Drawing.Point(6, 530);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 35);
            this.btnEkle.TabIndex = 21;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(377, 113);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(149, 22);
            this.txtSoyad.TabIndex = 13;
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAd.Location = new System.Drawing.Point(314, 75);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(42, 20);
            this.lblAd.TabIndex = 3;
            this.lblAd.Text = "Adı:";
            // 
            // lblDogumTarihi
            // 
            this.lblDogumTarihi.AutoSize = true;
            this.lblDogumTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDogumTarihi.Location = new System.Drawing.Point(234, 195);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(122, 20);
            this.lblDogumTarihi.TabIndex = 6;
            this.lblDogumTarihi.Text = "Doğum Tarihi";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(377, 73);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(149, 22);
            this.txtAd.TabIndex = 12;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoyad.Location = new System.Drawing.Point(285, 115);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(71, 20);
            this.lblSoyad.TabIndex = 4;
            this.lblSoyad.Text = "Soyadı:";
            // 
            // lblTcKimlik
            // 
            this.lblTcKimlik.AutoSize = true;
            this.lblTcKimlik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTcKimlik.Location = new System.Drawing.Point(231, 155);
            this.lblTcKimlik.Name = "lblTcKimlik";
            this.lblTcKimlik.Size = new System.Drawing.Size(125, 20);
            this.lblTcKimlik.TabIndex = 5;
            this.lblTcKimlik.Text = "TC Kimlik No:";
            // 
            // dgvOgrenciler
            // 
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciler.Location = new System.Drawing.Point(645, 87);
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.RowHeadersWidth = 51;
            this.dgvOgrenciler.RowTemplate.Height = 24;
            this.dgvOgrenciler.Size = new System.Drawing.Size(715, 490);
            this.dgvOgrenciler.TabIndex = 1;
            this.dgvOgrenciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciler_CellClick);
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(868, 56);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(351, 22);
            this.txtArama.TabIndex = 27;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // lblArama
            // 
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblArama.Location = new System.Drawing.Point(694, 52);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(135, 25);
            this.lblArama.TabIndex = 28;
            this.lblArama.Text = "Öğrenci Ara:";
            // 
            // OgrenciYonetimForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1372, 598);
            this.Controls.Add(this.lblArama);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.dgvOgrenciler);
            this.Controls.Add(this.gbOgrenciBilgileri);
            this.Name = "OgrenciYonetimForm";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OgrenciYonetimForm_FormClosing);
            this.Load += new System.EventHandler(this.OgrenciYonetimForm_Load);
            this.gbOgrenciBilgileri.ResumeLayout(false);
            this.gbOgrenciBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOgrenci)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbOgrenciBilgileri;
        private System.Windows.Forms.DataGridView dgvOgrenciler;
        private System.Windows.Forms.Label lblOgrenciNo;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblTcKimlik;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtOgrenciNo;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtTcKimlik;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.PictureBox pictureBoxOgrenci;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnFotografSec;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblArama;
    }
}

