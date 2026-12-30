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

    public CariDetay? DetayGetir(int id)
    {
        return Calistir(db =>
        {
            var cari = db.Cariler.AsNoTracking().FirstOrDefault(c => c.Id == id);
            if (cari == null)
                return null;

            return new CariDetay
            {
                Id = cari.Id,
                Kod = cari.Kod,
                CariTipi = cari switch
                {
                    Musteri => "Musteri",
                    UstaServis => "UstaServis",
                    Tedarikci => "Tedarikci",
                    _ => "Musteri"
                },
                Unvan = cari.Unvan,
                Telefon = cari.Telefon,
                Eposta = cari.Eposta,
                Adres = cari.Adres,
                TcVergiNo = cari is Musteri musteri ? musteri.TcVergiNo : null,
                MusteriSinifi = cari is Musteri musteriSinif ? musteriSinif.MusteriSinifi : null,
                YetkiliKisi = cari is UstaServis usta ? usta.YetkiliKisi : null,
                Uzmanlik = cari is UstaServis ustaUzman ? ustaUzman.Uzmanlik : null,
                VergiDairesi = cari is Tedarikci tedarikci ? tedarikci.VergiDairesi : null,
                VadeGunu = cari is Tedarikci tedarikciVade ? tedarikciVade.VadeGunu : 0
            };
        });
    }

    public void Kaydet(CariKayitIstegi istek)
    {
        Calistir(db =>
        {
            if (istek.Id > 0)
            {
                Guncelle(db, istek);
                return;
            }

            Cari cari = YeniCari(istek);
            cari.Kod = SonrakiKod(db, istek.CariTipi);
            AlanlariYaz(cari, istek);
            db.Cariler.Add(cari);
            db.SaveChanges();
        });
    }

    public void Sil(int id)
    {
        Calistir(db =>
        {
            var cari = db.Cariler.FirstOrDefault(c => c.Id == id)
                ?? throw new DomainException("Cari bulunamadı.");
            if (db.Islemler.Any(i => i.CariId == id))
                throw new DomainException("Bu cariye bağlı alış, satış veya iade olduğu için silinemez.");

            db.Cariler.Remove(cari);
            db.SaveChanges();
        });
    }

    private static void Guncelle(AppDbContext db, CariKayitIstegi istek)
    {
        var cari = db.Cariler.FirstOrDefault(c => c.Id == istek.Id)
            ?? throw new DomainException("Cari bulunamadı.");
        var mevcutTip = cari switch
        {
            Musteri => "Musteri",
            UstaServis => "UstaServis",
            Tedarikci => "Tedarikci",
            _ => string.Empty
        };
        if (mevcutTip != istek.CariTipi)
            throw new DomainException("Kayıtlı carinin tipi değiştirilemez.");

        AlanlariYaz(cari, istek);
        db.SaveChanges();
    }

    private static Cari YeniCari(CariKayitIstegi istek) => istek.CariTipi switch
    {
        "Musteri" => new Musteri(),
        "UstaServis" => new UstaServis(),
        "Tedarikci" => new Tedarikci(),
        _ => throw new DomainException("Cari tipi müşteri, usta/servis veya tedarikçi olmalıdır.")
    };

    private static void AlanlariYaz(Cari cari, CariKayitIstegi istek)
    {
        cari.Unvan = istek.Unvan;
        cari.Telefon = istek.Telefon;
        cari.Eposta = istek.Eposta;
        cari.Adres = istek.Adres;
        switch (cari)
        {
            case Musteri musteri:
                musteri.TcVergiNo = BosIseNull(istek.TcVergiNo);
                musteri.MusteriSinifi = BosIseNull(istek.MusteriSinifi);
                break;
            case UstaServis usta:
                usta.YetkiliKisi = BosIseNull(istek.YetkiliKisi);
                usta.Uzmanlik = BosIseNull(istek.Uzmanlik);
                break;
            case Tedarikci tedarikci:
                tedarikci.VergiDairesi = BosIseNull(istek.VergiDairesi);
                tedarikci.VadeGunu = istek.VadeGunu;
                break;
        }
    }

    private static string SonrakiKod(AppDbContext db, string cariTipi)
    {
        var onek = cariTipi switch
        {
            "Musteri" => "MUS",
            "UstaServis" => "SRV",
            _ => "TED"
        };
        var sira = db.Cariler.AsNoTracking()
            .Select(c => c.Kod)
            .ToList()
            .Select(kod => kod.StartsWith(onek + "-", StringComparison.Ordinal) && int.TryParse(kod[(onek.Length + 1)..], out var no) ? no : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;
        return $"{onek}-{sira:0000}";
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
