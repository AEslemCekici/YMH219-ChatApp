using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public partial class FrmSunucu : Form
    {
        private readonly ChatSunucu _sunucu = new ChatSunucu();

        public FrmSunucu()
        {
            InitializeComponent();
            GorunumuAyarla();

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnDuyuru.Click += BtnDuyuru_Click;
            btnKaydet.Click += BtnKaydet_Click;
            txtDuyuru.KeyDown += TxtDuyuru_KeyDown;
            FormClosing += FrmSunucu_FormClosing;

            // Sunucu olayları arayüz iş parçacığında işlenir
            _sunucu.KayitEklendi += metin => ArayuzdeCalistir(() => KayitEkle(metin, Tema.Gri));
            _sunucu.MesajAlindi += mesaj => ArayuzdeCalistir(() => MesajiGoster(mesaj));
            _sunucu.IstemciListesiDegisti += () => ArayuzdeCalistir(IstemciListesiniYenile);

            DurumuGuncelle();
        }

        private void GorunumuAyarla()
        {
            Tema.FormuAyarla(this, "Chat Sunucusu", 820, 535);

            lblPort.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPort.ForeColor = Tema.Koyu;
            nudPort.Minimum = 1024;
            nudPort.Maximum = 65535;
            nudPort.Value = 5000;

            Tema.Buton(btnBaslat, Tema.Yesil);
            Tema.Buton(btnDurdur, Tema.Kirmizi);
            Tema.Buton(btnDuyuru, Tema.Mavi);
            Tema.Buton(btnKaydet, Tema.Gri);

            Tema.Baslik(lblIstemciler, 10F);
            Tema.Baslik(lblKayit, 10F);

            lvwIstemciler.View = View.Details;
            lvwIstemciler.FullRowSelect = true;
            lvwIstemciler.GridLines = true;
            lvwIstemciler.Columns.Clear();
            lvwIstemciler.Columns.Add("Kullanıcı Adı", 105);
            lvwIstemciler.Columns.Add("Adres (IP:Port)", 130);
            lvwIstemciler.Columns.Add("Bağlandı", 80);

            rtbKayit.ReadOnly = true;
            rtbKayit.BackColor = Color.White;

            txtDuyuru.PlaceholderText = "Tüm istemcilere duyuru yazın, Enter ile gönderin...";
        }

        private void BtnBaslat_Click(object? sender, EventArgs e)
        {
            try
            {
                _sunucu.Baslat((int)nudPort.Value);
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı. {nudPort.Value} portu başka bir program tarafından kullanılıyor olabilir.\n\nAyrıntı: {ex.Message}",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                KayitEkle("Sunucu başlatılamadı: " + ex.Message, Tema.Kirmizi);
            }
            DurumuGuncelle();
        }

        private void BtnDurdur_Click(object? sender, EventArgs e)
        {
            _sunucu.Durdur();
            DurumuGuncelle();
        }

        private async void BtnDuyuru_Click(object? sender, EventArgs e)
        {
            string metin = txtDuyuru.Text.Trim();
            if (metin.Length == 0)
            {
                MessageBox.Show("Lütfen duyuru metni yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _sunucu.DuyuruGonderAsync(metin);
            txtDuyuru.Clear();
        }

        private void TxtDuyuru_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnDuyuru.Enabled)
            {
                e.SuppressKeyPress = true;
                btnDuyuru.PerformClick();
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (rtbKayit.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"sunucu-kaydi-{DateTime.Now:yyyyMMdd-HHmm}.txt";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                MesajGecmisi.Kaydet(dialog.FileName, rtbKayit.Lines, "YMH219 Chat - Sunucu Kaydı");
                MessageBox.Show("Kayıt dosyaya kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KayitEkle(string metin, Color renk)
        {
            Tema.RenkliSatirEkle(rtbKayit, $"[{DateTime.Now:HH:mm:ss}] {metin}", renk);
        }

        private void MesajiGoster(Mesaj mesaj)
        {
            if (mesaj.Tip == MesajTipi.Ozel)
            {
                // Gizlilik için özel mesajın içeriği sunucuda gösterilmez
                Tema.RenkliSatirEkle(rtbKayit, $"[{mesaj.SaatMetni}] {mesaj.Gonderen} → {mesaj.Alici}: [özel mesaj]", Tema.Mor);
            }
            else
            {
                Tema.RenkliSatirEkle(rtbKayit, $"[{mesaj.SaatMetni}] {mesaj.Gonderen}: {mesaj.Icerik}", Tema.Koyu);
            }
        }

        private void IstemciListesiniYenile()
        {
            lvwIstemciler.Items.Clear();
            foreach (BagliIstemci istemci in _sunucu.Istemciler)
            {
                ListViewItem satir = new ListViewItem(istemci.KullaniciAdi);
                satir.SubItems.Add(istemci.Adres);
                satir.SubItems.Add(istemci.BaglanmaZamani.ToString("HH:mm:ss"));
                lvwIstemciler.Items.Add(satir);
            }
            lblIstemciler.Text = $"Bağlı İstemciler ({lvwIstemciler.Items.Count})";
        }

        private void DurumuGuncelle()
        {
            bool calisiyor = _sunucu.CalisiyorMu;
            btnBaslat.Enabled = !calisiyor;
            btnDurdur.Enabled = calisiyor;
            nudPort.Enabled = !calisiyor;
            txtDuyuru.Enabled = calisiyor;
            btnDuyuru.Enabled = calisiyor;

            if (calisiyor)
            {
                Tema.Durum(lblDurum, $"Çalışıyor (Port {_sunucu.Port})", Tema.Yesil);
            }
            else
            {
                Tema.Durum(lblDurum, "Durduruldu", Tema.Kirmizi);
            }
        }

        // Ağ olayları farklı iş parçacığından gelebilir; arayüz güvenli şekilde güncellenir
        private void ArayuzdeCalistir(Action islem)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke(islem);
            }
            else
            {
                islem();
            }
        }

        private void FrmSunucu_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _sunucu.Durdur();
        }
    }
}