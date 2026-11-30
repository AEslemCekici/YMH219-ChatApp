namespace YMH219_ChatApp
{
    partial class FrmIstemci
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            lblSunucu = new Label();
            txtSunucu = new TextBox();
            lblPort = new Label();
            nudPort = new NumericUpDown();
            btnBaglan = new Button();
            btnKes = new Button();
            lblDurum = new Label();
            rtbMesajlar = new RichTextBox();
            lblKullanicilar = new Label();
            lstKullanicilar = new ListBox();
            cmbAlici = new ComboBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
            SuspendLayout();
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Location = new Point(14, 12);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(80, 15);
            lblKullanici.TabIndex = 0;
            lblKullanici.Text = "Kullanıcı Adı:";
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(14, 34);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(150, 23);
            txtKullanici.TabIndex = 1;
            // 
            // lblSunucu
            // 
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(178, 12);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Size = new Size(63, 15);
            lblSunucu.TabIndex = 2;
            lblSunucu.Text = "Sunucu IP:";
            // 
            // txtSunucu
            // 
            txtSunucu.Location = new Point(178, 34);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(120, 23);
            txtSunucu.TabIndex = 3;
            txtSunucu.Text = "127.0.0.1";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(312, 12);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 4;
            lblPort.Text = "Port:";
            // 
            // nudPort
            // 
            nudPort.Location = new Point(312, 34);
            nudPort.Name = "nudPort";
            nudPort.Size = new Size(80, 23);
            nudPort.TabIndex = 5;
            // 
            // btnBaglan
            // 
            btnBaglan.Location = new Point(406, 28);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(110, 34);
            btnBaglan.TabIndex = 6;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            // 
            // btnKes
            // 
            btnKes.Location = new Point(524, 28);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(140, 34);
            btnKes.TabIndex = 7;
            btnKes.Text = "Bağlantıyı Kes";
            btnKes.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(14, 72);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(66, 15);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Bağlı değil";
            // 
            // rtbMesajlar
            // 
            rtbMesajlar.Location = new Point(12, 100);
            rtbMesajlar.Name = "rtbMesajlar";
            rtbMesajlar.Size = new Size(480, 390);
            rtbMesajlar.TabIndex = 9;
            rtbMesajlar.Text = "";
            // 
            // lblKullanicilar
            // 
            lblKullanicilar.AutoSize = true;
            lblKullanicilar.Location = new Point(504, 78);
            lblKullanicilar.Name = "lblKullanicilar";
            lblKullanicilar.Size = new Size(78, 15);
            lblKullanicilar.TabIndex = 10;
            lblKullanicilar.Text = "Çevrimiçi (0)";
            // 
            // lstKullanicilar
            // 
            lstKullanicilar.FormattingEnabled = true;
            lstKullanicilar.ItemHeight = 15;
            lstKullanicilar.Location = new Point(504, 100);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(204, 390);
            lstKullanicilar.TabIndex = 11;
            // 
            // cmbAlici
            // 
            cmbAlici.FormattingEnabled = true;
            cmbAlici.Location = new Point(12, 503);
            cmbAlici.Name = "cmbAlici";
            cmbAlici.Size = new Size(140, 23);
            cmbAlici.TabIndex = 12;
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(160, 503);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(322, 23);
            txtMesaj.TabIndex = 13;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(492, 498);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(104, 34);
            btnGonder.TabIndex = 14;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(604, 498);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(104, 34);
            btnKaydet.TabIndex = 15;
            btnKaydet.Text = "Geçmişi Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // FrmIstemci
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 545);
            Controls.Add(btnKaydet);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(cmbAlici);
            Controls.Add(lstKullanicilar);
            Controls.Add(lblKullanicilar);
            Controls.Add(rtbMesajlar);
            Controls.Add(lblDurum);
            Controls.Add(btnKes);
            Controls.Add(btnBaglan);
            Controls.Add(nudPort);
            Controls.Add(lblPort);
            Controls.Add(txtSunucu);
            Controls.Add(lblSunucu);
            Controls.Add(txtKullanici);
            Controls.Add(lblKullanici);
            Name = "FrmIstemci";
            Text = "Chat İstemcisi";
            ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKullanici;
        private TextBox txtKullanici;
        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblPort;
        private NumericUpDown nudPort;
        private Button btnBaglan;
        private Button btnKes;
        private Label lblDurum;
        private RichTextBox rtbMesajlar;
        private Label lblKullanicilar;
        private ListBox lstKullanicilar;
        private ComboBox cmbAlici;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnKaydet;
    }
}