using System.Text.Json;

namespace YMH219_ChatApp
{
    // Sunucu ile istemci arasında gidip gelen mesajların türleri
    public enum MesajTipi
    {
        Giris,            // İstemci bağlanınca kullanıcı adını bildirir
        Sohbet,           // Herkese giden normal mesaj
        Ozel,             // Tek bir kişiye giden özel mesaj
        Sistem,           // Sunucunun bilgilendirme mesajı (katıldı, ayrıldı, duyuru)
        KullaniciListesi, // Çevrimiçi kullanıcıların listesi
        Hata              // Sunucunun hata bildirimi
    }

    // Ağ üzerinden gönderilen tek bir mesajı temsil eder.
    // Her mesaj JSON'a çevrilip tek satır olarak gönderilir.
    public class Mesaj
    {
        public MesajTipi Tip { get; set; }
        public string Gonderen { get; set; } = "";
        public string Alici { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime Zaman { get; set; } = DateTime.Now;

        public Mesaj() { }

        public Mesaj(MesajTipi tip, string gonderen, string icerik, string alici = "")
        {
            Tip = tip;
            Gonderen = gonderen;
            Icerik = icerik;
            Alici = alici;
            Zaman = DateTime.Now;
        }

        public string JsonaCevir()
        {
            return JsonSerializer.Serialize(this);
        }

        public static Mesaj? JsondanOlustur(string satir)
        {
            try
            {
                return JsonSerializer.Deserialize<Mesaj>(satir);
            }
            catch (JsonException)
            {
                return null; // Bozuk satır gelirse yok sayılır
            }
        }

        public string SaatMetni => Zaman.ToString("HH:mm:ss");
    }
}