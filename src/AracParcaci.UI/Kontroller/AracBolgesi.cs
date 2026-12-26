namespace AracParcaci.UI.Kontroller;

public sealed class AracBolgesi
{
    public required string Ad { get; init; }
    public required string Aciklama { get; init; }
    public required string[] Kelimeler { get; init; }

    public static readonly AracBolgesi[] Tum =
    [
        new()
        {
            Ad = "Ön fren",
            Aciklama = "Ön balata. Fren hidroliği sıvılar bölgesinde.",
            Kelimeler = ["Balata"]
        },
        new()
        {
            Ad = "Hava filtresi",
            Aciklama = "Kaputun önündeki hava filtresi.",
            Kelimeler = ["Hava Filtresi"]
        },
        new()
        {
            Ad = "Motor",
            Aciklama = "Triger seti, buji ve V kayışı.",
            Kelimeler = ["Triger", "Buji", "Kayış"]
        },
        new()
        {
            Ad = "Yağlama",
            Aciklama = "Yağ filtresi ve motor yağı. Hidrolik yağ burada değil.",
            Kelimeler = ["Yağ Filtresi", "Motor Yağı"]
        },
        new()
        {
            Ad = "Kabin",
            Aciklama = "Polen filtresi.",
            Kelimeler = ["Polen"]
        },
        new()
        {
            Ad = "Yürür aksam",
            Aciklama = "Amortisör, rot başı ve salıncak.",
            Kelimeler = ["Amortisör", "Rot Başı", "Salıncak"]
        },
        new()
        {
            Ad = "Debriyaj",
            Aciklama = "Debriyaj seti.",
            Kelimeler = ["Debriyaj"]
        },
        new()
        {
            Ad = "Sıvılar",
            Aciklama = "Antifriz ve fren hidroliği.",
            Kelimeler = ["Antifriz", "Hidrolik"]
        }
    ];
}
