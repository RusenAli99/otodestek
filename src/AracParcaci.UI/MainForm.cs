using AracParcaci.UI.Kontroller;
using AracParcaci.UI.Yardimcilar;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Microsoft.Extensions.DependencyInjection;

namespace AracParcaci.UI;

public class MainForm : XtraForm
{
    private readonly XtraTabControl _sekme = new() { Dock = DockStyle.Fill };
    private readonly List<IGridKaynagi> _ekranlar = new();
    private readonly List<MenuSatiri> _menu = new();
    private readonly Label _durum;
    private readonly Font _logoFont = new("Segoe UI Semibold", 16F);
    private readonly Font _kucukFont = new("Segoe UI", 8.75F);

    public MainForm(IServiceProvider hizmetler)
    {
        Text = "OtoDestek";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1180, 720);
        BackColor = Gorunum.Zemin;

        var yan = new Panel { Width = 228, BackColor = Gorunum.Yan };
        yan.Paint += YanCiz;

        var durumSerit = new Panel { Height = 32, BackColor = Gorunum.Kagit };
        durumSerit.Paint += (_, e) => e.Graphics.DrawLine(new Pen(Gorunum.Cizgi), 0, 0, durumSerit.Width, 0);
        _durum = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Hazır",
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            ForeColor = Gorunum.Soluk,
            BackColor = Gorunum.Kagit,
            Font = new Font("Segoe UI", 9F)
        };
        durumSerit.Controls.Add(_durum);

        yan.Dock = DockStyle.Left;
        durumSerit.Dock = DockStyle.Bottom;
        var icerik = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Gorunum.Zemin,
            Padding = new Padding(16, 12, 16, 8)
        };
        _sekme.ShowTabHeader = DefaultBoolean.False;
        _sekme.BorderStyle = BorderStyles.NoBorder;
        _sekme.BorderStylePage = BorderStyles.NoBorder;
        icerik.Controls.Add(_sekme);

        var panel = hizmetler.GetRequiredService<Interfaces.IDashboardServisi>();
        var parca = hizmetler.GetRequiredService<Interfaces.IParcaServisi>();
        var stok = hizmetler.GetRequiredService<Interfaces.IStokServisi>();
        var cari = hizmetler.GetRequiredService<Interfaces.ICariServisi>();
        var ai = hizmetler.GetRequiredService<Interfaces.IYapayZekaAsistani>();

        var gosterge = new DashboardControl(panel);
        var iskelet = new AracSecimControl(parca);
        var katalog = new ParcaKatalogControl(parca);
        var hareket = new HareketControl(stok, parca, cari);
        var zeka = new YapayZekaControl(ai, parca, cari);
        katalog.VeriDegisti += (_, _) => HepsiniYenile();
        hareket.VeriDegisti += (_, _) => HepsiniYenile();
        iskelet.KatalogaGit += (_, kod) =>
        {
            Sekme(2);
            katalog.DisaridanAra(kod);
        };

        Ekle("Gösterge", gosterge);
        Ekle("Araçtan seç", iskelet);
        Ekle("Katalog", katalog);
        Ekle("Alış / satış", hareket);
        Ekle("Yapay zeka", zeka);

        var y = 98;
        for (var i = 0; i < _sekme.TabPages.Count; i++)
        {
            var indeks = i;
            var satir = new MenuSatiri(_sekme.TabPages[i].Text) { Location = new Point(10, y), Size = new Size(208, 40) };
            satir.Click += (_, _) => Sekme(indeks);
            yan.Controls.Add(satir);
            _menu.Add(satir);
            y += 46;
        }

        var alt = new Panel { Dock = DockStyle.Bottom, Height = 148, BackColor = Gorunum.Yan };
        alt.Paint += (_, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(48, 56, 68)), 16, 0, alt.Width - 16, 0);
        alt.Controls.Add(AltButon("Yenile", 16, HepsiniYenile));
        alt.Controls.Add(AltButon("Excel", 58, () => DisaAktarma.Excel(AktifGrid(), this)));
        alt.Controls.Add(AltButon("PDF", 100, () => DisaAktarma.Pdf(AktifGrid(), this)));
        yan.Controls.Add(alt);

        Controls.Add(icerik);
        Controls.Add(yan);
        Controls.Add(durumSerit);
        Sekme(1);
    }

    private void YanCiz(object? sender, PaintEventArgs e)
    {
        TextRenderer.DrawText(e.Graphics, "OTODESTEK", _logoFont, new Rectangle(20, 20, 190, 30), Color.White, TextFormatFlags.Left);
        TextRenderer.DrawText(e.Graphics, "Yedek parça tezgahı", _kucukFont, new Rectangle(22, 50, 180, 18), Gorunum.YanYazi, TextFormatFlags.Left);
        using var bakir = new SolidBrush(Gorunum.Bakir);
        e.Graphics.FillRectangle(bakir, 22, 76, 28, 3);
    }

    private static MenuSatiri AltButon(string yazi, int y, Action tik)
    {
        var satir = new MenuSatiri(yazi) { Location = new Point(10, y), Size = new Size(208, 36), Ikincil = true };
        satir.Click += (_, _) => tik();
        return satir;
    }

    private void Ekle(string baslik, XtraUserControl kontrol)
    {
        var sayfa = new XtraTabPage { Text = baslik };
        kontrol.Dock = DockStyle.Fill;
        sayfa.Controls.Add(kontrol);
        _sekme.TabPages.Add(sayfa);
        if (kontrol is IGridKaynagi kaynak)
            _ekranlar.Add(kaynak);
    }

    private void Sekme(int indeks)
    {
        if (indeks < 0 || indeks >= _sekme.TabPages.Count)
            return;
        _sekme.SelectedTabPageIndex = indeks;
        for (var i = 0; i < _menu.Count; i++)
            _menu[i].Secili = i == indeks;
        DurumYaz();
    }

    private void HepsiniYenile()
    {
        foreach (var ekran in _ekranlar)
        {
            try
            {
                ekran.Yenile();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(this, ex);
            }
        }

        DurumYaz();
    }

    private GridView? AktifGrid()
    {
        var indeks = _sekme.SelectedTabPageIndex;
        return indeks >= 0 && indeks < _ekranlar.Count ? _ekranlar[indeks].RaporGrid : null;
    }

    private void DurumYaz()
    {
        var ad = _sekme.SelectedTabPage?.Text ?? "Hazır";
        _durum.Text = ad + "      " + DateTime.Now.ToString("dd.MM.yyyy  HH:mm");
    }
}

internal sealed class MenuSatiri : Control
{
    private bool _secili;
    private bool _hover;
    private readonly Font _font = new("Segoe UI", 10F);
    private readonly Font _fontKalin = new("Segoe UI Semibold", 10F);

    public bool Ikincil { get; init; }

    public bool Secili
    {
        get => _secili;
        set
        {
            _secili = value;
            Invalidate();
        }
    }

    public MenuSatiri(string yazi)
    {
        Text = yazi;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        BackColor = Gorunum.Yan;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Gorunum.Yan);
        var secili = _secili && !Ikincil;
        if (secili || _hover)
        {
            using var yol = Gorunum.Yuvarlak(new RectangleF(0, 2, Width - 1, Height - 4), 8);
            using var dolgu = new SolidBrush(secili ? Color.FromArgb(38, 48, 62) : Color.FromArgb(30, 37, 48));
            g.FillPath(dolgu, yol);
        }

        if (secili)
        {
            using var bakir = new SolidBrush(Gorunum.Bakir);
            g.FillRectangle(bakir, 0, 10, 3, Height - 20);
        }

        var renk = secili ? Color.White : _hover ? Color.FromArgb(230, 234, 240) : Gorunum.YanYazi;
        TextRenderer.DrawText(
            g,
            Text,
            secili ? _fontKalin : _font,
            new Rectangle(16, 0, Width - 24, Height),
            renk,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }
}
