namespace AracParcaci.Interfaces;

public interface ICariServisi
{
    List<CariListeSatiri> Listele(string? cariTipi);
    CariDetay? DetayGetir(int id);
    void Kaydet(CariKayitIstegi istek);
    void Sil(int id);
    List<HareketListeSatiri> SonHareketler(int adet);
}
