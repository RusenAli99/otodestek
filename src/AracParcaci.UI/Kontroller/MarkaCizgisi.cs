namespace AracParcaci.UI.Kontroller;

internal readonly record struct MarkaCizgi(Color Vurgu, float Burun, float Tavan, float Kuyruk, int Far, int Izgara, float Teker);

internal static class MarkaCizgisi
{
    public static MarkaCizgi Bul(string? ad) => ad switch
    {
        "Volkswagen" => new(Color.FromArgb(27, 54, 78), 0.012f, 0f, 0f, 0, 0, 1f),
        "Renault" => new(Color.FromArgb(186, 142, 32), 0.022f, -0.014f, 0f, 1, 1, 1f),
        "Fiat" => new(Color.FromArgb(168, 36, 36), -0.03f, -0.022f, -0.014f, 0, 0, 0.9f),
        "Ford" => new(Color.FromArgb(12, 62, 140), 0.02f, 0.008f, 0.014f, 2, 2, 1.08f),
        "Toyota" => new(Color.FromArgb(186, 28, 40), 0f, 0f, 0.012f, 1, 2, 1f),
        "Hyundai" => new(Color.FromArgb(0, 48, 110), 0.012f, -0.008f, 0f, 2, 3, 1f),
        "Opel" => new(Color.FromArgb(184, 146, 22), 0f, 0f, 0f, 2, 0, 1f),
        "Peugeot" => new(Color.FromArgb(18, 58, 130), 0.016f, 0.012f, 0.012f, 1, 0, 1f),
        _ => new(Color.FromArgb(184, 84, 36), 0f, 0f, 0f, 0, 0, 1f)
    };
}
