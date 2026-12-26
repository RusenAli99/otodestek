using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AracParcaci.UI.Yardimcilar;

internal static class Gorunum
{
    public static readonly Color Zemin = Color.FromArgb(241, 243, 246);
    public static readonly Color Kagit = Color.White;
    public static readonly Color Murekkep = Color.FromArgb(24, 32, 44);
    public static readonly Color Soluk = Color.FromArgb(98, 108, 122);
    public static readonly Color Bakir = Color.FromArgb(184, 84, 36);
    public static readonly Color BakirSoluk = Color.FromArgb(250, 236, 226);
    public static readonly Color Cizgi = Color.FromArgb(226, 230, 236);
    public static readonly Color Yan = Color.FromArgb(20, 25, 33);
    public static readonly Color YanYazi = Color.FromArgb(176, 186, 198);
    public static readonly Color Cam = Color.FromArgb(214, 228, 232);

    public static void Yuzey(PanelControl panel)
    {
        panel.BorderStyle = BorderStyles.NoBorder;
        panel.Appearance.BackColor = Kagit;
        panel.Appearance.Options.UseBackColor = true;
    }

    public static GraphicsPath Yuvarlak(RectangleF alan, float yaricap)
    {
        var yol = new GraphicsPath();
        var c = Math.Min(yaricap * 2f, Math.Min(alan.Width, alan.Height));
        if (c < 2)
        {
            yol.AddRectangle(alan);
            return yol;
        }

        yol.AddArc(alan.X, alan.Y, c, c, 180, 90);
        yol.AddArc(alan.Right - c, alan.Y, c, c, 270, 90);
        yol.AddArc(alan.Right - c, alan.Bottom - c, c, c, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - c, c, c, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
