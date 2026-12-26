using Microsoft.Extensions.Configuration;

namespace AracParcaci.Data;

public static class BaglantiAyarlari
{
    public static string BaglantiDizesiOku(IConfiguration yapilandirma)
    {
        var ortam = Environment.GetEnvironmentVariable("ARACPARCACI_CONNECTION");
        if (!string.IsNullOrWhiteSpace(ortam))
            return ortam.Trim();

        var dosya = yapilandirma.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(dosya))
            return dosya.Trim();

        throw new InvalidOperationException(
            "Veritabanı bağlantı dizesi bulunamadı. appsettings.Local.json dosyasına ConnectionStrings:DefaultConnection yazın veya ARACPARCACI_CONNECTION ortam değişkenini tanımlayın.");
    }
}
