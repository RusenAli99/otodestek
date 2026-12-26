namespace AracParcaci.Entities;

public class DomainException : Exception
{
    public DomainException(string mesaj) : base(mesaj)
    {
    }

    public DomainException(string mesaj, Exception icHata) : base(mesaj, icHata)
    {
    }
}
