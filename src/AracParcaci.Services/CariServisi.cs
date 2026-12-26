using AracParcaci.Data;
using AracParcaci.Entities;
using AracParcaci.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AracParcaci.Services;

public class CariServisi : HizmetTabani, ICariServisi
{
    public CariServisi(IDbContextFactory<AppDbContext> fabrika) : base(fabrika)
    {
    }

    public List<CariListeSatiri> Listele(string? cariTipi)
    {
        return Calistir(db =>
        {
            var liste = db.Cariler.AsNoTracking().OrderBy(c => c.Unvan).ToList();
            if (!string.IsNullOrWhiteSpace(cariTipi))
            {
                liste = cariTipi switch
                {
                    "Musteri" => liste.OfType<Musteri>().Cast<Cari>().ToList(),
                    "UstaServis" => liste.OfType<UstaServis>().Cast<Cari>().ToList(),
                    "Tedarikci" => liste.OfType<Tedarikci>().Cast<Cari>().ToList(),
                    "Satis" => liste.Where(c => c is Musteri or UstaServis).ToList(),
                    _ => liste
                };
            }

            return liste.Select(Satir).ToList();
        });
    }

    public void Kaydet(CariKayitIstegi istek)
    {
        Calistir(db =>
        {
            Cari cari = istek.CariTipi switch
            {
                "Musteri" => new Musteri
                {
                    TcVergiNo = BosIseNull(istek.TcVergiNo),
                    MusteriSinifi = BosIseNull(istek.MusteriSinifi)
                },
                "UstaServis" => new UstaServis
                {
                    YetkiliKisi = BosIseNull(istek.YetkiliKisi),
                    Uzmanlik = BosIseNull(istek.Uzmanlik)
                },
                "Tedarikci" => new Tedarikci
                {
                    VergiDairesi = BosIseNull(istek.VergiDairesi),
                    VadeGunu = istek.VadeGunu
                },
                _ => throw new DomainException("Cari tipi müşteri, usta/servis veya tedarikçi olmalıdır.")
            };

            var onek = istek.CariTipi switch
            {
                "Musteri" => "MUS",
                "UstaServis" => "SRV",
                _ => "TED"
            };
            cari.Kod = $"{onek}-{(db.Cariler.Count() + 1):0000}";
            cari.Unvan = istek.Unvan;
            cari.Telefon = istek.Telefon;
            cari.Eposta = istek.Eposta;
            cari.Adres = istek.Adres;
            db.Cariler.Add(cari);
            db.SaveChanges();
        });
    }

    public List<HareketListeSatiri> SonHareketler(int adet)
    {
        return Calistir(db => db.Islemler.AsNoTracking()
            .Include(i => i.Cari)
            .Include(i => i.Kalemler)
            .OrderByDescending(i => i.Tarih)
            .ThenByDescending(i => i.Id)
            .Take(adet)
            .ToList()
            .Select(i => new HareketListeSatiri
            {
                IslemNo = i.IslemNo,
                Tarih = i.Tarih,
                IslemTipi = i.IslemTipiAdi,
                CariUnvan = i.Cari?.Unvan ?? string.Empty,
                CariTipi = i.Cari?.CariTipiAdi ?? string.Empty,
                GenelToplam = i.GenelToplam,
                KalemSayisi = i.Kalemler.Count,
                Aciklama = i.Aciklama
            }).ToList());
    }

    private static CariListeSatiri Satir(Cari cari)
    {
        return new CariListeSatiri
        {
            Id = cari.Id,
            Kod = cari.Kod,
            CariTipi = cari.CariTipiAdi,
            Unvan = cari.Unvan,
            Telefon = cari.Telefon,
            Bakiye = cari.Bakiye,
            EkBilgi = cari switch
            {
                Musteri musteri => musteri.MusteriSinifi,
                UstaServis usta => usta.Uzmanlik,
                Tedarikci tedarikci => tedarikci.VergiDairesi,
                _ => null
            }
        };
    }

    private static string? BosIseNull(string? deger) =>
        string.IsNullOrWhiteSpace(deger) ? null : deger.Trim();
}
