using System.Drawing.Drawing2D;
using AracParcaci.Interfaces;
using AracParcaci.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracParcaci.UI.Kontroller;

public class AracSecimControl : XtraUserControl, IGridKaynagi
{
    private readonly IParcaServisi _servis;
    private readonly AracIskeletControl _iskelet = new() { Dock = DockStyle.Fill };
    private readonly FlowLayoutPanel _akis = new()
    {
        Dock = DockStyle.Fill,
        WrapContents = false,
        AutoScroll = true,
        FlowDirection = FlowDirection.LeftToRight,
        Padding = new Padding(12, 12, 8, 0),
        BackColor = Gorunum.Kagit
    };
    private readonly LookUpEdit _model = new();
    private readonly LabelControl _kasaRozeti = new();
    private readonly List<MarkaKart> _kartlar = new();
    private readonly GridView _view;
    private readonly LabelControl _baslik;
    private readonly LabelControl _aciklama;
    private List<ModelSecim> _modeller = new();
    private List<ParcaListeSatiri> _tum = new();
    private AracBolgesi? _secili;
    private int _markaId;
    private int _modelId;
    private string _markaAd = string.Empty;
    private bool _dolduruluyor;

    public GridView? RaporGrid => _view;
    public event EventHandler<string>? KatalogaGit;

    public AracSecimControl(IParcaServisi servis)
    {
        _servis = servis;
        Dock = DockStyle.Fill;
        BackColor = Gorunum.Zemin;

        var ust = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Gorunum.Zemin };
        ust.Paint += (_, e) =>
        {
            TextRenderer.DrawText(e.Graphics, "Araçtan parça seç", new Font("Segoe UI Semibold", 16F), new Point(2, 4), Gorunum.Murekkep);
            TextRenderer.DrawText(e.Graphics, "Marka iskeleti değiştirir. Numaraya tıkla, sağda yalnız o araca uyan parçalar gelsin.", new Font("Segoe UI", 9.25F), new Point(4, 34), Gorunum.Soluk);
        };

        var cubuk = new PanelControl { Dock = DockStyle.Top, Height = 108 };
        Gorunum.Yuzey(cubuk);
        cubuk.BorderStyle = BorderStyles.Simple;
        cubuk.Appearance.BorderColor = Gorunum.Cizgi;
        cubuk.Appearance.Options.UseBorderColor = true;

        var modelSatir = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Gorunum.Kagit };
        var modelEtiket = new LabelControl { Text = "Model", Location = new Point(14, 16) };
        modelEtiket.Appearance.ForeColor = Gorunum.Soluk;
        modelEtiket.Appearance.Options.UseForeColor = true;
        _model.Location = new Point(68, 10);
        _model.Width = 460;
        _model.Properties.NullText = "Model seçin";
        _model.Properties.ShowHeader = false;
        _model.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
        _model.Properties.DropDownRows = 10;
        _kasaRozeti.Location = new Point(544, 14);
        _kasaRozeti.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
        _kasaRozeti.Appearance.ForeColor = Gorunum.Bakir;
        _kasaRozeti.Appearance.Options.UseFont = true;
        _kasaRozeti.Appearance.Options.UseForeColor = true;
        _kasaRozeti.Text = "Kasa";
        modelSatir.Controls.Add(modelEtiket);
        modelSatir.Controls.Add(_model);
        modelSatir.Controls.Add(_kasaRozeti);
        _model.EditValueChanged += (_, _) =>
        {
            if (!_dolduruluyor)
                ModeliUygula();
        };

        cubuk.Controls.Add(_akis);
        cubuk.Controls.Add(modelSatir);

        var govde = new Panel { Dock = DockStyle.Fill, BackColor = Gorunum.Zemin };
        var sol = new Panel { Dock = DockStyle.Left, BackColor = Gorunum.Zemin };
        sol.Controls.Add(_iskelet);

        var sag = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(14, 4, 14, 8) };
        Gorunum.Yuzey(sag);
        sag.BorderStyle = BorderStyles.Simple;
        sag.Appearance.BorderColor = Gorunum.Cizgi;
        sag.Appearance.Options.UseBorderColor = true;

        var bilgi = new PanelControl { Dock = DockStyle.Top, Height = 70 };
        Gorunum.Yuzey(bilgi);
        _baslik = new LabelControl
        {
            Text = "Bir bölge seç",
            Dock = DockStyle.Top,
            Padding = new Padding(2, 8, 8, 0),
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        _baslik.Appearance.Font = new Font("Segoe UI Semibold", 14F);
        _baslik.Appearance.ForeColor = Gorunum.Murekkep;
        _baslik.Appearance.Options.UseFont = true;
        _baslik.Appearance.Options.UseForeColor = true;
        _aciklama = new LabelControl
        {
            Text = "Soldaki numaraya veya listedeki ada tıkla.",
            Dock = DockStyle.Top,
            Padding = new Padding(2, 2, 8, 4),
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        _aciklama.Appearance.ForeColor = Gorunum.Soluk;
        _aciklama.Appearance.Options.UseForeColor = true;
        _aciklama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        bilgi.Controls.Add(_aciklama);
        bilgi.Controls.Add(_baslik);

        var alt = new Panel { Dock = DockStyle.Bottom, Height = 52, BackColor = Gorunum.Kagit };
        var katalog = new SimpleButton { Text = "Katalogda aç", Width = 150, Height = 34 };
        katalog.LookAndFeel.UseDefaultLookAndFeel = false;
        katalog.LookAndFeel.Style = LookAndFeelStyle.Flat;
        katalog.Appearance.BackColor = Gorunum.Bakir;
        katalog.Appearance.ForeColor = Color.White;
        katalog.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
        katalog.Appearance.Options.UseBackColor = true;
        katalog.Appearance.Options.UseForeColor = true;
        katalog.Appearance.Options.UseFont = true;
        katalog.Click += (_, _) => KatalogaGonder();
        alt.Controls.Add(katalog);
        alt.Resize += (_, _) => katalog.Location = new Point(Math.Max(0, alt.Width - katalog.Width), 8);

        var grid = new GridControl { Dock = DockStyle.Fill };
        _view = GridYardimcisi.Hazirla(grid);
        _view.OptionsView.ColumnAutoWidth = true;
        GridYardimcisi.KritikVurgula(_view);
        _view.DoubleClick += (_, _) =>
        {
            var bilgiVurus = _view.CalcHitInfo(_view.GridControl.PointToClient(Cursor.Position));
            if (bilgiVurus.InRow && bilgiVurus.RowHandle >= 0)
                KatalogaGonder();
        };

        sag.Controls.Add(grid);
        sag.Controls.Add(alt);
        sag.Controls.Add(bilgi);

        var araDikey = new Panel { Dock = DockStyle.Left, Width = 12, BackColor = Gorunum.Zemin };
        govde.Controls.Add(sag);
        govde.Controls.Add(araDikey);
        govde.Controls.Add(sol);
        govde.Resize += (_, _) =>
        {
            var hedef = (int)(govde.ClientSize.Width * 0.60);
            sol.Width = Math.Clamp(hedef, 520, Math.Max(520, govde.ClientSize.Width - 360));
        };

        var ara = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Gorunum.Zemin };
        Controls.Add(govde);
        Controls.Add(ara);
        Controls.Add(cubuk);
        Controls.Add(ust);

        _iskelet.BolgeSecildi += (_, bolge) => BolgeyiGoster(bolge);
        Load += (_, _) => Yenile();
    }

    public void Yenile()
    {
        try
        {
            var oncekiMarka = _markaId;
            var oncekiModel = _modelId;
            MarkaSeridiniKur();
            if (oncekiMarka <= 0)
                return;

            var marka = _servis.MarkalariGetir().FirstOrDefault(m => m.Id == oncekiMarka);
            if (marka == null)
                return;

            MarkaSec(marka.Id, marka.Ad);
            if (oncekiModel > 0 && _modeller.Any(m => m.Id == oncekiModel))
            {
                _dolduruluyor = true;
                _model.EditValue = oncekiModel;
                _dolduruluyor = false;
                ModeliUygula();
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void MarkaSeridiniKur()
    {
        var markalar = _servis.MarkalariGetir();
        _akis.SuspendLayout();
        _akis.Controls.Clear();
        _kartlar.Clear();
        foreach (var marka in markalar)
        {
            var kart = new MarkaKart(marka.Ad, MarkaCizgisi.Bul(marka.Ad).Vurgu)
            {
                Width = 136,
                Height = 36,
                Margin = new Padding(0, 0, 8, 0)
            };
            var id = marka.Id;
            var ad = marka.Ad;
            kart.Click += (_, _) => MarkaSec(id, ad);
            _akis.Controls.Add(kart);
            _kartlar.Add(kart);
        }

        _akis.ResumeLayout();
        var tercih = markalar.FirstOrDefault(m => m.Ad == "Volkswagen") ?? markalar.FirstOrDefault();
        if (tercih != null)
            MarkaSec(tercih.Id, tercih.Ad);
    }

    private void MarkaSec(int id, string ad)
    {
        _markaId = id;
        _markaAd = ad;
        foreach (var kart in _kartlar)
            kart.Secili = kart.Ad == ad;

        _dolduruluyor = true;
        _modeller = _servis.ModelleriGetir(id);
        _model.Properties.DataSource = _modeller;
        _model.Properties.DisplayMember = "Gorunen";
        _model.Properties.ValueMember = "Id";
        if (_model.Properties.Columns.Count == 0)
            _model.Properties.Columns.Add(new LookUpColumnInfo("Gorunen", "Model"));
        var varsayilan = _modeller.FirstOrDefault(m => m.Gorunen.Contains("Golf", StringComparison.CurrentCultureIgnoreCase))
            ?? _modeller.FirstOrDefault();
        _model.EditValue = varsayilan?.Id;
        _dolduruluyor = false;
        ModeliUygula();
    }

    private void ModeliUygula()
    {
        _modelId = _model.EditValue is int id ? id : 0;
        var model = _modeller.FirstOrDefault(m => m.Id == _modelId);
        if (model == null)
        {
            _kasaRozeti.Text = "Model yok";
            _iskelet.Goster(_markaAd, "Hatchback", _markaAd);
            _tum = new();
            BolgeyiGoster(_secili ?? AracBolgesi.Tum[0]);
            return;
        }

        _kasaRozeti.Text = model.KasaTipi + "    ·    " + model.MotorKodu;
        _iskelet.Goster(_markaAd, string.IsNullOrWhiteSpace(model.KasaTipi) ? "Hatchback" : model.KasaTipi, model.Gorunen);
        ParcalariGetir();
    }

    private void ParcalariGetir()
    {
        _tum = _servis.Listele(new ParcaFiltre
        {
            MarkaId = _markaId > 0 ? _markaId : null,
            AracModelId = _modelId > 0 ? _modelId : null
        });
        if (_secili == null)
            _iskelet.Sec(AracBolgesi.Tum[0]);
        else
            BolgeyiGoster(_secili);
    }

    private void BolgeyiGoster(AracBolgesi bolge)
    {
        _secili = bolge;
        var liste = _tum.Where(p => Uyar(p, bolge)).OrderBy(p => p.Ad).ThenBy(p => p.ParcaKodu).ToList();
        _baslik.Text = bolge.Ad;
        _aciklama.Text = liste.Count == 0
            ? bolge.Aciklama + "  Bu araçta bu bölgede kayıtlı parça yok."
            : bolge.Aciklama + "  " + liste.Count + " parça, seçili modele uyumlu.";
        _view.GridControl.DataSource = liste;
        GridYardimcisi.Basliklar(_view, new Dictionary<string, string>
        {
            ["ParcaKodu"] = "Kod",
            ["ParcaTipi"] = "Tip",
            ["Ad"] = "Parça",
            ["RafKonumu"] = "Raf",
            ["StokAdedi"] = "Stok",
            ["SatisFiyati"] = "Satış",
            ["EkBilgi"] = "Ek bilgi"
        });
        GridYardimcisi.Para(_view, "SatisFiyati");
    }

    private void KatalogaGonder()
    {
        if (_view.GetFocusedRow() is ParcaListeSatiri satir)
            KatalogaGit?.Invoke(this, satir.ParcaKodu);
        else
            Mesaj.Uyari(FindForm(), "Kataloğa gitmek için listeden bir parça seç.");
    }

    private static bool Uyar(ParcaListeSatiri parca, AracBolgesi bolge)
    {
        foreach (var kelime in bolge.Kelimeler)
        {
            if (parca.Ad.Contains(kelime, StringComparison.CurrentCultureIgnoreCase))
                return true;
        }

        return false;
    }
}

internal sealed class MarkaKart : Control
{
    private bool _secili;
    private bool _hover;

    public string Ad { get; }
    public Color Pip { get; }

    public bool Secili
    {
        get => _secili;
        set
        {
            _secili = value;
            Invalidate();
        }
    }

    public MarkaKart(string ad, Color pip)
    {
        Ad = ad;
        Pip = pip;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Semibold", 9F);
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
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var yol = Gorunum.Yuvarlak(alan, 8);
        using var dolgu = new SolidBrush(_secili ? Gorunum.BakirSoluk : _hover ? Gorunum.Zemin : Gorunum.Kagit);
        using var kalem = new Pen(_secili ? Gorunum.Bakir : Gorunum.Cizgi, _secili ? 1.6f : 1f);
        g.FillPath(dolgu, yol);
        g.DrawPath(kalem, yol);
        using var pip = new SolidBrush(Pip);
        g.FillEllipse(pip, 12, (Height - 8) / 2f, 8, 8);
        TextRenderer.DrawText(
            g,
            Ad,
            Font,
            new Rectangle(26, 0, Width - 32, Height),
            Gorunum.Murekkep,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }
}
