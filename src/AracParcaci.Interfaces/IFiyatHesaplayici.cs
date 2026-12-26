using AracParcaci.Entities;

namespace AracParcaci.Interfaces;

public interface IFiyatHesaplayici
{
    FiyatSonucu Hesapla(Parca parca, int miktar, decimal ekstraIskonto, bool alisFiyatiKullan);
}
