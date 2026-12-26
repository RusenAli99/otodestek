namespace AracParcaci.Entities;

public class SarfMalzeme : Parca
{
    private string _birim = "Adet";
    private int _rafOmruAy = 12;

    public string Birim
    {
        get => _birim;
        set => _birim = VarlikDogrulama.ZorunluMetin(string.IsNullOrWhiteSpace(value) ? "Adet" : value, "Birim", 20);
    }

    public int RafOmruAy
    {
        get => _rafOmruAy;
        set
        {
            if (value <= 0)
                throw new DomainException("Raf ömrü en az 1 ay olmalıdır.");
            _rafOmruAy = value;
        }
    }

    public override string ParcaTipiAdi => "Sarf";
    public override decimal KdvOrani => 20m;
    public override decimal KarMarjiOrani => 0.22m;
    public override decimal AzamiIskontoOrani => 10m;
    public override int GarantiAy => 6;

    public override decimal IskontoOraniHesapla(decimal talepEdilen)
    {
        var talep = VarlikDogrulama.NegatifOlamaz(talepEdilen, "İskonto oranı");
        if (talep > 100)
            throw new DomainException("İskonto oranı 100'den büyük olamaz.");

        return Math.Min(talep, 10m);
    }
}
