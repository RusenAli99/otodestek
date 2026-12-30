using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AracParcaci.Entities;
using AracParcaci.Interfaces;

namespace AracParcaci.AI;

public static class KuralTabanliAsistan
{
    private static readonly CultureInfo Kultur = new("tr-TR");

    private static readonly HashSet<string> Duraklar = new(StringComparer.Ordinal)
    {
        "icin", "ile", "bir", "bu", "su", "var", "yok", "fiyat", "stok", "raf",
        "parca", "lazim", "ariyorum", "model", "motor", "yil", "adet", "uyumlu", "uygun",
        "nedir", "hangi", "olur", "olan", "gore", "teklif", "lutfen"
    };

    private static readonly Dictionary<string, string[]> EsAnlam = new(StringComparer.Ordinal)
    {
        ["balata"] = ["fren balata", "fren"],
        ["fren"] = ["balata", "hidrolik"],
        ["yag"] = ["yag filtresi", "motor yagi"],
        ["filtre"] = ["yag filtresi", "hava filtresi", "polen"],
        ["hava"] = ["hava filtresi"],
        ["polen"] = ["polen filtresi", "kabin"],
        ["triger"] = ["triger seti", "kayis"],
        ["buji"] = ["buji takimi"],
        ["amortisor"] = ["on amortisor"],
        ["debriyaj"] = ["debriyaj seti"],
        ["rot"] = ["rot basi"],
        ["antifriz"] = ["antifriz"],
        ["kayis"] = ["v kayisi", "triger"]
    };

    public static string ParcaAra(string sorgu, IReadOnlyList<Parca> katalog)
    {
        var tokenler = Tokenle(sorgu);
        var yillar = YillariBul(sorgu);
        if (tokenler.Count == 0 && yillar.Count == 0)
            return "Aramayı anlayamadım. Marka, model veya parça adı yazın. Örnek: Golf 7 1.6 TDI fren balatası.";

        var adaylar = new List<(Parca Parca, int Skor, string Not)>();
        foreach (var parca in katalog)
        {
            var (skor, not) = Puanla(parca, tokenler, yillar);
            if (skor > 0)
                adaylar.Add((parca, skor, not));
        }

        var parcaTokenleri = ParcaTokenleri(tokenler, katalog);
        var modelTokenleri = AracTokenleri(tokenler, katalog, model: true);
        var markaTokenleri = AracTokenleri(tokenler, katalog, model: false);

        var secilen = adaylar
            .Where(aday => ParcaAdiUyar(aday.Parca, parcaTokenleri) && AracUyar(aday.Parca, modelTokenleri, markaTokenleri))
            .OrderByDescending(a => a.Skor)
            .ThenByDescending(a => a.Parca.StokAdedi)
            .Take(6)
            .ToList();

        if (secilen.Count == 0)
            return "Bu tarife uyan parça bulunamadı. Marka, model, motor veya parça adını biraz daha açık yazın.";

        var metin = new StringBuilder();
        metin.AppendLine($"\"{sorgu.Trim()}\" için {secilen.Count} parça eşleşti.");
        metin.AppendLine();
        var sira = 1;
        foreach (var aday in secilen)
        {
            var parca = aday.Parca;
            var durum = parca.StokAdedi == 0
                ? "STOK YOK"
                : parca.KritikStoktaMi
                    ? $"KRİTİK STOK ({parca.StokAdedi} / eşik {parca.KritikStokSiniri})"
                    : "Stok yeterli";
            metin.AppendLine($"{sira}. {parca.Ad} ({parca.ParcaTipiAdi})");
            metin.AppendLine($"   Kod: {parca.ParcaKodu} | OEM: {parca.OemNo ?? "-"} | Raf: {parca.RafKonumu ?? "-"}");
            metin.AppendLine($"   Stok: {parca.StokAdedi} adet | Satış: {Para(parca.SatisFiyati)} | KDV: %{parca.KdvOrani:0} | Garanti: {parca.GarantiAy} ay");
            metin.AppendLine($"   Durum: {durum}");
            var uyumlar = parca.Uyumlar
                .Where(u => u.AracModel != null)
                .Take(3)
                .Select(u => $"{u.AracModel!.Marka?.Ad} {u.AracModel.ModelAdi} {u.AracModel.MotorKodu} ({u.AracModel.YilBaslangic}-{u.AracModel.YilBitis})")
                .ToList();
            if (uyumlar.Count > 0)
                metin.AppendLine("   Uyum: " + string.Join("; ", uyumlar));
            if (!string.IsNullOrWhiteSpace(aday.Not))
                metin.AppendLine("   Not: " + aday.Not);
            metin.AppendLine();
            sira++;
        }

        return metin.ToString().TrimEnd();
    }

    public static string Teklif(string? cariUnvan, IReadOnlyList<(Parca Parca, int Miktar, FiyatSonucu Fiyat, decimal TalepIskonto)> satirlar)
    {
        if (satirlar.Count == 0)
            return "Teklif için en az bir parça seçin.";

        var metin = new StringBuilder();
        metin.AppendLine(string.IsNullOrWhiteSpace(cariUnvan) ? "Sayın müşterimiz," : $"Sayın {cariUnvan},");
        metin.AppendLine();
        metin.AppendLine($"{DateTime.Now:dd.MM.yyyy} tarihli yedek parça teklifimiz aşağıdadır. Fiyatlar KDV dahil satır tutarıdır.");
        metin.AppendLine("İskonto, parça tipine göre sınırlanır: orijinal en fazla %5, sarf %10, muadil %15.");
        metin.AppendLine();

        decimal genel = 0;
        var sira = 1;
        foreach (var satir in satirlar)
        {
            genel += satir.Fiyat.GenelToplam;
            metin.AppendLine($"{sira}. {satir.Parca.Ad} ({satir.Parca.ParcaTipiAdi}) x {satir.Miktar}");
            metin.AppendLine($"   Kod: {satir.Parca.ParcaKodu} | Raf: {satir.Parca.RafKonumu ?? "-"} | Stok: {satir.Parca.StokAdedi}");
            metin.AppendLine($"   Birim: {Para(satir.Fiyat.BirimFiyat)} | Uygulanan iskonto: %{satir.Fiyat.IskontoOrani:0.##} | KDV: %{satir.Fiyat.KdvOrani:0}");
            if (satir.Fiyat.IskontoOrani != satir.TalepIskonto)
                metin.AppendLine($"   Talep edilen %{satir.TalepIskonto:0} iskonto, {satir.Parca.ParcaTipiAdi.ToLower(Kultur)} parça kuralı nedeniyle %{satir.Fiyat.IskontoOrani:0.##} olarak uygulandı.");
            metin.AppendLine($"   Satır tutarı: {Para(satir.Fiyat.GenelToplam)} | Garanti: {satir.Fiyat.GarantiAy} ay");
            metin.AppendLine();
            sira++;
        }

        metin.AppendLine($"Genel toplam: {Para(genel)}");
        metin.AppendLine("Teklif 7 gün geçerlidir. Stoklar teklif anındaki raf durumunu gösterir.");
        return metin.ToString().TrimEnd();
    }

    public static string KritikYorum(IReadOnlyList<Parca> kritikParcalar)
    {
        if (kritikParcalar.Count == 0)
            return "Kritik stok eşiğinin altında parça yok. Düzenli kontrol yeterli.";

        var gruplar = new Dictionary<string, List<Parca>>
        {
            ["Acil"] = new(),
            ["Yüksek"] = new(),
            ["Orta"] = new()
        };

        foreach (var parca in kritikParcalar)
        {
            var anahtar = parca.StokAdedi == 0
                ? "Acil"
                : parca.StokAdedi * 2 <= parca.KritikStokSiniri ? "Yüksek" : "Orta";
            gruplar[anahtar].Add(parca);
        }

        var metin = new StringBuilder();
        metin.AppendLine($"{kritikParcalar.Count} parça kritik stok sınırında. Önce sıfır stok, sonra eşiğin yarısının altı kapanmalı.");
        metin.AppendLine();
        foreach (var baslik in new[] { "Acil", "Yüksek", "Orta" })
        {
            var liste = gruplar[baslik];
            if (liste.Count == 0)
                continue;
            metin.AppendLine($"{baslik} ({liste.Count})");
            foreach (var parca in liste.OrderBy(p => p.StokAdedi).ThenBy(p => p.Ad))
            {
                var siparis = Math.Max(parca.KritikStokSiniri * 2 - parca.StokAdedi, 1);
                metin.AppendLine($"- {parca.Ad} [{parca.ParcaTipiAdi}] kod {parca.ParcaKodu}, raf {parca.RafKonumu ?? "-"}: stok {parca.StokAdedi}, eşik {parca.KritikStokSiniri}. Önerilen sipariş {siparis} adet.");
            }
            metin.AppendLine();
        }

        metin.AppendLine("Acil gruptakiler satışta stoğu keser. Tedarikçi kartından alış hareketi açarak hem stok hem cari borç güncellenir.");
        return metin.ToString().TrimEnd();
    }

    private static List<string> ParcaTokenleri(IReadOnlyList<string> tokenler, IReadOnlyList<Parca> katalog)
    {
        return tokenler.Where(token =>
            !AracAlani(katalog, token)
            && katalog.Any(parca => Gecer(Sadelestir(parca.Ad), token))).ToList();
    }

    private static List<string> AracTokenleri(IReadOnlyList<string> tokenler, IReadOnlyList<Parca> katalog, bool model)
    {
        return tokenler.Where(token => katalog.Any(parca => parca.Uyumlar.Any(uyum =>
        {
            if (uyum.AracModel is null)
                return false;
            var alan = model ? uyum.AracModel.ModelAdi : uyum.AracModel.Marka?.Ad;
            return Gecer(Sadelestir(alan), token);
        }))).ToList();
    }

    private static bool AracAlani(IReadOnlyList<Parca> katalog, string token)
    {
        return katalog.Any(parca => parca.Uyumlar.Any(uyum => uyum.AracModel != null && (
            Gecer(Sadelestir(uyum.AracModel.Marka?.Ad), token)
            || Gecer(Sadelestir(uyum.AracModel.ModelAdi), token)
            || Gecer(Sadelestir(uyum.AracModel.MotorKodu), token))));
    }

    private static bool ParcaAdiUyar(Parca parca, IReadOnlyList<string> parcaTokenleri)
    {
        if (parcaTokenleri.Count == 0)
            return true;

        var ad = Sadelestir(parca.Ad);
        return parcaTokenleri.All(token => Gecer(ad, token));
    }

    private static bool AracUyar(Parca parca, IReadOnlyList<string> modelTokenleri, IReadOnlyList<string> markaTokenleri)
    {
        if (modelTokenleri.Count == 0 && markaTokenleri.Count == 0)
            return true;

        return parca.Uyumlar.Any(uyum =>
        {
            if (uyum.AracModel is null)
                return false;
            if (modelTokenleri.Count > 0)
                return modelTokenleri.Any(token => Gecer(Sadelestir(uyum.AracModel.ModelAdi), token));

            return markaTokenleri.Any(token => Gecer(Sadelestir(uyum.AracModel.Marka?.Ad), token));
        });
    }

    private static (int Skor, string Not) Puanla(Parca parca, IReadOnlyList<string> tokenler, IReadOnlyList<int> yillar)
    {
        var skor = 0;
        var ad = Sadelestir(parca.Ad);
        var kod = Sadelestir(parca.ParcaKodu);
        var oem = Sadelestir(parca.OemNo);
        foreach (var token in tokenler)
        {
            if (Gecer(ad, token)) skor += 5;
            if (Gecer(kod, token)) skor += 3;
            if (Gecer(oem, token)) skor += 4;
            if (EsAnlam.TryGetValue(token, out var karsiliklar) && karsiliklar.Any(k => Gecer(ad, Sadelestir(k))))
                skor += 3;

            foreach (var uyum in parca.Uyumlar)
            {
                if (uyum.AracModel is null)
                    continue;
                if (Gecer(Sadelestir(uyum.AracModel.Marka?.Ad), token)) skor += 3;
                if (Gecer(Sadelestir(uyum.AracModel.ModelAdi), token)) skor += 5;
                if (Gecer(Sadelestir(uyum.AracModel.MotorKodu), token)) skor += 4;
                if (Gecer(Sadelestir(uyum.AracModel.KasaTipi), token)) skor += 2;
            }
        }

        var not = string.Empty;
        if (yillar.Count > 0 && parca.Uyumlar.Count > 0)
        {
            var uyar = parca.Uyumlar.Any(u => u.AracModel != null && yillar.Any(y => y >= u.AracModel.YilBaslangic && y <= u.AracModel.YilBitis));
            if (uyar)
                skor += 4;
            else
            {
                skor -= 1;
                not = "Sorgudaki yıl, bu parçanın kayıtlı yıl aralığıyla birebir örtüşmüyor.";
            }
        }

        if (parca.StokAdedi > 0)
            skor += 1;

        return (skor, not);
    }

    private static List<string> Tokenle(string sorgu)
    {
        var sade = Sadelestir(sorgu);
        return Regex.Split(sade, @"[^a-z0-9]+")
            .Where(t => t.Length >= 2 && !Duraklar.Contains(t))
            .Distinct()
            .ToList();
    }

    private static List<int> YillariBul(string sorgu)
    {
        return Regex.Matches(sorgu, @"\b(19|20)\d{2}\b")
            .Select(m => int.Parse(m.Value, Kultur))
            .Distinct()
            .ToList();
    }

    public static string Sadelestir(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return string.Empty;

        var s = metin.Trim().ToLower(Kultur);
        return s.Replace('ı', 'i').Replace('ğ', 'g').Replace('ü', 'u').Replace('ş', 's').Replace('ö', 'o').Replace('ç', 'c');
    }

    private static bool Gecer(string metin, string token)
    {
        if (string.IsNullOrEmpty(metin) || string.IsNullOrEmpty(token))
            return false;
        if (metin.Contains(token, StringComparison.Ordinal))
            return true;
        if (token.Length < 4)
            return false;

        return metin.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Any(kelime => kelime.StartsWith(token, StringComparison.Ordinal));
    }

    private static string Para(decimal tutar) => tutar.ToString("n2", Kultur) + " TL";
}
