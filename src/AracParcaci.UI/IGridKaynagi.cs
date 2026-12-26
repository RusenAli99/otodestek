using DevExpress.XtraGrid.Views.Grid;

namespace AracParcaci.UI;

internal interface IGridKaynagi
{
    GridView? RaporGrid { get; }
    void Yenile();
}
