namespace AracParcaci.Entities;

public abstract class Cari
{
    public int Id { get; set; }

    private string _kod = string.Empty;
    private string _unvan = string.Empty;
    private string? _telefon;
    private string? _eposta;
    private string? _adres;

    public string Kod
    {
        get => _kod;
        set => _kod = VarlikDogrulama.ZorunluMetin(value, "Cari kodu", 20);
    }

    public string Unvan
    {
        get => _unvan;
        set => _unvan = VarlikDogrulama.ZorunluMetin(value, "Ünvan", 160);
    }

    public string? Telefon
    {
        get => _telefon;
        set => _telefon = VarlikDogrulama.IstegeBagliMetin(value, "Telefon", 30);
    }

    public string? Eposta
    {
        get => _eposta;
        set
        {
            var temiz = VarlikDogrulama.IstegeBagliMetin(value, "E-posta", 120);
            if (temiz != null && !temiz.Contains('@'))
                throw new DomainException("E-posta adresi geçerli görünmüyor.");
            _eposta = temiz;
        }
    }

    public string? Adres
    {
        get => _adres;
        set => _adres = VarlikDogrulama.IstegeBagliMetin(value, "Adres", 250);
    }

    public decimal Bakiye { get; private set; }

    public List<StokHareketi> Islemler { get; set; } = new();

    public abstract string CariTipiAdi { get; }

    public abstract void HareketBakiyesiniUygula(StokHareketi hareket);

    public void BakiyeyeEkle(decimal tutar) => Bakiye += tutar;
}
