namespace AracParcaci.Interfaces;

public sealed class FiyatSonucu
{
    public decimal BirimFiyat { get; init; }
    public decimal IskontoOrani { get; init; }
    public decimal KdvOrani { get; init; }
    public decimal NetTutar { get; init; }
    public decimal KdvTutari { get; init; }
    public decimal GenelToplam { get; init; }
    public int GarantiAy { get; init; }
}

public sealed class AiSonuc
{
    public bool Basarili { get; init; }
    public string Mod { get; init; } = string.Empty;
    public string Yanit { get; init; } = string.Empty;
    public string? Uyari { get; init; }
}

public sealed class ParcaFiltre
{
    public int? MarkaId { get; init; }
    public int? AracModelId { get; init; }
    public string? MotorKodu { get; init; }
    public string? Arama { get; init; }
}

public sealed class ParcaKayitIstegi
{
    public int Id { get; init; }
    public string ParcaTipi { get; init; } = "Orijinal";
    public string ParcaKodu { get; init; } = string.Empty;
    public string? OemNo { get; init; }
    public string? Barkod { get; init; }
    public string Ad { get; init; } = string.Empty;
    public string? RafKonumu { get; init; }
    public decimal AlisFiyati { get; init; }
    public decimal SatisFiyati { get; init; }
    public int StokAdedi { get; init; }
    public int KritikStokSiniri { get; init; }
    public string? UreticiMarka { get; init; }
    public string? MuadilMarka { get; init; }
    public string? KaliteSinifi { get; init; }
    public string? Birim { get; init; }
    public int? RafOmruAy { get; init; }
}

public sealed class ParcaListeSatiri
{
    public string ParcaKodu { get; set; } = string.Empty;
    public string ParcaTipi { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string? OemNo { get; set; }
    public string? RafKonumu { get; set; }
    public decimal AlisFiyati { get; set; }
    public decimal SatisFiyati { get; set; }
    public int StokAdedi { get; set; }
    public int KritikStokSiniri { get; set; }
    public int GarantiAy { get; set; }
    public string EkBilgi { get; set; } = string.Empty;
    public int UyumSayisi { get; set; }
    public int Id { get; set; }
    public bool Kritik { get; set; }
    public decimal KdvOrani { get; set; }
    public string? Barkod { get; set; }
}

public sealed class ParcaDetay
{
    public int Id { get; init; }
    public string ParcaTipi { get; init; } = string.Empty;
    public string ParcaKodu { get; init; } = string.Empty;
    public string? OemNo { get; init; }
    public string? Barkod { get; init; }
    public string Ad { get; init; } = string.Empty;
    public string? RafKonumu { get; init; }
    public decimal AlisFiyati { get; init; }
    public decimal SatisFiyati { get; init; }
    public int StokAdedi { get; init; }
    public int KritikStokSiniri { get; init; }
    public string? UreticiMarka { get; init; }
    public string? MuadilMarka { get; init; }
    public string? KaliteSinifi { get; init; }
    public string? Birim { get; init; }
    public int? RafOmruAy { get; init; }
    public int GarantiAy { get; init; }
    public decimal KdvOrani { get; init; }
    public decimal AzamiIskonto { get; init; }
}

public sealed class UyumSatiri
{
    public int Id { get; set; }
    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string KasaTipi { get; set; } = string.Empty;
    public string MotorKodu { get; set; } = string.Empty;
    public int YilBaslangic { get; set; }
    public int YilBitis { get; set; }
    public string? Not { get; set; }
}

public sealed class MarkaSecim
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
}

public sealed class ModelSecim
{
    public int Id { get; set; }
    public int MarkaId { get; set; }
    public string MarkaAd { get; set; } = string.Empty;
    public string ModelAdi { get; set; } = string.Empty;
    public string KasaTipi { get; set; } = string.Empty;
    public string Gorunen { get; set; } = string.Empty;
    public string MotorKodu { get; set; } = string.Empty;
    public int YilBaslangic { get; set; }
    public int YilBitis { get; set; }
}

public sealed class CariKayitIstegi
{
    public int Id { get; init; }
    public string CariTipi { get; init; } = "Musteri";
    public string Unvan { get; init; } = string.Empty;
    public string? Telefon { get; init; }
    public string? Eposta { get; init; }
    public string? Adres { get; init; }
    public string? TcVergiNo { get; init; }
    public string? MusteriSinifi { get; init; }
    public string? YetkiliKisi { get; init; }
    public string? Uzmanlik { get; init; }
    public string? VergiDairesi { get; init; }
    public int VadeGunu { get; init; }
}

public sealed class CariDetay
{
    public int Id { get; init; }
    public string CariTipi { get; init; } = "Musteri";
    public string Kod { get; init; } = string.Empty;
    public string Unvan { get; init; } = string.Empty;
    public string? Telefon { get; init; }
    public string? Eposta { get; init; }
    public string? Adres { get; init; }
    public string? TcVergiNo { get; init; }
    public string? MusteriSinifi { get; init; }
    public string? YetkiliKisi { get; init; }
    public string? Uzmanlik { get; init; }
    public string? VergiDairesi { get; init; }
    public int VadeGunu { get; init; }
}

public sealed class CariListeSatiri
{
    public string Kod { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public decimal Bakiye { get; set; }
    public string? EkBilgi { get; set; }
    public int Id { get; set; }
}

public sealed class HareketKalemIstegi
{
    public int ParcaId { get; init; }
    public int Miktar { get; init; }
    public decimal EkstraIskonto { get; init; }
}

public sealed class HareketIstegi
{
    public string IslemTipi { get; init; } = string.Empty;
    public bool TedarikciyeIade { get; init; }
    public int CariId { get; init; }
    public DateTime Tarih { get; init; }
    public string? Aciklama { get; init; }
    public List<HareketKalemIstegi> Kalemler { get; init; } = new();
}

public sealed class HareketListeSatiri
{
    public string IslemNo { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public string IslemTipi { get; set; } = string.Empty;
    public string CariUnvan { get; set; } = string.Empty;
    public string CariTipi { get; set; } = string.Empty;
    public decimal GenelToplam { get; set; }
    public int KalemSayisi { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class DashboardOzet
{
    public int ParcaCesidi { get; set; }
    public int KritikStokSayisi { get; set; }
    public int ToplamStokAdedi { get; set; }
    public decimal StokMaliyetTutari { get; set; }
    public decimal StokSatisTutari { get; set; }
    public int CariSayisi { get; set; }
    public decimal MusteriAlacak { get; set; }
    public decimal TedarikciBorc { get; set; }
    public int BugunkuIslem { get; set; }
    public List<ParcaListeSatiri> KritikParcalar { get; set; } = new();
}

public sealed class TeklifKalemi
{
    public int ParcaId { get; init; }
    public int Miktar { get; init; } = 1;
}

public sealed class AiKayitSatiri
{
    public DateTime Tarih { get; set; }
    public string SorguTipi { get; set; } = string.Empty;
    public string Mod { get; set; } = string.Empty;
    public string Soru { get; set; } = string.Empty;
    public bool Basarili { get; set; }
}
