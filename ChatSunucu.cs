using System.Net;
using System.Net.Sockets;

namespace YMH219_ChatApp
{
    // TcpListener ile istemcileri kabul eden ve mesajları dağıtan sunucu.
    public class ChatSunucu
    {
        private TcpListener? _dinleyici;
        private CancellationTokenSource? _iptal;
        private readonly List<BagliIstemci> _istemciler = new List<BagliIstemci>();
        private readonly object _kilit = new object();

        public bool CalisiyorMu { get; private set; }
        public int Port { get; private set; }

        public event Action<string>? KayitEklendi;      // Sunucu günlüğüne yazılacak bilgi
        public event Action<Mesaj>? MesajAlindi;        // İstemciden gelen sohbet/özel mesaj
        public event Action? IstemciListesiDegisti;     // Bağlanan/ayrılan oldu

        public List<BagliIstemci> Istemciler
        {
            get { lock (_kilit) { return _istemciler.ToList(); } }
        }

        public void Baslat(int port)
        {
            _dinleyici = new TcpListener(IPAddress.Any, port);
            _dinleyici.Start(); // Port kullanılıyorsa SocketException fırlatır
            Port = port;
            CalisiyorMu = true;
            _iptal = new CancellationTokenSource();
            _ = BaglantilariKabulEtAsync(_iptal.Token);
            KayitEklendi?.Invoke($"Sunucu {port} portunda başlatıldı. İstemciler bekleniyor...");
        }

        public void Durdur()
        {
            if (!CalisiyorMu) return;
            CalisiyorMu = false;
            _iptal?.Cancel();
            try { _dinleyici?.Stop(); } catch { }

            List<BagliIstemci> kopya;
            lock (_kilit)
            {
                kopya = _istemciler.ToList();
                _istemciler.Clear();
            }
            foreach (BagliIstemci istemci in kopya)
            {
                istemci.Kapat();
            }
            IstemciListesiDegisti?.Invoke();
            KayitEklendi?.Invoke("Sunucu durduruldu. Tüm bağlantılar kapatıldı.");
        }

        private async Task BaglantilariKabulEtAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient tcp;
                try
                {
                    tcp = await _dinleyici!.AcceptTcpClientAsync(token);
                }
                catch
                {
                    break; // Sunucu durduruldu
                }
                BagliIstemci istemci = new BagliIstemci(tcp);
                _ = IstemciyiDinleAsync(istemci);
            }
        }

        private async Task IstemciyiDinleAsync(BagliIstemci istemci)
        {
            try
            {
                // İlk mesaj kullanıcı adını bildiren Giris mesajı olmalı
                string? ilkSatir = await istemci.SatirOkuAsync();
                Mesaj? giris = ilkSatir == null ? null : Mesaj.JsondanOlustur(ilkSatir);
                if (giris == null || giris.Tip != MesajTipi.Giris || string.IsNullOrWhiteSpace(giris.Gonderen))
                {
                    istemci.Kapat();
                    return;
                }

                string ad = giris.Gonderen.Trim();
                bool adKullaniliyor;
                lock (_kilit)
                {
                    adKullaniliyor = _istemciler.Any(i => i.KullaniciAdi.Equals(ad, StringComparison.OrdinalIgnoreCase));
                }
                if (adKullaniliyor)
                {
                    await istemci.GonderAsync(new Mesaj(MesajTipi.Hata, "Sunucu",
                        $"'{ad}' kullanıcı adı zaten kullanılıyor. Lütfen başka bir ad seçin."));
                    KayitEklendi?.Invoke($"'{ad}' adıyla bağlanma isteği reddedildi (ad kullanımda).");
                    istemci.Kapat();
                    return;
                }

                istemci.KullaniciAdi = ad;
                lock (_kilit) { _istemciler.Add(istemci); }
                KayitEklendi?.Invoke($"{ad} bağlandı ({istemci.Adres}).");
                IstemciListesiDegisti?.Invoke();
                await HerkeseGonderAsync(new Mesaj(MesajTipi.Sistem, "Sunucu", $"{ad} sohbete katıldı."));
                await KullaniciListesiniGonderAsync();

                // Mesaj okuma döngüsü
                while (true)
                {
                    string? satir = await istemci.SatirOkuAsync();
                    if (satir == null) break; // İstemci bağlantıyı kapattı

                    Mesaj? mesaj = Mesaj.JsondanOlustur(satir);
                    if (mesaj == null) continue;

                    mesaj.Gonderen = istemci.KullaniciAdi; // Gönderen adı sunucuda sabitlenir
                    mesaj.Zaman = DateTime.Now;

                    if (mesaj.Tip == MesajTipi.Sohbet)
                    {
                        MesajAlindi?.Invoke(mesaj);
                        await HerkeseGonderAsync(mesaj);
                    }
                    else if (mesaj.Tip == MesajTipi.Ozel)
                    {
                        MesajAlindi?.Invoke(mesaj);
                        await OzelGonderAsync(mesaj, istemci);
                    }
                }
            }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                KayitEklendi?.Invoke($"Hata ({istemci.KullaniciAdi}): {ex.Message}");
            }
            finally
            {
                await IstemciyiCikarAsync(istemci);
            }
        }

        private async Task IstemciyiCikarAsync(BagliIstemci istemci)
        {
            bool cikarildi;
            lock (_kilit) { cikarildi = _istemciler.Remove(istemci); }
            istemci.Kapat();
            if (!cikarildi || !CalisiyorMu) return;

            KayitEklendi?.Invoke($"{istemci.KullaniciAdi} ayrıldı.");
            IstemciListesiDegisti?.Invoke();
            await HerkeseGonderAsync(new Mesaj(MesajTipi.Sistem, "Sunucu", $"{istemci.KullaniciAdi} sohbetten ayrıldı."));
            await KullaniciListesiniGonderAsync();
        }

        public async Task HerkeseGonderAsync(Mesaj mesaj)
        {
            foreach (BagliIstemci istemci in Istemciler)
            {
                try
                {
                    await istemci.GonderAsync(mesaj);
                }
                catch
                {
                    // Kopmuş istemci kendi okuma döngüsünde temizlenir
                }
            }
        }

        private async Task OzelGonderAsync(Mesaj mesaj, BagliIstemci gonderen)
        {
            BagliIstemci? alici = Istemciler.FirstOrDefault(i => i.KullaniciAdi == mesaj.Alici);
            try
            {
                if (alici == null)
                {
                    await gonderen.GonderAsync(new Mesaj(MesajTipi.Hata, "Sunucu", $"'{mesaj.Alici}' şu anda çevrimiçi değil."));
                    return;
                }
                await alici.GonderAsync(mesaj);
                if (alici != gonderen)
                {
                    await gonderen.GonderAsync(mesaj); // Gönderen de kendi özel mesajını görsün
                }
            }
            catch { }
        }

        private async Task KullaniciListesiniGonderAsync()
        {
            string adlar = string.Join(",", Istemciler.Select(i => i.KullaniciAdi));
            await HerkeseGonderAsync(new Mesaj(MesajTipi.KullaniciListesi, "Sunucu", adlar));
        }

        public async Task DuyuruGonderAsync(string metin)
        {
            await HerkeseGonderAsync(new Mesaj(MesajTipi.Sistem, "Sunucu", "DUYURU: " + metin));
            KayitEklendi?.Invoke("Duyuru gönderildi: " + metin);
        }
    }
}