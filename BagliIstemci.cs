using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp
{
    // Sunucu tarafında, sunucuya bağlanmış tek bir istemciyi temsil eder.
    public class BagliIstemci
    {
        private readonly TcpClient _tcp;
        private readonly StreamReader _okuyucu;
        private readonly StreamWriter _yazici;
        private readonly SemaphoreSlim _yazmaKilidi = new SemaphoreSlim(1, 1);

        public string KullaniciAdi { get; set; } = "";
        public string Adres { get; }
        public DateTime BaglanmaZamani { get; } = DateTime.Now;

        public BagliIstemci(TcpClient tcp)
        {
            _tcp = tcp;
            NetworkStream akis = tcp.GetStream();
            _okuyucu = new StreamReader(akis, Encoding.UTF8);
            _yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };
            Adres = tcp.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";
        }

        public Task<string?> SatirOkuAsync()
        {
            return _okuyucu.ReadLineAsync();
        }

        // Aynı anda iki mesaj yazılıp karışmasın diye kilit kullanılır
        public async Task GonderAsync(Mesaj mesaj)
        {
            await _yazmaKilidi.WaitAsync();
            try
            {
                await _yazici.WriteLineAsync(mesaj.JsonaCevir());
            }
            finally
            {
                _yazmaKilidi.Release();
            }
        }

        public void Kapat()
        {
            try { _tcp.Close(); } catch { }
        }
    }
}