namespace AracParcaci.Entities;

public class Marka
{
    public int Id { get; set; }

    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = VarlikDogrulama.ZorunluMetin(value, "Marka adı", 80);
    }

    public List<AracModel> Modeller { get; set; } = new();
}
