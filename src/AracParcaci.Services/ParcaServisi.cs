using AracParcaci.Data;
using AracParcaci.Entities;
using AracParcaci.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AracParcaci.Services;

public class ParcaServisi : HizmetTabani, IParcaServisi
{
    private readonly IFiyatHesaplayici _fiyat;

    public ParcaServisi(IDbContextFactory<AppDbContext> fabrika, IFiyatHesaplayici fiyat) : base(fabrika)
    {
        _fiyat = fiyat;
    }

    public List<ParcaListeSatiri> Listele(ParcaFiltre filtre)
    {
        return Calistir(db =>
        {
            IQueryable<Parca> sorgu = db.Parcalar.AsNoTracking();
            if (filtre.AracModelId is > 0)
                sorgu = sorgu.Where(p => p.Uyumlar.Any(u => u.AracModelId == filtre.AracModelId));
            else if (filtre.MarkaId is > 0)
                sorgu = sorgu.Where(p => p.Uyumlar.Any(u => u.AracModel!.MarkaId == filtre.MarkaId));

            if (!string.IsNullOrWhiteSpace(filtre.MotorKodu))
            {
                var motor = filtre.MotorKodu.Trim();
                sorgu = sorgu.Where(p => p.Uyumlar.Any(u => u.AracModel!.MotorKodu.Contains(motor)));
            }

            if (!string.IsNullOrWhiteSpace(filtre.Arama))
            {
                var arama = filtre.Arama.Trim();
                sorgu = sorgu.Where(p =>
                    p.Ad.Contains(arama) ||
                    p.ParcaKodu.Contains(arama) ||
                    (p.OemNo != null && p.OemNo.Contains(arama)) ||
                    (p.Barkod != null && p.Barkod.Contains(arama)));
            }

            var parcalar = sorgu.OrderBy(p => p.Ad).ThenBy(p => p.ParcaKodu).ToList();
            var idler = parcalar.Select(p => p.Id).ToList();
            var sayilar = db.ParcaAracUyumlari.AsNoTracking()
                .Where(u => idler.Contains(u.ParcaId))
                .ToList();
            var sozluk = ParcaEsleyici.UyumSayilari(sayilar);

            return parcalar.Select(p =>
            {
                sozluk.TryGetValue(p.Id, out var adet);
                return ParcaEsleyici.Satir(p, adet);
            }).ToList();
        });
    }

    public ParcaDetay? DetayGetir(int id)
    {
        return Calistir(db =>
        {
            var parca = db.Parcalar.AsNoTracking().FirstOrDefault(p => p.Id == id);
            if (parca is null)
                return null;

            return new ParcaDetay
            {
                Id = parca.Id,
                ParcaTipi = parca.ParcaTipiAdi,
                ParcaKodu = parca.ParcaKodu,
                OemNo = parca.OemNo,
                Barkod = parca.Barkod,
                Ad = parca.Ad,
                RafKonumu = parca.RafKonumu,
                AlisFiyati = parca.AlisFiyati,
                SatisFiyati = parca.SatisFiyati,
                StokAdedi = parca.StokAdedi,
                KritikStokSiniri = parca.KritikStokSiniri,
                UreticiMarka = parca is OrijinalParca orijinal ? orijinal.UreticiMarka : null,
                MuadilMarka = parca is MuadilParca muadil ? muadil.MuadilMarka : null,
                KaliteSinifi = parca is MuadilParca kalite ? kalite.KaliteSinifi : null,
                Birim = parca is SarfMalzeme sarf ? sarf.Birim : null,
                RafOmruAy = parca is SarfMalzeme omur ? omur.RafOmruAy : null,
                GarantiAy = parca.GarantiAy,
                KdvOrani = parca.KdvOrani,
                AzamiIskonto = parca.AzamiIskontoOrani
            };
        });
    }

    public void Kaydet(ParcaKayitIstegi istek)
    {
        Calistir(db =>
        {
            var kod = istek.ParcaKodu.Trim();
            if (db.Parcalar.Any(p => p.ParcaKodu == kod && p.Id != istek.Id))
                throw new DomainException("Bu parça kodu zaten kayıtlı.");

            if (!string.IsNullOrWhiteSpace(istek.Barkod))
            {
                var barkod = istek.Barkod.Trim();
                if (db.Parcalar.Any(p => p.Barkod == barkod && p.Id != istek.Id))
                    throw new DomainException("Bu barkod başka bir parçada kullanılıyor.");
            }

            Parca parca;
            if (istek.Id == 0)
            {
                parca = Olustur(istek.ParcaTipi);
                db.Parcalar.Add(parca);
            }
            else
            {
                parca = db.Parcalar.FirstOrDefault(p => p.Id == istek.Id)
                    ?? throw new DomainException("Güncellenecek parça bulunamadı.");
                if (!string.Equals(parca.ParcaTipiAdi, istek.ParcaTipi, StringComparison.OrdinalIgnoreCase))
                    throw new DomainException("Kayıtlı parçanın tipi değiştirilemez. Yeni tip için ayrı kart açın.");
            }

            AlanlariUygula(parca, istek);
            db.SaveChanges();
        });
    }

    public void Sil(int id)
    {
        Calistir(db =>
        {
            if (db.IslemKalemleri.Any(k => k.ParcaId == id))
                throw new DomainException("Bu parça hareket gördüğü için silinemez.");

            var parca = db.Parcalar.FirstOrDefault(p => p.Id == id)
                ?? throw new DomainException("Silinecek parça bulunamadı.");
            db.Parcalar.Remove(parca);
            db.SaveChanges();
        });
    }

    public void UyumEkle(int parcaId, int aracModelId, string? not)
    {
        Calistir(db =>
        {
            if (!db.Parcalar.Any(p => p.Id == parcaId))
                throw new DomainException("Parça bulunamadı. Önce kartı kaydedin.");
            if (!db.AracModelleri.Any(m => m.Id == aracModelId))
                throw new DomainException("Araç modeli bulunamadı.");
            if (db.ParcaAracUyumlari.Any(u => u.ParcaId == parcaId && u.AracModelId == aracModelId))
                throw new DomainException("Bu araç uyumu zaten tanımlı.");

            db.ParcaAracUyumlari.Add(new ParcaAracUyumu
            {
                ParcaId = parcaId,
                AracModelId = aracModelId,
                Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim()
            });
            db.SaveChanges();
        });
    }

    public void UyumSil(int uyumId)
    {
        Calistir(db =>
        {
            var uyum = db.ParcaAracUyumlari.FirstOrDefault(u => u.Id == uyumId)
                ?? throw new DomainException("Uyumluluk kaydı bulunamadı.");
            db.ParcaAracUyumlari.Remove(uyum);
            db.SaveChanges();
        });
    }

    public List<UyumSatiri> UyumlariGetir(int parcaId)
    {
        return Calistir(db => db.ParcaAracUyumlari.AsNoTracking()
            .Where(u => u.ParcaId == parcaId)
            .Select(u => new UyumSatiri
            {
                Id = u.Id,
                Marka = u.AracModel!.Marka!.Ad,
                Model = u.AracModel.ModelAdi,
                KasaTipi = u.AracModel.KasaTipi,
                MotorKodu = u.AracModel.MotorKodu,
                YilBaslangic = u.AracModel.YilBaslangic,
                YilBitis = u.AracModel.YilBitis,
                Not = u.Not
            })
            .OrderBy(u => u.Marka).ThenBy(u => u.Model)
            .ToList());
    }

    public List<MarkaSecim> MarkalariGetir()
    {
        return Calistir(db => db.Markalar.AsNoTracking()
            .OrderBy(m => m.Ad)
            .Select(m => new MarkaSecim { Id = m.Id, Ad = m.Ad })
            .ToList());
    }

    public List<ModelSecim> ModelleriGetir(int? markaId)
    {
        return Calistir(db =>
        {
            var sorgu = db.AracModelleri.AsNoTracking().Include(m => m.Marka).AsQueryable();
            if (markaId is > 0)
                sorgu = sorgu.Where(m => m.MarkaId == markaId);

            return sorgu.OrderBy(m => m.Marka!.Ad).ThenBy(m => m.ModelAdi).ToList()
                .Select(m => new ModelSecim
                {
                    Id = m.Id,
                    MarkaId = m.MarkaId,
                    MarkaAd = m.Marka?.Ad ?? string.Empty,
                    KasaTipi = m.KasaTipi,
                    MotorKodu = m.MotorKodu,
                    Gorunen = $"{m.Marka?.Ad} {m.ModelAdi} / {m.MotorKodu} ({m.YilBaslangic}-{m.YilBitis})"
                }).ToList();
        });
    }

    public FiyatSonucu FiyatOnizle(int parcaId, int miktar, decimal ekstraIskonto, bool alisIslemi)
    {
        return Calistir(db =>
        {
            var parca = db.Parcalar.AsNoTracking().FirstOrDefault(p => p.Id == parcaId)
                ?? throw new DomainException("Parça bulunamadı.");
            return _fiyat.Hesapla(parca, miktar, ekstraIskonto, alisIslemi);
        });
    }

    private static Parca Olustur(string tip)
    {
        return tip switch
        {
            "Orijinal" => new OrijinalParca(),
            "Muadil" => new MuadilParca(),
            "Sarf" => new SarfMalzeme(),
            _ => throw new DomainException("Parça tipi Orijinal, Muadil veya Sarf olmalıdır.")
        };
    }

    private static void AlanlariUygula(Parca parca, ParcaKayitIstegi istek)
    {
        parca.ParcaKodu = istek.ParcaKodu;
        parca.OemNo = istek.OemNo;
        parca.Barkod = istek.Barkod;
        parca.Ad = istek.Ad;
        parca.RafKonumu = istek.RafKonumu;
        parca.AlisFiyati = istek.AlisFiyati;
        parca.SatisFiyati = istek.SatisFiyati > 0 ? istek.SatisFiyati : parca.SatisFiyatiHesapla();
        parca.StokAdedi = istek.StokAdedi;
        parca.KritikStokSiniri = istek.KritikStokSiniri;

        switch (parca)
        {
            case OrijinalParca orijinal:
                orijinal.UreticiMarka = istek.UreticiMarka ?? string.Empty;
                break;
            case MuadilParca muadil:
                muadil.MuadilMarka = string.IsNullOrWhiteSpace(istek.MuadilMarka) ? "Muadil" : istek.MuadilMarka;
                muadil.KaliteSinifi = string.IsNullOrWhiteSpace(istek.KaliteSinifi) ? "A" : istek.KaliteSinifi;
                break;
            case SarfMalzeme sarf:
                sarf.Birim = string.IsNullOrWhiteSpace(istek.Birim) ? "Adet" : istek.Birim;
                sarf.RafOmruAy = istek.RafOmruAy.GetValueOrDefault(12);
                break;
        }
    }
}
