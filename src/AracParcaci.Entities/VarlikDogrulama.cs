namespace AracParcaci.Entities;

public static class VarlikDogrulama
{
    public static string ZorunluMetin(string? deger, string alan, int enFazla)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new DomainException($"{alan} boş bırakılamaz.");

        var temiz = deger.Trim();
        if (temiz.Length > enFazla)
            throw new DomainException($"{alan} en fazla {enFazla} karakter olabilir.");

        return temiz;
    }

    public static string? IstegeBagliMetin(string? deger, string alan, int enFazla)
    {
        if (string.IsNullOrWhiteSpace(deger))
            return null;

        var temiz = deger.Trim();
        if (temiz.Length > enFazla)
            throw new DomainException($"{alan} en fazla {enFazla} karakter olabilir.");

        return temiz;
    }

    public static decimal NegatifOlamaz(decimal deger, string alan)
    {
        if (deger < 0)
            throw new DomainException($"{alan} negatif olamaz.");

        return deger;
    }

    public static int NegatifOlamaz(int deger, string alan)
    {
        if (deger < 0)
            throw new DomainException($"{alan} negatif olamaz.");

        return deger;
    }
}
