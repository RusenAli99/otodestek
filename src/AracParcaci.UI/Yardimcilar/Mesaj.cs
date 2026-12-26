using DevExpress.XtraEditors;

namespace AracParcaci.UI.Yardimcilar;

internal static class Mesaj
{
    public static void Hata(IWin32Window? sahip, Exception ex, string baslik = "İşlem tamamlanamadı")
    {
        var metin = ex is Entities.DomainException
            ? ex.Message
            : "Beklenmeyen bir hata oluştu.\n" + ex.Message;
        XtraMessageBox.Show(sahip, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void Bilgi(IWin32Window? sahip, string metin, string baslik = "Bilgi")
    {
        XtraMessageBox.Show(sahip, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Uyari(IWin32Window? sahip, string metin, string baslik = "Uyarı")
    {
        XtraMessageBox.Show(sahip, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static bool Onay(IWin32Window? sahip, string metin, string baslik = "Onay")
    {
        return XtraMessageBox.Show(sahip, metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
