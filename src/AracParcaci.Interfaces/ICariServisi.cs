namespace AracParcaci.Interfaces;

public interface ICariServisi
{
    List<CariListeSatiri> Listele(string? cariTipi);
    void Kaydet(CariKayitIstegi istek);
    List<HareketListeSatiri> SonHareketler(int adet);
}
