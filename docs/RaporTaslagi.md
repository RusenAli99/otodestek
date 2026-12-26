# OtoDestek — Yazılı Rapor Taslağı

Kapak bilgilerini, ekran görüntülerini ve kendi cümlelerinizi ekleyin. Kod üretiminde yapay zeka aracından yararlanıldıysa bunu “Sonuç” bölümünde kısaca yazın; föy bunu istiyor.

## 1. Kapak

- Ad soyad: [Ad Soyad]
- Numara: [Öğrenci numarası]
- Ders: Nesne Tabanlı Programlama
- Proje: OtoDestek

## 2. Özet ve amaç

Uygulama, bir oto yedek parça dükkânının parça kartlarını, araç uyumunu, alış/satış/iade hareketlerini ve cari bakiyesini tek masaüstü programda toplar. Amaç, derste görülen sınıf, kapsülleme, kalıtım, çok biçimlilik, arayüz, generic koleksiyon ve istisna yönetimini çalışan bir programda göstermektir.

## 3. Kullanılan teknolojiler

- Visual Studio, C#, .NET 8, Windows Forms
- DevExpress WinForms (grid, layout, lookup, metin kutuları, ileti kutusu, Excel ve PDF aktarımı)
- SQL Server LocalDB ve Entity Framework Core
- Yapay zeka: OpenAI uyumlu HTTP API; anahtar veya bağlantı yoksa veritabanına dayalı kural motoru

Access kullanılmadı. Bağlantı dizesi ve API anahtarı kodun içine yazılmadı; `appsettings.Local.json` veya ortam değişkeninden okunur. Bu dosya `.gitignore` ile repodan çıkar.

## 4. Veritabanı tasarımı

| Tablo | İçerik | İlişki |
| --- | --- | --- |
| Markalar | Volkswagen, Renault, Fiat… | 1-N AracModelleri |
| AracModelleri | Model, kasa, motor, yıl aralığı | N-1 Markalar |
| Parcalar | Ortak parça alanları ve tür (orijinal, muadil, sarf) | 1-N ParcaAracUyumu |
| ParcaAracUyumu | Parça–araç eşlemesi | N-1 Parcalar, N-1 AracModelleri |
| Cariler | Müşteri, usta/servis, tedarikçi | 1-N Islemler |
| Islemler | Alış, satış, iade başlığı | 1-N IslemKalemleri |
| IslemKalemleri | Parça, miktar, fiyat, iskonto, KDV | N-1 Parcalar |
| AiKayitlari | Sorgu, yanıt, mod | Bağımsız kayıt |

Parça, cari ve işlem türleri ayrı tablolara bölünmeden, ayırıcı sütunla aynı tabloda tutulur. Böylece ortak alanlar tekrar etmez; türe özel alanlar yalnız ilgili sınıfta dolar.

## 5. Sınıf yapısı ve OOP

```mermaid
classDiagram
    class Parca {
        <<abstract>>
        +IskontoOraniHesapla()
        +SatisFiyatiHesapla()
    }
    Parca <|-- OrijinalParca
    Parca <|-- MuadilParca
    Parca <|-- SarfMalzeme
    class Cari {
        <<abstract>>
        +HareketBakiyesiniUygula()
    }
    Cari <|-- Musteri
    Cari <|-- UstaServis
    Cari <|-- Tedarikci
    class StokHareketi {
        <<abstract>>
        +StokEtkisi()
    }
    StokHareketi <|-- AlisHareketi
    StokHareketi <|-- SatisHareketi
    StokHareketi <|-- IadeHareketi
    class IFiyatHesaplayici
    class IStokServisi
    class IYapayZekaAsistani
    IFiyatHesaplayici <|.. FiyatHesaplayici
    IStokServisi <|.. StokServisi
    IYapayZekaAsistani <|.. YapayZekaAsistani
```

- Kapsülleme: negatif fiyat ve stok, boş zorunlu alan ve geçersiz e-posta özelliklerde reddedilir. Bakiye dışarıdan doğrudan yazılmaz.
- Çok biçimlilik: orijinal parçada iskonto en fazla %5 ve garanti 24 aydır; muadilde tavan %15 ve garanti 12 ay; sarfta tavan %10 ve garanti 6 aydır. Alış stoğu artırır, satış azaltır. Müşteri satışı bakiyeyi artırır, tedarikçiye iade bakiyeyi azaltır.
- Arayüzler iş katmanını ekrandan ayırır.
- `List<T>` ve `Dictionary<TKey,TValue>` arama, stok kontrolü ve kritik stok gruplamasında kullanılır.
- Hatalar `try/catch` ile yakalanır; kullanıcıya `XtraMessageBox` üzerinden Türkçe mesaj gider. Yetersiz stokta kayıt yapılmaz.

## 6. Ekranlar

Buraya çalışan programdan alınmış görüntüler konacak.

1. Gösterge paneli ve kırmızı kritik stok satırları
2. Parça kataloğu, filtre ve araç uyumu
3. Satış kalemleri ve yetersiz stok uyarısı
4. Yapay zeka araması ve `AiKayitlari` listesi
5. Excel veya PDF çıktısı

## 7. Karşılaşılan zorluklar

- DevExpress deneme lisansı derlemede DX1000/DX1001 uyarısı verebiliyor. Lisans dosyası kullanıcı klasörüne konmadan filigran çıkabiliyor.
- Parça türleri aynı tabloda durduğu için türe özel sütunlar boş kalabiliyor; kayıt sırasında yalnız ilgili sınıfın alanları dolduruluyor.
- Yapay zeka servisi her bilgisayarda açık olmadığı için yanıt üretimi veritabanı kurallarına düşüyor. Demo bu modda da çalışıyor.

## 8. Sonuç ve kaynaklar

Uygulama CRUD, ilişkili tablolar, DevExpress arayüz, doğrulama ve üç yapay zeka senaryosunu karşılar.

- GitHub: [depo bağlantısı]
- DevExpress: https://www.devexpress.com/products/try
- Entity Framework Core: https://learn.microsoft.com/ef/core
- Kod desteği: [kullanıldıysa aracın adı ve ne için kullanıldığı]
