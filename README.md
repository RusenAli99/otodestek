# OtoDestek

Nesne Tabanlı Programlama dönem projesi. Oto yedek parça dükkânı için stok, araç uyumu, cari hareket ve yapay zeka destekli teklif uygulaması.

## Teknolojiler

- Visual Studio, C#, .NET 8, Windows Forms
- DevExpress WinForms (GridControl, LayoutControl, LookUpEdit, TextEdit, SpinEdit, XtraMessageBox, Excel/PDF aktarım)
- SQL Server LocalDB
- Entity Framework Core
- Yerel yapay zeka: Ollama (`llama3`). Ollama kapalıysa kural tabanlı yedek mod; isteğe bağlı OpenAI uyumlu bulut API'si

Microsoft Access kullanılmaz.

## Katmanlar

| Proje | Görev |
| --- | --- |
| `AracParcaci.Entities` | Soyut sınıflar, kalıtım, kapsülleme ve doğrulama |
| `AracParcaci.Interfaces` | `IFiyatHesaplayici`, `IStokServisi`, `IYapayZekaAsistani` ve diğer sözleşmeler |
| `AracParcaci.Data` | EF Core bağlamı, tablolar, örnek veri |
| `AracParcaci.Services` | Parça, cari, stok ve fiyat iş kuralları |
| `AracParcaci.AI` | Doğal dil arama, teklif metni, kritik stok yorumu |
| `AracParcaci.UI` | DevExpress ekranları |

## Kurulum

1. .NET 8 SDK ve SQL Server LocalDB kurulu olmalı.
2. DevExpress deneme sürümünü kurun veya NuGet üzerinden `DevExpress.Win` paketinin yüklenebildiğinden emin olun. Deneme lisansı için [devexpress.com/products/try](https://www.devexpress.com/products/try) adresini kullanın. Lisans dosyası `%AppData%\DevExpress\DevExpress_License.txt` konumuna konmazsa derleme uyarı verir ve arayüzde deneme filigranı çıkabilir.
3. `otodestek.sln` dosyasını Visual Studio'da açın. Başlangıç projesi `AracParcaci.UI` olsun.
4. `src/AracParcaci.UI/appsettings.Local.json` dosyasını oluşturun. Bu dosya `.gitignore` içindedir ve repoya konmaz:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=AracParcaciDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Ai": {
    "ApiKey": "",
    "Endpoint": "http://127.0.0.1:11434",
    "Model": "llama3:latest",
    "Saglayici": "Ollama"
  }
}
```

Windows kimlik doğrulamalı bu LocalDB cümlesinde parola yoktur. Başka bir sunucu veya parola kullanılacaksa değeri koda yazmayın; `ARACPARCACI_CONNECTION` ortam değişkenine koyun.

5. Uygulamayı çalıştırın. Veritabanı ve örnek marka, model, parça, uyum ve cari kayıtları ilk açılışta oluşur.

## Yapay zeka ayarı

Uygulama önce bu bilgisayardaki Ollama'ya bağlanır. Ollama çalışıyor ve model yüklüyse yanıt yerel modelden gelir; API anahtarı gerekmez.

1. Ollama'yı kurun ve çalıştırın.
2. Modeli indirin: `ollama pull llama3`
3. Uygulamayı açın. Yapay zeka ekranında mod `Ollama` görünür.

Ollama kapalıysa veya model yoksa uygulama çökmez; veritabanındaki kayıtlara göre kural tabanlı yanıt üretir. Bulut servisi kullanılacaksa `Ai:Saglayici` değerini boş bırakıp şunları verin:

- `ARACPARCACI_AI_API_KEY`
- `ARACPARCACI_AI_ENDPOINT` (örnek: `https://api.openai.com/v1`)
- `ARACPARCACI_AI_MODEL` (boşsa `gpt-4o-mini`)

Yerel model için ortam değişkenleri: `ARACPARCACI_AI_PROVIDER=Ollama`, `ARACPARCACI_AI_ENDPOINT=http://127.0.0.1:11434`, `ARACPARCACI_AI_MODEL=llama3:latest`. `llama3.2` de kullanılabilir.

Servis cevap vermezse yine kural tabanlı metne dönülür. Sorgu ve yanıt `AiKayitlari` tablosuna yazılır.

## Ekranlar

1. **Gösterge paneli:** parça çeşidi, stok, kritik adet, maliyet ve cari özeti. Kritik satırlar GridView `RowStyle` ile kırmızı çizilir.
2. **Parça kataloğu:** ekle, güncelle, sil, marka/model/motor filtresi ve araç uyumu. **Marka / model** ile marka ve model eklenir, adı düzeltilir veya silinir. Modeli olan marka silinmez; model silinince o modele bağlı parça uyumları da kalkar.
3. **Alış / satış / iade:** cari seçimi, kalem, yetersiz stok uyarısı, stok ve bakiye güncellemesi. Cariler sekmesinden cari eklenir, düzenlenir ve hareketi yoksa silinir.
4. **Yapay zeka:** doğal dille parça arama, teklif metni, kritik stok yorumu.
5. **Araçtan seç:** marka ve modele göre değişen iskelet üzerinden parça seçimi.
6. Sol menüdeki **Excel** ve **PDF** düğmeleri açık ekranın tablosunu dışa aktarır.

## Demo akışı

- Gösterge panelinde kırmızı satırları gösterin. Clio/Megane triger setinin stoğu sıfırdır.
- Katalogda Volkswagen ve Golf 7 süzün.
- Satışta Ahmet Yılmaz'a yağ filtresi ekleyin, iskontoyu %20 yazın. Orijinal parçada uygulanan iskonto %5'te kalır; muadilde %15'e, sarfta %10'a kadar çıkar.
- Stoğu olmayan triger setini satmayı deneyin; işlem kaydedilmez.
- Yapay zeka kutusuna `2016 Golf 7 1.6 TDI fren balatası` yazın.

## OOP karşılığı

- Kapsülleme: fiyat, stok ve zorunlu metinler özelliklerin içinde doğrulanır; negatif değer kabul edilmez.
- Soyut sınıf ve kalıtım: `Parca`, `Cari`, `StokHareketi`.
- Çok biçimlilik: `OrijinalParca`, `MuadilParca` ve `SarfMalzeme` KDV, iskonto tavanı, kâr marjı ve garantiyi `override` eder. Alış, satış ve iade stok işaretini; müşteri, usta ve tedarikçi bakiyeyi kendisi uygular.
- Arayüzler: fiyat, stok ve yapay zeka sözleşmeleri.
- Generic koleksiyonlar: `List<T>`, `Dictionary<TKey,TValue>` ve `Calistir<T>`.
- `try/catch`: servisler ve ekranlar `DomainException` ile kullanıcıya Türkçe mesaj gösterir.

## Tablolar

`Markalar`, `AracModelleri`, `Parcalar`, `ParcaAracUyumu`, `Cariler`, `Islemler`, `IslemKalemleri`, `AiKayitlari`.

Parça, cari ve işlem türleri tek tabloda ayırıcı alanla tutulur. Parça ile araç modeli `ParcaAracUyumu` üzerinden çoğa çok bağlanır.

## GitHub

API anahtarı, parola ve `appsettings.Local.json` repoya eklenmemelidir. Commit'leri çalışmanın ilerlediği günlerde, yaptığınız değişikliği anlatan mesajlarla atın. Yazılı raporda, kod için yapay zeka aracından yararlandıysanız bunu kısaca belirtin.
