namespace AracParcaci.Entities;

public class SatisHareketi : StokHareketi
{
    public override string IslemTipiAdi => "Satış";

    public override int StokEtkisi(int miktar)
    {
        if (miktar <= 0)
            throw new DomainException("Satış miktarı sıfırdan büyük olmalı.");

        return -miktar;
    }
}
