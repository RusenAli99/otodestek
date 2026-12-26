namespace AracParcaci.Interfaces;

public interface IParcaServisi
{
    List<ParcaListeSatiri> Listele(ParcaFiltre filtre);
    ParcaDetay? DetayGetir(int id);
    void Kaydet(ParcaKayitIstegi istek);
    void Sil(int id);
    void UyumEkle(int parcaId, int aracModelId, string? not);
    void UyumSil(int uyumId);
    List<UyumSatiri> UyumlariGetir(int parcaId);
    List<MarkaSecim> MarkalariGetir();
    List<ModelSecim> ModelleriGetir(int? markaId);
    FiyatSonucu FiyatOnizle(int parcaId, int miktar, decimal ekstraIskonto, bool alisIslemi);
}
