namespace AracParcaci.Entities;

public class IslemKalemi
{
    public int Id { get; set; }
    public int IslemId { get; set; }
    public StokHareketi? Islem { get; set; }
    public int ParcaId { get; set; }
    public Parca? Parca { get; set; }

    private int _miktar;
    private decimal _birimFiyat;
    private decimal _iskontoOrani;
    private decimal _kdvOrani;

    public int Miktar
    {
        get => _miktar;
        set
        {
            if (value <= 0)
                throw new DomainException("Kalem miktarı sıfırdan büyük olmalı.");
            _miktar = value;
        }
    }

    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set => _birimFiyat = VarlikDogrulama.NegatifOlamaz(value, "Birim fiyat");
    }

    public decimal IskontoOrani
    {
        get => _iskontoOrani;
        set
        {
            var oran = VarlikDogrulama.NegatifOlamaz(value, "İskonto oranı");
            if (oran > 100)
                throw new DomainException("İskonto oranı 100'den büyük olamaz.");
            _iskontoOrani = oran;
        }
    }

    public decimal KdvOrani
    {
        get => _kdvOrani;
        set => _kdvOrani = VarlikDogrulama.NegatifOlamaz(value, "KDV oranı");
    }

    public decimal SatirTutari { get; private set; }

    public void SatirTutariniHesapla()
    {
        var brut = BirimFiyat * Miktar;
        var net = brut * (1 - IskontoOrani / 100m);
        var kdv = net * KdvOrani / 100m;
        SatirTutari = Math.Round(net + kdv, 2, MidpointRounding.AwayFromZero);
    }
}
