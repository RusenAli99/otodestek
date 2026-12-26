namespace AracParcaci.Entities;

public class ParcaAracUyumu
{
    public int Id { get; set; }
    public int ParcaId { get; set; }
    public Parca? Parca { get; set; }
    public int AracModelId { get; set; }
    public AracModel? AracModel { get; set; }
    public string? Not { get; set; }
}
