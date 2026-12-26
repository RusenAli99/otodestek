namespace AracParcaci.Interfaces;

public interface IStokServisi
{
    void HareketiKaydet(HareketIstegi istek);
    List<ParcaListeSatiri> KritikStoklariGetir();
}
