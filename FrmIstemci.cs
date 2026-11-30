using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public partial class FrmIstemci : Form
    {
        private const string Herkes = "Herkes";
        private readonly ChatIstemci _istemci = new ChatIstemci();
        private string? _sonHata;

        public FrmIstemci() : this("")
        {
        }

        public FrmIstemci(string onerilenAd)
        {
            InitializeComponent();
            GorunumuAyarla();
            txtKullanici.Text = onerilenAd;

            btnBaglan.Click += BtnBaglan_Click;
            btnKes.Click += BtnKes_Click;
            btnGonder.Click += BtnGonder_Click;
            btnKaydet.Click += BtnKaydet_Click;
            lstKullanicilar.DoubleClick += LstKullanicilar_DoubleClick;
            FormClosing += (s, e) => _istemci.Kes();

            // Ağdan gelen olaylar arayüz iş parçacığında işlenir
            _istemci.MesajGeldi += mesaj => ArayuzdeCalistir(() => MesajiGoster(mesaj));
            _istemci.KullaniciListesiGeldi += adlar => ArayuzdeCalistir(() => KullanicilariGoster(adlar));
            _istemci.BaglantiKoptu += neden => ArayuzdeCalistir(() => BaglantiKoptu(neden));

            DurumuGuncelle(false);
        }

        private void GorunumuAyarla()
        {
            Tema.FormuAyarla(this, "Chat İstemcisi", 720, 545);

            foreach (Label etiket in new[] { lblKullanici, lblSunucu, lblPort })
            {
                etiket.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                etiket.ForeColor = Tema.Koyu;
            }
            Tema.Baslik(lblKullanicilar, 10F);

            nudPort.Minimum = 1024;
            nudPort.Maximum = 65535;
            nudPort.Value = 5000;
            txtKullanici.MaxLength = 20;

            Tema.Buton(btnBaglan, Tema.Yesil);
            Tema.Buton(btnKes, Tema.Kirmizi);
            Tema.Buton(btnGonder, Tema.Mavi);
            Tema.Buton(btnKaydet, Tema.Gri);

            rtbMesajlar.ReadOnly = true;
            rtbMesajlar.BackColor = Color.White;
            lstKullanicilar.Font = new Font("Segoe UI", 10F);

            cmbAlici.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlici.Items.Clear();
            cmbAlici.Items.Add(Herkes);
            cmbAlici.SelectedIndex = 0;

            txtMesaj.MaxLength = 500;
            txtMesaj.PlaceholderText = "Mesajınızı yazın, Enter ile gönderin...";
            AcceptButton = btnGonder; // Enter tuşu Gönder'e basar
        }

        private async void BtnBaglan_Click(object? sender, EventArgs e)
        {
            string ad = txtKullanici.Text.Trim();
            string sunucu = txtSunucu.Text.Trim();

            if (ad.Length == 0)
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullanici.Focus();
                return;
            }
            if (!ad.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'))
            {
                MessageBox.Show("Kullanıcı adında yalnızca harf, rakam, _ ve - kullanılabilir (boşluk ve virgül olmamalı).",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullanici.Focus();
                return;
            }
            if (sunucu.Length == 0)
            {
                MessageBox.Show("Lütfen sunucu IP adresini girin (aynı bilgisayar için 127.0.0.1).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSunucu.Focus();
                return;
            }

            btnBaglan.Enabled = false;
            Tema.Durum(lblDurum, "Bağlanıyor...", Tema.Turuncu);
            _sonHata = null;

            try
            {
                await _istemci.BaglanAsync(sunucu, (int)nudPort.Value, ad);
                DurumuGuncelle(true);
                Tema.RenkliSatirEkle(rtbMesajlar, $"[{DateTime.Now:HH:mm:ss}] {sunucu}:{nudPort.Value} sunucusuna '{ad}' olarak bağlanıldı.", Tema.Yesil, true);
                txtMesaj.Focus();
            }
            catch (OperationCanceledException)
            {
                BaglantiHatasi("Sunucuya bağlanırken zaman aşımı oluştu (5 sn). Sunucu adresini kontrol edin.");
            }
            catch (SocketException)
            {
                BaglantiHatasi($"Sunucuya bağlanılamadı ({sunucu}:{nudPort.Value}).\n\nSunucunun başlatıldığından, IP adresinin ve port numarasının doğru olduğundan emin olun.");
            }
            catch (Exception ex)
            {
                BaglantiHatasi("Bağlantı hatası: " + ex.Message);
            }
        }

        private void BaglantiHatasi(string mesaj)
        {
            _istemci.Kes();
            DurumuGuncelle(false);
            Tema.RenkliSatirEkle(rtbMesajlar, $"[{DateTime.Now:HH:mm:ss}] {mesaj.Replace("\n\n", " ")}", Tema.Kirmizi);
            MessageBox.Show(mesaj, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BtnKes_Click(object? sender, EventArgs e)
        {
            _istemci.Kes();
            DurumuGuncelle(false);
            KullanicilariGoster(Array.Empty<string>());
            Tema.RenkliSatirEkle(rtbMesajlar, $"[{DateTime.Now:HH:mm:ss}] Bağlantı kesildi.", Tema.Gri);
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0 || !_istemci.BagliMi) return;

            string alici = cmbAlici.SelectedItem?.ToString() ?? Herkes;
            Mesaj mesaj = alici == Herkes
                ? new Mesaj(MesajTipi.Sohbet, _istemci.KullaniciAdi, metin)
                : new Mesaj(MesajTipi.Ozel, _istemci.KullaniciAdi, metin, alici);

            try
            {
                await _istemci.GonderAsync(mesaj);
                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MesajiGoster(Mesaj mesaj)
        {
            string saat = $"[{mesaj.SaatMetni}] ";
            switch (mesaj.Tip)
            {
                case MesajTipi.Sohbet:
                    bool benim = mesaj.Gonderen == _istemci.KullaniciAdi;
                    Tema.RenkliSatirEkle(rtbMesajlar, saat + (benim ? "Ben" : mesaj.Gonderen) + ": " + mesaj.Icerik,
                        benim ? Tema.Mavi : Tema.Koyu, benim);
                    _sonHata = null;
                    break;

                case MesajTipi.Ozel:
                    string yon = mesaj.Gonderen == _istemci.KullaniciAdi ? $"Ben → {mesaj.Alici}" : $"{mesaj.Gonderen} → Ben";
                    Tema.RenkliSatirEkle(rtbMesajlar, saat + $"(Özel) {yon}: {mesaj.Icerik}", Tema.Mor, true);
                    break;

                case MesajTipi.Sistem:
                    Tema.RenkliSatirEkle(rtbMesajlar, saat + "*** " + mesaj.Icerik + " ***", Tema.Turuncu);
                    _sonHata = null;
                    break;

                case MesajTipi.Hata:
                    _sonHata = mesaj.Icerik;
                    Tema.RenkliSatirEkle(rtbMesajlar, saat + "HATA: " + mesaj.Icerik, Tema.Kirmizi, true);
                    break;
            }
        }

        private void KullanicilariGoster(string[] adlar)
        {
            string? seciliAlici = cmbAlici.SelectedItem?.ToString();

            lstKullanicilar.Items.Clear();
            cmbAlici.Items.Clear();
            cmbAlici.Items.Add(Herkes);

            foreach (string ad in adlar)
            {
                bool ben = ad == _istemci.KullaniciAdi;
                lstKullanicilar.Items.Add(ben ? ad + " (ben)" : ad);
                if (!ben) cmbAlici.Items.Add(ad);
            }

            cmbAlici.SelectedItem = seciliAlici != null && cmbAlici.Items.Contains(seciliAlici) ? seciliAlici : Herkes;
            lblKullanicilar.Text = $"Çevrimiçi ({adlar.Length})";
        }

        // Listede bir kullanıcıya çift tıklayınca özel mesaj alıcısı olarak seçilir
        private void LstKullanicilar_DoubleClick(object? sender, EventArgs e)
        {
            if (lstKullanicilar.SelectedItem is string secilen)
            {
                string ad = secilen.Replace(" (ben)", "");
                if (cmbAlici.Items.Contains(ad))
                {
                    cmbAlici.SelectedItem = ad;
                    txtMesaj.Focus();
                }
            }
        }

        private void BaglantiKoptu(string neden)
        {
            string mesaj = _sonHata ?? neden;
            _sonHata = null;
            DurumuGuncelle(false);
            KullanicilariGoster(Array.Empty<string>());
            Tema.RenkliSatirEkle(rtbMesajlar, $"[{DateTime.Now:HH:mm:ss}] Bağlantı koptu: {mesaj}", Tema.Kirmizi, true);
            MessageBox.Show(mesaj, "Bağlantı Koptu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (rtbMesajlar.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"sohbet-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}.txt";
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                string kullanici = _istemci.KullaniciAdi.Length > 0 ? _istemci.KullaniciAdi : txtKullanici.Text.Trim();
                MesajGecmisi.Kaydet(dialog.FileName, rtbMesajlar.Lines, $"YMH219 Chat - Sohbet Geçmişi ({kullanici})");
                MessageBox.Show("Mesaj geçmişi dosyaya kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DurumuGuncelle(bool bagli)
        {
            btnBaglan.Enabled = !bagli;
            btnKes.Enabled = bagli;
            txtKullanici.Enabled = !bagli;
            txtSunucu.Enabled = !bagli;
            nudPort.Enabled = !bagli;
            txtMesaj.Enabled = bagli;
            btnGonder.Enabled = bagli;
            cmbAlici.Enabled = bagli;

            if (bagli)
            {
                Tema.Durum(lblDurum, $"Bağlı: {_istemci.KullaniciAdi}", Tema.Yesil);
                Text = $"Chat İstemcisi - {_istemci.KullaniciAdi}";
            }
            else
            {
                Tema.Durum(lblDurum, "Bağlı değil", Tema.Kirmizi);
                Text = "Chat İstemcisi";
            }
        }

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
    }
}