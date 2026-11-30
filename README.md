# YMH219-ChatApp — İstemci-Sunucu Chat Uygulaması

C# ve Windows Forms ile geliştirilmiş, TCP/IP üzerinden çalışan istemci-sunucu sohbet uygulamasıdır. Bir sunucu ve ona bağlanan birden fazla istemci aynı bilgisayarda veya aynı yerel ağda gerçek zamanlı mesajlaşabilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

## Kullanılan Teknolojiler

- C# / .NET (Windows Forms)
- TCP/IP: `TcpListener` (sunucu) ve `TcpClient` (istemci)
- `NetworkStream`, `StreamReader` / `StreamWriter`
- Asenkron programlama: `async` / `await`
- `System.Text.Json` (mesajlar JSON satırı olarak gönderilir)
- Hata yönetimi: `try-catch`, `SocketException`, zaman aşımı

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:

        git clone https://github.com/aeslemcekici/YMH219-ChatApp.git

2. `YMH219-ChatApp.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

## Nasıl Kullanılır

1. Başlangıç penceresinde **Sunucu Penceresini Aç**'a tıklayın, port numarasını kontrol edip (varsayılan 5000) **Sunucuyu Başlat**'a basın.
2. Başlangıç penceresinde **Yeni İstemci Penceresi Aç** ile bir veya daha fazla istemci açın.
3. Her istemcide kullanıcı adı, sunucu IP adresi (aynı bilgisayar için `127.0.0.1`) ve portu girip **Bağlan**'a basın.
4. Mesajı yazıp **Enter** veya **Gönder** ile gönderin.
5. Özel mesaj için sağdaki listede bir kullanıcıya çift tıklayın (veya sol alttaki listeden alıcı seçin).
6. **Bağlantıyı Kes** ile sunucudan ayrılabilir, **Geçmişi Kaydet** ile sohbeti `.txt` dosyasına kaydedebilirsiniz.

Farklı bilgisayarlardan bağlanmak için istemcide sunucu bilgisayarın yerel IP adresi yazılmalıdır (Windows Güvenlik Duvarı izni gerekebilir).

## Özellikler

- Kullanıcı adı ile bağlanma (boş veya geçersiz ad kabul edilmez, aynı ad ikinci kez kullanılamaz)
- Gönderilen ve alınan mesajların zaman bilgisiyle (`[SS:dd:ss]`) renkli gösterimi
- Bağlan, Mesaj Gönder ve Bağlantıyı Kes işlevleri
- Sunucuda bağlı istemcilerin listesi: kullanıcı adı, IP:Port, bağlanma saati
- Renkli bağlantı durumu göstergesi (Bağlı / Bağlı değil / Bağlanıyor, Çalışıyor / Durduruldu)
- Bağlantı hatalarında uygulama kapanmadan anlaşılır uyarı (sunucu kapalı, port kullanımda, zaman aşımı, bağlantı koptu)
- **İsteğe bağlı geliştirmeler:**
  - Birden fazla istemcinin aynı odada sohbet etmesi
  - Özel mesaj (yalnızca alıcı görür; sunucu kaydında içerik gizlenir)
  - Mesaj geçmişinin ve sunucu kaydının `.txt` dosyasına kaydedilmesi
- Sunucudan tüm istemcilere duyuru gönderme
- Katılma / ayrılma bildirimleri ve çevrimiçi kullanıcı listesi

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Form1.cs` | Başlangıç penceresi: sunucu ve istemci pencerelerini açar |
| `FrmSunucu.cs` | Sunucu arayüzü: başlat/durdur, bağlı istemciler, kayıt, duyuru |
| `FrmIstemci.cs` | İstemci arayüzü: bağlan, mesaj gönder, özel mesaj, kullanıcı listesi |
| `ChatSunucu.cs` | `TcpListener` ile bağlantıları kabul eder, mesajları dağıtır |
| `BagliIstemci.cs` | Sunucuya bağlı tek bir istemciyi temsil eder |
| `ChatIstemci.cs` | `TcpClient` ile sunucuya bağlanır, mesaj gönderir/alır |
| `Mesaj.cs` | Mesaj sınıfı ve `MesajTipi` enum'u (JSON'a çevirme) |
| `MesajGecmisi.cs` | Geçmişi `.txt` dosyasına kaydeder |
| `Tema.cs` | Ortak renkler, buton ve yazı stilleri |

## Ekran Görüntüleri

### Sunucu penceresi
Sunucu 5000 portunda çalışıyor; bağlı istemciler ve gelen mesajlar zaman bilgisiyle listeleniyor.

![Sunucu](screenshots/sunucu.png)

### İstemci penceresi
İstemci kullanıcı adıyla bağlı; mesajlar, sistem bildirimleri ve çevrimiçi kullanıcılar görünüyor.

![İstemci](screenshots/istemci.png)

## Bilinen Sınırlamalar

- Mesajlar şifrelenmeden gönderilir (yalnızca yerel ağ / ders amaçlıdır).
- Tek bir sohbet odası vardır; birden fazla oda desteklenmez.
- Sunucu kapanınca mesaj geçmişi saklanmaz (istenirse **Kaydet** ile dosyaya alınabilir).
- Başlangıç penceresi kapatılınca açık olan tüm sunucu ve istemci pencereleri de kapanır.

## Geliştirici

Ayşe Eslem Çekici — 250541026