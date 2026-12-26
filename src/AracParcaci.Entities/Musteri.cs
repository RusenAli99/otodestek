namespace AracParcaci.Entities;

public class Musteri : Cari
{
    public string? TcVergiNo { get; set; }
    public string? MusteriSinifi { get; set; }

    public override string CariTipiAdi => "Müşteri";

    public override void HareketBakiyesiniUygula(StokHareketi hareket)
    {
        switch (hareket)
        {
            case SatisHareketi:
                BakiyeyeEkle(hareket.GenelToplam);
                break;
            case IadeHareketi iade when !iade.TedarikciyeIade:
                BakiyeyeEkle(-hareket.GenelToplam);
                break;
            default:
                throw new DomainException("Müşteri kartına yalnızca satış veya müşteri iadesi işlenebilir.");
        }
    }
}
