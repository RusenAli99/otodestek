namespace AracParcaci.Entities;

public class AiKayit
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string SorguTipi { get; set; } = string.Empty;
    public string Soru { get; set; } = string.Empty;
    public string Yanit { get; set; } = string.Empty;
    public bool Basarili { get; set; }
    public string Mod { get; set; } = string.Empty;
}
