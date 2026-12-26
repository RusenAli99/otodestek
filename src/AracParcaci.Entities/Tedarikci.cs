namespace AracParcaci.Entities;

public class Tedarikci : Cari
{
    public string? VergiDairesi { get; set; }

    private int _vadeGunu;

    public int VadeGunu
    {
        get => _vadeGunu;
        set => _vadeGunu = VarlikDogrulama.NegatifOlamaz(value, "Vade günü");
    }

    public override string CariTipiAdi => "Tedarikçi";

    public override void HareketBakiyesiniUygula(StokHareketi hareket)
    {
        switch (hareket)
        {
            case AlisHareketi:
                BakiyeyeEkle(hareket.GenelToplam);
                break;
            case IadeHareketi iade when iade.TedarikciyeIade:
                BakiyeyeEkle(-hareket.GenelToplam);
                break;
            default:
                throw new DomainException("Tedarikçi kartına yalnızca alış veya tedarikçiye iade işlenebilir.");
        }
    }
}
