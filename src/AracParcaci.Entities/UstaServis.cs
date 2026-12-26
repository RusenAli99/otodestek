namespace AracParcaci.Entities;

public class UstaServis : Cari
{
    public string? YetkiliKisi { get; set; }
    public string? Uzmanlik { get; set; }

    public override string CariTipiAdi => "Usta / Servis";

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
                throw new DomainException("Usta/servis kartına yalnızca satış veya müşteri iadesi işlenebilir.");
        }
    }
}
