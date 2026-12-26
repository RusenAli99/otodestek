using AracParcaci.Data;
using AracParcaci.Entities;
using AracParcaci.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AracParcaci.Services;

public class DashboardServisi : HizmetTabani, IDashboardServisi
{
    private readonly IStokServisi _stok;

    public DashboardServisi(IDbContextFactory<AppDbContext> fabrika, IStokServisi stok) : base(fabrika)
    {
        _stok = stok;
    }

    public DashboardOzet OzetGetir()
    {
        try
        {
            var kritik = _stok.KritikStoklariGetir();
            return Calistir(db =>
            {
                var parcalar = db.Parcalar.AsNoTracking().ToList();
                var cariler = db.Cariler.AsNoTracking().ToList();
                var bugun = DateTime.Today;

                return new DashboardOzet
                {
                    ParcaCesidi = parcalar.Count,
                    KritikStokSayisi = kritik.Count,
                    ToplamStokAdedi = parcalar.Sum(p => p.StokAdedi),
                    StokMaliyetTutari = parcalar.Sum(p => p.AlisFiyati * p.StokAdedi),
                    StokSatisTutari = parcalar.Sum(p => p.SatisFiyati * p.StokAdedi),
                    CariSayisi = cariler.Count,
                    MusteriAlacak = cariler.Where(c => (c is Musteri or UstaServis) && c.Bakiye > 0).Sum(c => c.Bakiye),
                    TedarikciBorc = cariler.OfType<Tedarikci>().Where(c => c.Bakiye > 0).Sum(c => c.Bakiye),
                    BugunkuIslem = db.Islemler.Count(i => i.Tarih >= bugun && i.Tarih < bugun.AddDays(1)),
                    KritikParcalar = kritik
                };
            });
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DomainException("Gösterge paneli hazırlanamadı.", ex);
        }
    }
}
