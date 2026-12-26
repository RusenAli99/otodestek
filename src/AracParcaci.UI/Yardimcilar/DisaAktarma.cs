using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace AracParcaci.UI.Yardimcilar;

internal static class DisaAktarma
{
    public static void Excel(GridView? view, IWin32Window? sahip)
    {
        Aktar(view, sahip, true);
    }

    public static void Pdf(GridView? view, IWin32Window? sahip)
    {
        Aktar(view, sahip, false);
    }

    private static void Aktar(GridView? view, IWin32Window? sahip, bool excel)
    {
        if (view == null || view.DataRowCount == 0)
        {
            Mesaj.Uyari(sahip, "Dışa aktarılacak satır yok.");
            return;
        }

        try
        {
            using var diyalog = new SaveFileDialog
            {
                Filter = excel ? "Excel dosyası (*.xlsx)|*.xlsx" : "PDF dosyası (*.pdf)|*.pdf",
                FileName = excel ? "arac-parcaci-rapor.xlsx" : "arac-parcaci-rapor.pdf"
            };
            if (diyalog.ShowDialog() != DialogResult.OK)
                return;

            if (excel)
                view.ExportToXlsx(diyalog.FileName);
            else
                view.ExportToPdf(diyalog.FileName);

            Mesaj.Bilgi(sahip, "Dosya kaydedildi:\n" + diyalog.FileName);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(sahip, ex, "Dışa aktarma");
        }
    }
}
