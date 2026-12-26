namespace AracParcaci.Entities;

public class OrijinalParca : Parca
{
    private string _ureticiMarka = string.Empty;

    public string UreticiMarka
    {
        get => _ureticiMarka;
        set => _ureticiMarka = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
    }

    public override string ParcaTipiAdi => "Orijinal";
    public override decimal KdvOrani => 20m;
    public override decimal KarMarjiOrani => 0.32m;
    public override decimal AzamiIskontoOrani => 5m;
    public override int GarantiAy => 24;

    public override decimal IskontoOraniHesapla(decimal talepEdilen)
    {
        var talep = base.IskontoOraniHesapla(talepEdilen);
        return Math.Min(talep, 5m);
    }
}
