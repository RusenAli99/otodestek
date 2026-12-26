using System.ComponentModel.DataAnnotations.Schema;

namespace AracParcaci.Entities;

public abstract class StokHareketi
{
    public int Id { get; set; }

    private string _islemNo = string.Empty;

    public string IslemNo
    {
        get => _islemNo;
        set => _islemNo = VarlikDogrulama.ZorunluMetin(value, "İşlem no", 30);
    }

    public DateTime Tarih { get; set; } = DateTime.Now;
    public int CariId { get; set; }
    public Cari? Cari { get; set; }
    public string? Aciklama { get; set; }

    public decimal AraToplam { get; private set; }
    public decimal IskontoTutari { get; private set; }
    public decimal KdvTutari { get; private set; }
    public decimal GenelToplam { get; private set; }

    public List<IslemKalemi> Kalemler { get; set; } = new();

    [NotMapped]
    public abstract string IslemTipiAdi { get; }

    public abstract int StokEtkisi(int miktar);

    public void ToplamlariHesapla()
    {
        if (Kalemler.Count == 0)
            throw new DomainException("Hareket en az bir kalem içermelidir.");

        decimal ara = 0, iskonto = 0, kdv = 0, genel = 0;
        foreach (var kalem in Kalemler)
        {
            kalem.SatirTutariniHesapla();
            var brut = kalem.BirimFiyat * kalem.Miktar;
            var iskontoTutari = Math.Round(brut * kalem.IskontoOrani / 100m, 2, MidpointRounding.AwayFromZero);
            var net = brut - iskontoTutari;
            var kdvTutari = Math.Round(net * kalem.KdvOrani / 100m, 2, MidpointRounding.AwayFromZero);
            ara += brut;
            iskonto += iskontoTutari;
            kdv += kdvTutari;
            genel += kalem.SatirTutari;
        }

        AraToplam = Math.Round(ara, 2, MidpointRounding.AwayFromZero);
        IskontoTutari = Math.Round(iskonto, 2, MidpointRounding.AwayFromZero);
        KdvTutari = Math.Round(kdv, 2, MidpointRounding.AwayFromZero);
        GenelToplam = Math.Round(genel, 2, MidpointRounding.AwayFromZero);
    }
}
