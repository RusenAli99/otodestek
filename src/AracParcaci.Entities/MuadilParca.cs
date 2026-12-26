namespace AracParcaci.Entities;

public class MuadilParca : Parca
{
    private string _muadilMarka = string.Empty;
    private string _kaliteSinifi = "A";

    public string MuadilMarka
    {
        get => _muadilMarka;
        set => _muadilMarka = string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
    }

    public string KaliteSinifi
    {
        get => _kaliteSinifi;
        set
        {
            var sinif = string.IsNullOrWhiteSpace(value) ? "A" : value.Trim().ToUpperInvariant();
            if (sinif is not ("A" or "B" or "C"))
                throw new DomainException("Muadil kalite sınıfı A, B veya C olmalıdır.");
            _kaliteSinifi = sinif;
        }
    }

    public override string ParcaTipiAdi => "Muadil";
    public override decimal KdvOrani => 20m;
    public override decimal KarMarjiOrani => 0.42m;
    public override decimal AzamiIskontoOrani => 15m;
    public override int GarantiAy => 12;

    public override decimal IskontoOraniHesapla(decimal talepEdilen)
    {
        var talep = VarlikDogrulama.NegatifOlamaz(talepEdilen, "İskonto oranı");
        if (talep > 100)
            throw new DomainException("İskonto oranı 100'den büyük olamaz.");

        return Math.Min(talep, 15m);
    }
}
