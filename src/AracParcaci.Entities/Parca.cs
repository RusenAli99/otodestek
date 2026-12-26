using System.ComponentModel.DataAnnotations.Schema;

namespace AracParcaci.Entities;

public abstract class Parca
{
    public int Id { get; set; }

    private string _parcaKodu = string.Empty;
    private string _ad = string.Empty;
    private string? _oemNo;
    private string? _barkod;
    private string? _rafKonumu;
    private decimal _alisFiyati;
    private decimal _satisFiyati;
    private int _stokAdedi;
    private int _kritikStokSiniri;

    public string ParcaKodu
    {
        get => _parcaKodu;
        set => _parcaKodu = VarlikDogrulama.ZorunluMetin(value, "Parça kodu", 40);
    }

    public string? OemNo
    {
        get => _oemNo;
        set => _oemNo = VarlikDogrulama.IstegeBagliMetin(value, "OEM no", 40);
    }

    public string? Barkod
    {
        get => _barkod;
        set => _barkod = VarlikDogrulama.IstegeBagliMetin(value, "Barkod", 32);
    }

    public string Ad
    {
        get => _ad;
        set => _ad = VarlikDogrulama.ZorunluMetin(value, "Parça adı", 160);
    }

    public string? RafKonumu
    {
        get => _rafKonumu;
        set => _rafKonumu = VarlikDogrulama.IstegeBagliMetin(value, "Raf konumu", 40);
    }

    public decimal AlisFiyati
    {
        get => _alisFiyati;
        set => _alisFiyati = VarlikDogrulama.NegatifOlamaz(value, "Alış fiyatı");
    }

    public decimal SatisFiyati
    {
        get => _satisFiyati;
        set => _satisFiyati = VarlikDogrulama.NegatifOlamaz(value, "Satış fiyatı");
    }

    public int StokAdedi
    {
        get => _stokAdedi;
        set => _stokAdedi = VarlikDogrulama.NegatifOlamaz(value, "Stok adedi");
    }

    public int KritikStokSiniri
    {
        get => _kritikStokSiniri;
        set => _kritikStokSiniri = VarlikDogrulama.NegatifOlamaz(value, "Kritik stok sınırı");
    }

    public List<ParcaAracUyumu> Uyumlar { get; set; } = new();

    [NotMapped]
    public abstract string ParcaTipiAdi { get; }

    [NotMapped]
    public virtual decimal KdvOrani => 20m;

    [NotMapped]
    public virtual decimal KarMarjiOrani => 0.25m;

    [NotMapped]
    public virtual decimal AzamiIskontoOrani => 0m;

    [NotMapped]
    public virtual int GarantiAy => 0;

    [NotMapped]
    public bool KritikStoktaMi => StokAdedi <= KritikStokSiniri;

    public virtual decimal SatisFiyatiHesapla()
    {
        return Math.Round(AlisFiyati * (1 + KarMarjiOrani), 2, MidpointRounding.AwayFromZero);
    }

    public virtual decimal IskontoOraniHesapla(decimal talepEdilen)
    {
        var talep = VarlikDogrulama.NegatifOlamaz(talepEdilen, "İskonto oranı");
        if (talep > 100)
            throw new DomainException("İskonto oranı 100'den büyük olamaz.");

        return Math.Min(talep, AzamiIskontoOrani);
    }
}
