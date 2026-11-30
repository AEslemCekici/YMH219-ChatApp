using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp
{
    // TcpClient ile sunucuya bağlanan, mesaj gönderip alan istemci.
    public class ChatIstemci
    {
        private TcpClient? _tcp;
        private StreamWriter? _yazici;

        public string KullaniciAdi { get; private set; } = "";
        public bool BagliMi => _tcp != null && _tcp.Connected;

        public event Action<Mesaj>? MesajGeldi;
        public event Action<string[]>? KullaniciListesiGeldi;
        public event Action<string>? BaglantiKoptu;

        public async Task BaglanAsync(string sunucu, int port, string kullaniciAdi)
        {
            TcpClient tcp = new TcpClient();
            using (CancellationTokenSource zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
            {
                await tcp.ConnectAsync(sunucu, port, zamanAsimi.Token); // 5 sn içinde bağlanamazsa hata
            }

            NetworkStream akis = tcp.GetStream();
            StreamReader okuyucu = new StreamReader(akis, Encoding.UTF8);
            _yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };
            _tcp = tcp;
            KullaniciAdi = kullaniciAdi;

            await GonderAsync(new Mesaj(MesajTipi.Giris, kullaniciAdi, ""));
            _ = DinleAsync(tcp, okuyucu);
        }

        private async Task DinleAsync(TcpClient tcp, StreamReader okuyucu)
        {
            string neden = "Sunucu bağlantıyı kapattı.";
            try
            {
                while (true)
                {
                    string? satir = await okuyucu.ReadLineAsync();
                    if (satir == null) break;

                    Mesaj? mesaj = Mesaj.JsondanOlustur(satir);
                    if (mesaj == null) continue;

                    if (mesaj.Tip == MesajTipi.KullaniciListesi)
                    {
                        KullaniciListesiGeldi?.Invoke(mesaj.Icerik.Split(',', StringSplitOptions.RemoveEmptyEntries));
                    }
                    else
                    {
                        MesajGeldi?.Invoke(mesaj);
                    }
                }
            }
            catch (Exception)
            {
                neden = "Sunucuyla bağlantı beklenmedik şekilde koptu.";
            }

            // Kullanıcı kendisi "Bağlantıyı Kes" dediyse olay tetiklenmez
            if (ReferenceEquals(tcp, _tcp))
            {
                Kapat();
                BaglantiKoptu?.Invoke(neden);
            }
        }

        public async Task GonderAsync(Mesaj mesaj)
        {
            if (_yazici == null)
            {
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
            }
            await _yazici.WriteLineAsync(mesaj.JsonaCevir());
        }

        public void Kes()
        {
            Kapat();
        }

        private void Kapat()
        {
            TcpClient? eski = _tcp;
            _tcp = null;
            _yazici = null;
            try { eski?.Close(); } catch { }
        }
    }
}