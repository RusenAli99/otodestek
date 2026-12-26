using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AracParcaci.Data;

public static class VeriKatmaniKaydi
{
    public static IServiceCollection AddVeriKatmani(this IServiceCollection hizmetler, string baglantiDizesi)
    {
        if (string.IsNullOrWhiteSpace(baglantiDizesi))
            throw new InvalidOperationException("Veritabanı bağlantı dizesi boş.");

        hizmetler.AddDbContextFactory<AppDbContext>(secenek =>
            secenek.UseSqlServer(baglantiDizesi));

        return hizmetler;
    }
}
