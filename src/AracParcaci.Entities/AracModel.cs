namespace AracParcaci.Entities;

public class AracModel
{
    public int Id { get; set; }
    public int MarkaId { get; set; }
    public Marka? Marka { get; set; }

    private string _modelAdi = string.Empty;
    private string _kasaTipi = string.Empty;
    private string _motorKodu = string.Empty;

    public string ModelAdi
    {
        get => _modelAdi;
        set => _modelAdi = VarlikDogrulama.ZorunluMetin(value, "Model adı", 120);
    }

    public string KasaTipi
    {
        get => _kasaTipi;
        set => _kasaTipi = VarlikDogrulama.ZorunluMetin(value, "Kasa tipi", 40);
    }

    public string MotorKodu
    {
        get => _motorKodu;
        set => _motorKodu = VarlikDogrulama.ZorunluMetin(value, "Motor kodu", 40);
    }

    public int YilBaslangic { get; private set; }
    public int YilBitis { get; private set; }

    public List<ParcaAracUyumu> Uyumlar { get; set; } = new();

    public void YillariAyarla(int baslangic, int bitis)
    {
        if (baslangic < 1950 || bitis > 2100 || baslangic > bitis)
            throw new DomainException("Araç yıl aralığı geçersiz.");

        YilBaslangic = baslangic;
        YilBitis = bitis;
    }

    public string GorunenAd =>
        $"{Marka?.Ad} {ModelAdi} {MotorKodu} ({YilBaslangic}-{YilBitis})".Trim();
}
