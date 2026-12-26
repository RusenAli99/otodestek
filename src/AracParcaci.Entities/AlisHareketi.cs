namespace AracParcaci.Entities;

public class AlisHareketi : StokHareketi
{
    public override string IslemTipiAdi => "Alış";

    public override int StokEtkisi(int miktar)
    {
        if (miktar <= 0)
            throw new DomainException("Alış miktarı sıfırdan büyük olmalı.");

        return miktar;
    }
}
