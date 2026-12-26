using AracParcaci.Data;
using AracParcaci.Entities;
using AracParcaci.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AracParcaci.Services;

public class StokServisi : HizmetTabani, IStokServisi
{
    private readonly IFiyatHesaplayici _fiyat;

    public StokServisi(IDbContextFactory<AppDbContext> fabrika, IFiyatHesaplayici fiyat) : base(fabrika)
    {
        _fiyat = fiyat;
    }

    public void HareketiKaydet(HareketIstegi istek)
    {
        Calistir(db =>
        {
            if (istek.Kalemler.Count == 0)
                throw new DomainException("En az bir kalem ekleyin.");

            var cari = db.Cariler.FirstOrDefault(c => c.Id == istek.CariId)
                ?? throw new DomainException("Cari bulunamadı.");

            StokHareketi hareket = istek.IslemTipi switch
            {
                "Alis" => new AlisHareketi(),
                "Satis" => new SatisHareketi(),
                "Iade" => new IadeHareketi { TedarikciyeIade = istek.TedarikciyeIade },
                _ => throw new DomainException("İşlem tipi alış, satış veya iade olmalıdır.")
            };

            using var tx = db.Database.BeginTransaction();
            hareket.Tarih = istek.Tarih == default ? DateTime.Now : istek.Tarih;
            hareket.Cari = cari;
            hareket.CariId = cari.Id;
            hareket.Aciklama = string.IsNullOrWhiteSpace(istek.Aciklama) ? null : istek.Aciklama.Trim();
            hareket.IslemNo = YeniIslemNo(db, hareket);

            var parcaIdleri = istek.Kalemler.Select(k => k.ParcaId).Distinct().ToList();
            var parcalar = db.Parcalar.Where(p => parcaIdleri.Contains(p.Id)).ToList();
            var sozluk = parcalar.ToDictionary(p => p.Id);
            var deltalar = new Dictionary<int, int>();
            var alisFiyati = hareket is AlisHareketi || (hareket is IadeHareketi iade && iade.TedarikciyeIade);

            foreach (var kalem in istek.Kalemler)
            {
                if (!sozluk.TryGetValue(kalem.ParcaId, out var parca))
                    throw new DomainException("Listede bulunamayan bir parça var.");

                var fiyat = _fiyat.Hesapla(parca, kalem.Miktar, kalem.EkstraIskonto, alisFiyati);
                var etki = hareket.StokEtkisi(kalem.Miktar);
                deltalar.TryGetValue(parca.Id, out var biriken);
                deltalar[parca.Id] = biriken + etki;

                hareket.Kalemler.Add(new IslemKalemi
                {
                    ParcaId = parca.Id,
                    Miktar = kalem.Miktar,
                    BirimFiyat = fiyat.BirimFiyat,
                    IskontoOrani = fiyat.IskontoOrani,
                    KdvOrani = fiyat.KdvOrani
                });
            }

            foreach (var kv in deltalar)
            {
                var parca = sozluk[kv.Key];
                if (parca.StokAdedi + kv.Value < 0)
                {
                    throw new DomainException(
                        $"Yetersiz stok: {parca.Ad}. Rafta {parca.StokAdedi} adet var, işlem {Math.Abs(kv.Value)} adet çıkış istiyor.");
                }
            }

            foreach (var kv in deltalar)
                sozluk[kv.Key].StokAdedi += kv.Value;

            hareket.ToplamlariHesapla();
            cari.HareketBakiyesiniUygula(hareket);
            db.Islemler.Add(hareket);
            db.SaveChanges();
            tx.Commit();
        });
    }

    public List<ParcaListeSatiri> KritikStoklariGetir()
    {
        return Calistir(db =>
        {
            var parcalar = db.Parcalar.AsNoTracking()
                .Where(p => p.StokAdedi <= p.KritikStokSiniri)
                .OrderBy(p => p.StokAdedi)
                .ThenBy(p => p.Ad)
                .ToList();
            var idler = parcalar.Select(p => p.Id).ToList();
            var sozluk = ParcaEsleyici.UyumSayilari(
                db.ParcaAracUyumlari.AsNoTracking().Where(u => idler.Contains(u.ParcaId)).ToList());

            return parcalar.Select(p =>
            {
                sozluk.TryGetValue(p.Id, out var adet);
                return ParcaEsleyici.Satir(p, adet);
            }).ToList();
        });
    }

    private static string YeniIslemNo(AppDbContext db, StokHareketi hareket)
    {
        var onek = hareket switch
        {
            AlisHareketi => "ALS",
            SatisHareketi => "STS",
            _ => "IAD"
        };
        var gun = hareket.Tarih.Date;
        var adet = db.Islemler.Count(i => i.Tarih >= gun && i.Tarih < gun.AddDays(1));
        return $"{onek}-{gun:yyyyMMdd}-{(adet + 1):000}";
    }
}
