using AracParcaci.Interfaces;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace AracParcaci.UI.Yardimcilar;

internal static class GridYardimcisi
{
    public static GridView Hazirla(GridControl grid, bool filtreSatiri = true)
    {
        var view = new GridView(grid) { GridControl = grid };
        grid.MainView = view;
        grid.ViewCollection.Add(view);
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowAutoFilterRow = filtreSatiri;
        view.OptionsBehavior.Editable = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        view.OptionsView.EnableAppearanceOddRow = true;
        view.OptionsView.ColumnAutoWidth = false;
        view.RowHeight = 28;
        view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9F);
        view.Appearance.HeaderPanel.ForeColor = Gorunum.Murekkep;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.OddRow.BackColor = Color.FromArgb(247, 248, 250);
        view.Appearance.OddRow.Options.UseBackColor = true;
        view.Appearance.Row.Font = new Font("Segoe UI", 9.25F);
        view.Appearance.Row.Options.UseFont = true;
        return view;
    }

    public static void Basliklar(GridView view, IReadOnlyDictionary<string, string> basliklar)
    {
        view.BeginUpdate();
        try
        {
            view.PopulateColumns();
            foreach (GridColumn kolon in view.Columns)
                kolon.VisibleIndex = -1;

            var indeks = 0;
            foreach (var (alan, baslik) in basliklar)
            {
                var kolon = view.Columns[alan];
                if (kolon == null)
                    continue;
                kolon.Caption = baslik;
                kolon.VisibleIndex = indeks++;
            }
        }
        finally
        {
            view.EndUpdate();
        }

        view.BestFitColumns();
    }

    public static void Para(GridView view, params string[] alanlar)
    {
        foreach (var alan in alanlar)
        {
            var kolon = view.Columns[alan];
            if (kolon == null)
                continue;
            kolon.DisplayFormat.FormatType = FormatType.Numeric;
            kolon.DisplayFormat.FormatString = "n2";
        }
    }

    public static void Tarih(GridView view, params string[] alanlar)
    {
        foreach (var alan in alanlar)
        {
            var kolon = view.Columns[alan];
            if (kolon == null)
                continue;
            kolon.DisplayFormat.FormatType = FormatType.DateTime;
            kolon.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }
    }

    public static void KritikVurgula(GridView view)
    {
        view.RowStyle += (_, e) =>
        {
            if (e.RowHandle < 0)
                return;

            var satir = view.GetRow(e.RowHandle);
            var kritik = satir switch
            {
                ParcaListeSatiri parca => parca.Kritik,
                _ => false
            };
            if (!kritik)
                return;

            e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
            e.Appearance.ForeColor = Color.FromArgb(127, 29, 29);
            e.HighPriority = true;
        };
    }
}
