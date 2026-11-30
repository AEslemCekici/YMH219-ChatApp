namespace YMH219_ChatApp
{
    partial class FrmSunucu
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
            lblPort = new Label();
            nudPort = new NumericUpDown();
            btnBaslat = new Button();
            btnDurdur = new Button();
            lblDurum = new Label();
            lblIstemciler = new Label();
            lvwIstemciler = new ListView();
            lblKayit = new Label();
            rtbKayit = new RichTextBox();
            txtDuyuru = new TextBox();
            btnDuyuru = new Button();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
            SuspendLayout();
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(15, 22);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(38, 20);
            lblPort.TabIndex = 0;
            lblPort.Text = "Port:";
            // 
            // nudPort
            // 
            nudPort.Location = new Point(60, 19);
            nudPort.Name = "nudPort";
            nudPort.Size = new Size(80, 27);
            nudPort.TabIndex = 1;
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(155, 12);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(140, 36);
            btnBaslat.TabIndex = 2;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(303, 12);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(90, 36);
            btnDurdur.TabIndex = 3;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(410, 22);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(84, 20);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durduruldu";
            // 
            // lblIstemciler
            // 
            lblIstemciler.AutoSize = true;
            lblIstemciler.Location = new Point(12, 62);
            lblIstemciler.Name = "lblIstemciler";
            lblIstemciler.Size = new Size(133, 20);
            lblIstemciler.TabIndex = 5;
            lblIstemciler.Text = "Bağlı İstemciler (0)";
            // 
            // lvwIstemciler
            // 
            lvwIstemciler.Location = new Point(12, 84);
            lvwIstemciler.Name = "lvwIstemciler";
            lvwIstemciler.Size = new Size(340, 390);
            lvwIstemciler.TabIndex = 6;
            lvwIstemciler.UseCompatibleStateImageBehavior = false;
            // 
            // lblKayit
            // 
            lblKayit.AutoSize = true;
            lblKayit.Location = new Point(364, 62);
            lblKayit.Name = "lblKayit";
            lblKayit.Size = new Size(176, 20);
            lblKayit.TabIndex = 7;
            lblKayit.Text = "Sunucu Kaydı ve Mesajlar";
            // 
            // rtbKayit
            // 
            rtbKayit.Location = new Point(364, 84);
            rtbKayit.Name = "rtbKayit";
            rtbKayit.Size = new Size(444, 390);
            rtbKayit.TabIndex = 8;
            rtbKayit.Text = "";
            // 
            // txtDuyuru
            // 
            txtDuyuru.Location = new Point(12, 492);
            txtDuyuru.Name = "txtDuyuru";
            txtDuyuru.Size = new Size(456, 27);
            txtDuyuru.TabIndex = 9;
            // 
            // btnDuyuru
            // 
            btnDuyuru.Location = new Point(478, 486);
            btnDuyuru.Name = "btnDuyuru";
            btnDuyuru.Size = new Size(160, 34);
            btnDuyuru.TabIndex = 10;
            btnDuyuru.Text = "Duyuru Gönder";
            btnDuyuru.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(648, 486);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(160, 34);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "Kaydı Dosyaya Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // FrmSunucu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(818, 527);
            Controls.Add(btnKaydet);
            Controls.Add(btnDuyuru);
            Controls.Add(txtDuyuru);
            Controls.Add(rtbKayit);
            Controls.Add(lblKayit);
            Controls.Add(lvwIstemciler);
            Controls.Add(lblIstemciler);
            Controls.Add(lblDurum);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(nudPort);
            Controls.Add(lblPort);
            Name = "FrmSunucu";
            Text = "Chat Sunucusu";
            ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private NumericUpDown nudPort;
        private Button btnBaslat;
        private Button btnDurdur;
        private Label lblDurum;
        private Label lblIstemciler;
        private ListView lvwIstemciler;
        private Label lblKayit;
        private RichTextBox rtbKayit;
        private TextBox txtDuyuru;
        private Button btnDuyuru;
        private Button btnKaydet;
    }
}