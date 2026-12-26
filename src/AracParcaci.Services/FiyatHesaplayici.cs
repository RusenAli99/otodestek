using AracParcaci.Entities;
using AracParcaci.Interfaces;

namespace AracParcaci.Services;

public class FiyatHesaplayici : IFiyatHesaplayici
{
    public FiyatSonucu Hesapla(Parca parca, int miktar, decimal ekstraIskonto, bool alisFiyatiKullan)
    {
        try
        {
            if (parca is null)
                throw new DomainException("Parça seçilmedi.");
            if (miktar <= 0)
                throw new DomainException("Miktar sıfırdan büyük olmalı.");

            decimal birim;
            decimal iskonto;
            if (alisFiyatiKullan)
            {
                birim = parca.AlisFiyati;
                iskonto = 0;
            }
            else
            {
                birim = parca.SatisFiyati > 0 ? parca.SatisFiyati : parca.SatisFiyatiHesapla();
                iskonto = parca.IskontoOraniHesapla(ekstraIskonto);
            }

            var brut = birim * miktar;
            var iskontoTutari = Math.Round(brut * iskonto / 100m, 2, MidpointRounding.AwayFromZero);
            var net = brut - iskontoTutari;
            var kdvTutari = Math.Round(net * parca.KdvOrani / 100m, 2, MidpointRounding.AwayFromZero);

            return new FiyatSonucu
            {
                BirimFiyat = birim,
                IskontoOrani = iskonto,
                KdvOrani = parca.KdvOrani,
                NetTutar = Math.Round(net, 2, MidpointRounding.AwayFromZero),
                KdvTutari = kdvTutari,
                GenelToplam = Math.Round(net + kdvTutari, 2, MidpointRounding.AwayFromZero),
                GarantiAy = parca.GarantiAy
            };
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DomainException("Fiyat hesaplanamadı.", ex);
        }
    }
}
