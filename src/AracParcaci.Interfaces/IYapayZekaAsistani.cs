namespace AracParcaci.Interfaces;

public interface IYapayZekaAsistani
{
    Task<AiSonuc> ParcaAraAsync(string dogalDil, CancellationToken iptal = default);
    Task<AiSonuc> TeklifMetniOlusturAsync(IReadOnlyList<TeklifKalemi> kalemler, int? cariId, CancellationToken iptal = default);
    Task<AiSonuc> KritikStokYorumuAsync(CancellationToken iptal = default);
    List<AiKayitSatiri> SonKayitlariGetir(int adet = 30);
}
