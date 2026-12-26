using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AracParcaci.Data;
using AracParcaci.Entities;
using AracParcaci.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AracParcaci.AI;

public class YapayZekaAsistani : IYapayZekaAsistani
{
    private const decimal TeklifIskontosu = 10m;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(25) };

    private readonly IDbContextFactory<AppDbContext> _fabrika;
    private readonly IConfiguration _yapilandirma;
    private readonly IFiyatHesaplayici _fiyat;

    public YapayZekaAsistani(
        IDbContextFactory<AppDbContext> fabrika,
        IConfiguration yapilandirma,
        IFiyatHesaplayici fiyat)
    {
        _fabrika = fabrika;
        _yapilandirma = yapilandirma;
        _fiyat = fiyat;
    }

    public async Task<AiSonuc> ParcaAraAsync(string dogalDil, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(dogalDil))
            throw new DomainException("Arama cümlesi boş olamaz.");

        try
        {
            var katalog = KatalogGetir();
            var kural = KuralTabanliAsistan.ParcaAra(dogalDil, katalog);
            return await YanitiTamamlaAsync("ParcaArama", dogalDil.Trim(), kural, "Doğal dille parça araması. Yalnızca verilen listeyi kullan, yeni parça uydurma.", iptal);
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DomainException("Parça araması tamamlanamadı.", ex);
        }
    }

    public async Task<AiSonuc> TeklifMetniOlusturAsync(IReadOnlyList<TeklifKalemi> kalemler, int? cariId, CancellationToken iptal = default)
    {
        if (kalemler.Count == 0)
            throw new DomainException("Teklif için en az bir parça seçin.");

        try
        {
            using var db = _fabrika.CreateDbContext();
            var idler = kalemler.Select(k => k.ParcaId).Distinct().ToList();
            var parcalar = db.Parcalar.AsNoTracking().Where(p => idler.Contains(p.Id)).ToList().ToDictionary(p => p.Id);
            Cari? cari = null;
            if (cariId is > 0)
                cari = db.Cariler.AsNoTracking().FirstOrDefault(c => c.Id == cariId);

            var satirlar = new List<(Parca, int, FiyatSonucu, decimal)>();
            foreach (var kalem in kalemler)
            {
                if (!parcalar.TryGetValue(kalem.ParcaId, out var parca))
                    throw new DomainException("Teklifteki parçalardan biri bulunamadı.");
                var miktar = kalem.Miktar <= 0 ? 1 : kalem.Miktar;
                var sonuc = _fiyat.Hesapla(parca, miktar, TeklifIskontosu, false);
                satirlar.Add((parca, miktar, sonuc, TeklifIskontosu));
            }

            var soru = "Teklif: " + string.Join(", ", satirlar.Select(s => $"{s.Item1.ParcaKodu} x {s.Item2}"));
            if (cari != null)
                soru += " / " + cari.Unvan;

            var kural = KuralTabanliAsistan.Teklif(cari?.Unvan, satirlar);
            return await YanitiTamamlaAsync("Teklif", soru, kural, "Yedek parça teklif metnini akıcı Türkçe yaz. Fiyat, iskonto, garanti ve stok rakamlarını değiştirme.", iptal);
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DomainException("Teklif metni oluşturulamadı.", ex);
        }
    }

    public async Task<AiSonuc> KritikStokYorumuAsync(CancellationToken iptal = default)
    {
        try
        {
            using var db = _fabrika.CreateDbContext();
            var kritik = db.Parcalar.AsNoTracking()
                .Where(p => p.StokAdedi <= p.KritikStokSiniri)
                .OrderBy(p => p.StokAdedi)
                .ToList();
            var kural = KuralTabanliAsistan.KritikYorum(kritik);
            return await YanitiTamamlaAsync("KritikStok", "Kritik stok öncelik ve tedarik yorumu", kural, "Kritik stok yorumunu kısa bir tedarik notuna çevir. Öncelik sırasını ve adetleri koru.", iptal);
        }
        catch (DomainException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DomainException("Kritik stok yorumu oluşturulamadı.", ex);
        }
    }

    public List<AiKayitSatiri> SonKayitlariGetir(int adet = 30)
    {
        try
        {
            using var db = _fabrika.CreateDbContext();
            return db.AiKayitlari.AsNoTracking()
                .OrderByDescending(a => a.Tarih)
                .Take(adet)
                .Select(a => new AiKayitSatiri
                {
                    Tarih = a.Tarih,
                    SorguTipi = a.SorguTipi,
                    Mod = a.Mod,
                    Soru = a.Soru,
                    Basarili = a.Basarili
                }).ToList();
        }
        catch (Exception ex)
        {
            throw new DomainException("Yapay zeka kayıtları okunamadı.", ex);
        }
    }

    private List<Parca> KatalogGetir()
    {
        using var db = _fabrika.CreateDbContext();
        return db.Parcalar.AsNoTracking()
            .Include(p => p.Uyumlar)
            .ThenInclude(u => u.AracModel)
            .ThenInclude(m => m!.Marka)
            .ToList();
    }

    private async Task<AiSonuc> YanitiTamamlaAsync(string tip, string soru, string kuralMetni, string gorev, CancellationToken iptal)
    {
        var mod = "Fallback";
        var yanit = kuralMetni;
        string? uyari = null;
        var (anahtar, ucnokta, model) = ApiAyarlari();

        if (string.IsNullOrWhiteSpace(anahtar) || string.IsNullOrWhiteSpace(ucnokta))
        {
            uyari = null;
        }
        else
        {
            try
            {
                var apiYaniti = await ServistenIsteAsync(ucnokta, anahtar, model, gorev, kuralMetni, iptal);
                if (!string.IsNullOrWhiteSpace(apiYaniti))
                {
                    yanit = apiYaniti.Trim();
                    mod = "Api";
                }
                else
                {
                    uyari = "Servis boş yanıt döndürdü.";
                }
            }
            catch (Exception ex)
            {
                uyari = Temizle(ex.Message, anahtar);
            }
        }

        Kaydet(tip, soru, yanit, true, mod);
        return new AiSonuc { Basarili = true, Mod = mod, Yanit = yanit, Uyari = uyari };
    }

    private (string Anahtar, string Ucnokta, string Model) ApiAyarlari()
    {
        var anahtar = IlkDolu(
            Environment.GetEnvironmentVariable("ARACPARCACI_AI_API_KEY"),
            _yapilandirma["Ai:ApiKey"]);
        var ucnokta = IlkDolu(
            Environment.GetEnvironmentVariable("ARACPARCACI_AI_ENDPOINT"),
            _yapilandirma["Ai:Endpoint"]);
        var model = IlkDolu(
            Environment.GetEnvironmentVariable("ARACPARCACI_AI_MODEL"),
            _yapilandirma["Ai:Model"],
            "gpt-4o-mini");
        return (anahtar, ucnokta, model);
    }

    private static async Task<string?> ServistenIsteAsync(string ucnokta, string anahtar, string model, string gorev, string veri, CancellationToken iptal)
    {
        using var istek = new HttpRequestMessage(HttpMethod.Post, UcuHazirla(ucnokta));
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", anahtar);
        istek.Content = JsonContent.Create(new
        {
            model,
            temperature = 0.2,
            messages = new object[]
            {
                new { role = "system", content = "Sen bir otomotiv yedek parça tezgah asistanısın. Kısa ve net Türkçe yaz. Verilen rakamların dışına çıkma." },
                new { role = "user", content = gorev + "\n\nMağaza verisi:\n" + veri }
            }
        });

        using var yanit = await Http.SendAsync(istek, iptal);
        var govde = await yanit.Content.ReadAsStringAsync(iptal);
        if (!yanit.IsSuccessStatusCode)
            throw new InvalidOperationException($"Servis {(int)yanit.StatusCode} döndürdü.");

        using var belge = JsonDocument.Parse(govde);
        return belge.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
    }

    private void Kaydet(string tip, string soru, string yanit, bool basarili, string mod)
    {
        try
        {
            using var db = _fabrika.CreateDbContext();
            db.AiKayitlari.Add(new AiKayit
            {
                Tarih = DateTime.Now,
                SorguTipi = tip,
                Soru = Kirp(soru, 4000),
                Yanit = Kirp(yanit, 8000),
                Basarili = basarili,
                Mod = mod
            });
            db.SaveChanges();
        }
        catch
        {
            // Kayıt yazılamazsa kullanıcıya üretilen yanıt yine gösterilir.
        }
    }

    private static string UcuHazirla(string ucnokta)
    {
        var adres = ucnokta.Trim().TrimEnd('/');
        if (adres.Contains("chat/completions", StringComparison.OrdinalIgnoreCase))
            return adres;
        if (adres.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
            return adres + "/chat/completions";
        return adres + "/v1/chat/completions";
    }

    private static string IlkDolu(params string?[] degerler)
    {
        foreach (var deger in degerler)
        {
            if (!string.IsNullOrWhiteSpace(deger))
                return deger.Trim();
        }

        return string.Empty;
    }

    private static string Kirp(string metin, int uzunluk) =>
        metin.Length <= uzunluk ? metin : metin[..uzunluk];

    private static string Temizle(string mesaj, string anahtar)
    {
        if (!string.IsNullOrEmpty(anahtar))
            mesaj = mesaj.Replace(anahtar, "***", StringComparison.Ordinal);
        return mesaj.Length <= 180 ? mesaj : mesaj[..180];
    }
}
