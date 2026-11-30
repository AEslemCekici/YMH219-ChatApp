using System.Text;

namespace YMH219_ChatApp
{
    // Mesaj geçmişini / sunucu kaydını .txt dosyasına kaydeder.
    public static class MesajGecmisi
    {
        public static void Kaydet(string dosyaYolu, IEnumerable<string> satirlar, string baslik)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine(baslik);
                yazici.WriteLine($"Kayıt tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                yazici.WriteLine(new string('-', 50));
                foreach (string satir in satirlar)
                {
                    yazici.WriteLine(satir);
                }
            }
        }
    }
}