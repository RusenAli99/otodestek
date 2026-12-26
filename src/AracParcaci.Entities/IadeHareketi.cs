namespace AracParcaci.Entities;

public class IadeHareketi : StokHareketi
{
    public bool TedarikciyeIade { get; set; }

    public override string IslemTipiAdi => TedarikciyeIade ? "Tedarikçiye İade" : "Müşteri İadesi";

    public override int StokEtkisi(int miktar)
    {
        if (miktar <= 0)
            throw new DomainException("İade miktarı sıfırdan büyük olmalı.");

        return TedarikciyeIade ? -miktar : miktar;
    }
}
