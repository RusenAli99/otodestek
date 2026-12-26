using System.Drawing.Drawing2D;
using System.Drawing.Text;
using AracParcaci.UI.Yardimcilar;

namespace AracParcaci.UI.Kontroller;

public class AracIskeletControl : Control
{
    private readonly List<(RectangleF Alan, AracBolgesi Bolge)> _vuruslar = new();
    private readonly Font _rozetFont = new("Segoe UI Semibold", 8.5F);
    private readonly Font _listeFont = new("Segoe UI", 10F);
    private readonly Font _altFont = new("Segoe UI", 8.75F);
    private MarkaCizgi _cizgi = MarkaCizgisi.Bul("Volkswagen");
    private string _kasa = "Hatchback";
    private string _baslik = "Bir model seç";
    private AracBolgesi? _secili;
    private AracBolgesi? _hover;

    public event EventHandler<AracBolgesi>? BolgeSecildi;

    public AracIskeletControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Gorunum.Kagit;
        TabStop = true;
    }

    public void Goster(string marka, string kasa, string baslik)
    {
        _cizgi = MarkaCizgisi.Bul(marka);
        _kasa = kasa is "Sedan" or "Van" ? kasa : "Hatchback";
        _baslik = baslik;
        Invalidate();
    }

    public void Sec(AracBolgesi bolge)
    {
        _secili = bolge;
        Invalidate();
        BolgeSecildi?.Invoke(this, bolge);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var bolge = Vurus(e.Location);
        Cursor = bolge == null ? Cursors.Default : Cursors.Hand;
        if (bolge?.Ad == _hover?.Ad)
            return;
        _hover = bolge;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = null;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        var bolge = Vurus(e.Location);
        if (bolge != null)
            Sec(bolge);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(Gorunum.Kagit);
        _vuruslar.Clear();

        using (var cerceve = new Pen(Gorunum.Cizgi))
            g.DrawRectangle(cerceve, 0, 0, Width - 1, Height - 1);

        CizListe(g);
        var kutu = AracKutusu();
        CizZemin(g, kutu);
        CizGovde(g, kutu);
        CizPaneller(g, kutu);
        CizCam(g, kutu);
        CizYuz(g, kutu);
        CizTekerlekler(g, kutu);
        CizNumaralar(g, kutu);
        CizAltYazi(g, kutu);
    }

    private void CizListe(Graphics g)
    {
        float satir = Math.Min(48f, Math.Max(32f, (Height - 28f) / AracBolgesi.Tum.Length));
        float y = Math.Max(16f, (Height - satir * AracBolgesi.Tum.Length) / 2f);
        for (var i = 0; i < AracBolgesi.Tum.Length; i++)
        {
            var bolge = AracBolgesi.Tum[i];
            var alan = new RectangleF(10, y, 188, satir - 6);
            var secili = _secili?.Ad == bolge.Ad;
            var hover = _hover?.Ad == bolge.Ad;
            if (secili || hover)
            {
                using var yol = Gorunum.Yuvarlak(alan, 8);
                using var dolgu = new SolidBrush(secili ? Gorunum.BakirSoluk : Gorunum.Zemin);
                g.FillPath(dolgu, yol);
            }

            CizRozet(g, alan.X + 16, alan.Y + alan.Height / 2f, 22, (i + 1).ToString(), secili);
            TextRenderer.DrawText(
                g,
                bolge.Ad,
                _listeFont,
                new Rectangle((int)alan.X + 34, (int)alan.Y, 146, (int)alan.Height),
                secili ? Gorunum.Bakir : Gorunum.Murekkep,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            _vuruslar.Add((alan, bolge));
            y += satir;
        }
    }

    private void CizZemin(Graphics g, RectangleF kutu)
    {
        var on = TekerMerkez(kutu, 0);
        var arka = TekerMerkez(kutu, 1);
        float r = TekerYaricap(kutu);
        float yer = on.Y + r * 0.82f;
        using var golge = new SolidBrush(Color.FromArgb(22, 24, 32, 44));
        g.FillEllipse(golge, on.X - r * 1.4f, yer, arka.X - on.X + r * 2.8f, 14);
        using var cizgi = new Pen(Color.FromArgb(40, Gorunum.Soluk), 1f);
        g.DrawLine(cizgi, kutu.X + 8, yer + 10, kutu.Right - 8, yer + 10);
    }

    private void CizGovde(Graphics g, RectangleF kutu)
    {
        var noktalar = GovdeNoktalari().Select(p => Nokta(kutu, Morf(p))).ToArray();
        using var yol = new GraphicsPath();
        yol.AddClosedCurve(noktalar, 0.18f);
        using var dolgu = new SolidBrush(Color.FromArgb(252, 252, 253));
        using var kalem = new Pen(Gorunum.Murekkep, 2.15f) { LineJoin = LineJoin.Round };
        g.FillPath(dolgu, yol);
        g.DrawPath(kalem, yol);
        _govdeSinir = yol.GetBounds();
    }

    private void CizPaneller(Graphics g, RectangleF kutu)
    {
        using var panel = new Pen(Color.FromArgb(150, Gorunum.Murekkep), 1.15f);
        using var iskelet = new Pen(Color.FromArgb(120, Gorunum.Soluk), 1.2f) { DashStyle = DashStyle.Dash };

        if (_kasa == "Van")
        {
            g.DrawLine(panel, Nokta(kutu, Morf(0.18f, 0.46f)), Nokta(kutu, Morf(0.30f, 0.18f)));
            g.DrawRectangle(panel, Dikdortgen(kutu, 0.46f, 0.22f, 0.34f, 0.42f));
            g.DrawLine(iskelet, Nokta(kutu, Morf(0.16f, 0.68f)), Nokta(kutu, Morf(0.88f, 0.70f)));
        }
        else if (_kasa == "Sedan")
        {
            g.DrawLine(panel, Nokta(kutu, Morf(0.12f, 0.46f)), Nokta(kutu, Morf(0.40f, 0.41f)));
            g.DrawLine(panel, Nokta(kutu, Morf(0.50f, 0.24f)), Nokta(kutu, Morf(0.50f, 0.68f)));
            g.DrawLine(panel, Nokta(kutu, Morf(0.66f, 0.22f)), Nokta(kutu, Morf(0.66f, 0.68f)));
            g.DrawLine(panel, Nokta(kutu, Morf(0.42f, 0.40f)), Nokta(kutu, Morf(0.72f, 0.32f)));
            g.DrawLine(iskelet, Nokta(kutu, Morf(0.16f, 0.66f)), Nokta(kutu, Morf(0.90f, 0.67f)));
        }
        else
        {
            g.DrawLine(panel, Nokta(kutu, Morf(0.12f, 0.46f)), Nokta(kutu, Morf(0.38f, 0.42f)));
            g.DrawLine(panel, Nokta(kutu, Morf(0.58f, 0.22f)), Nokta(kutu, Morf(0.58f, 0.68f)));
            g.DrawLine(panel, Nokta(kutu, Morf(0.42f, 0.40f)), Nokta(kutu, Morf(0.80f, 0.38f)));
            g.DrawLine(iskelet, Nokta(kutu, Morf(0.16f, 0.66f)), Nokta(kutu, Morf(0.84f, 0.67f)));
        }

        var on = TekerMerkez(kutu, 0);
        var kule = Nokta(kutu, Morf(_kasa == "Van" ? new PointF(0.22f, 0.52f) : new PointF(0.24f, 0.56f)));
        var salincak = Nokta(kutu, Morf(new PointF(0.38f, 0.66f)));
        using var askam = new Pen(Gorunum.Murekkep, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLine(askam, kule, on);
        g.DrawLine(askam, salincak, on);

        var motor = Dikdortgen(kutu, _kasa == "Van" ? 0.10f : 0.16f, _kasa == "Van" ? 0.50f : 0.46f, 0.13f, 0.12f);
        g.DrawRectangle(panel, Rectangle.Round(motor));
        g.DrawLine(panel, motor.Left + 3, motor.Top + motor.Height * 0.35f, motor.Right - 3, motor.Top + motor.Height * 0.35f);
        g.DrawLine(panel, motor.Left + 3, motor.Top + motor.Height * 0.65f, motor.Right - 3, motor.Top + motor.Height * 0.65f);
    }

    private void CizCam(Graphics g, RectangleF kutu)
    {
        using var dolgu = new SolidBrush(Gorunum.Cam);
        using var kalem = new Pen(Gorunum.Murekkep, 1.25f);
        foreach (var grup in CamGruplari())
        {
            var noktalar = grup.Select(p => Nokta(kutu, Morf(p))).ToArray();
            using var yol = new GraphicsPath();
            yol.AddClosedCurve(noktalar, 0.12f);
            g.FillPath(dolgu, yol);
            g.DrawPath(kalem, yol);
        }
    }

    private RectangleF _govdeSinir;

    private void CizYuz(Graphics g, RectangleF kutu)
    {
        float u = Math.Max(10f, kutu.Width * 0.016f);
        float v = Math.Max(8f, kutu.Height * 0.045f);
        var sinir = _govdeSinir.IsEmpty ? kutu : _govdeSinir;
        var izgara = new RectangleF(sinir.Left + 3, sinir.Top + sinir.Height * 0.46f, u * 2.2f, v * 1.8f);
        using var vurgu = new SolidBrush(_cizgi.Vurgu);
        using var kalem = new Pen(Gorunum.Murekkep, 1.2f);
        using var cam = new SolidBrush(Color.FromArgb(236, 240, 244));

        switch (_cizgi.Izgara)
        {
            case 1:
                PointF[] baklava =
                [
                    new(izgara.X + izgara.Width / 2f, izgara.Y - 2),
                    new(izgara.Right + 4, izgara.Y + izgara.Height / 2f),
                    new(izgara.X + izgara.Width / 2f, izgara.Bottom + 2),
                    new(izgara.X - 2, izgara.Y + izgara.Height / 2f)
                ];
                g.FillPolygon(vurgu, baklava);
                g.DrawPolygon(kalem, baklava);
                break;
            case 2:
                PointF[] yamuk =
                [
                    new(izgara.X + 4, izgara.Y),
                    new(izgara.Right - 2, izgara.Y),
                    new(izgara.Right + 3, izgara.Bottom),
                    new(izgara.X - 2, izgara.Bottom)
                ];
                g.FillPolygon(vurgu, yamuk);
                g.DrawPolygon(kalem, yamuk);
                break;
            case 3:
                PointF[] altigen =
                [
                    new(izgara.X + izgara.Width * 0.28f, izgara.Y),
                    new(izgara.Right - izgara.Width * 0.1f, izgara.Y + izgara.Height * 0.18f),
                    new(izgara.Right, izgara.Y + izgara.Height * 0.62f),
                    new(izgara.X + izgara.Width * 0.62f, izgara.Bottom),
                    new(izgara.X + izgara.Width * 0.12f, izgara.Bottom - 2),
                    new(izgara.X, izgara.Y + izgara.Height * 0.35f)
                ];
                g.FillPolygon(vurgu, altigen);
                g.DrawPolygon(kalem, altigen);
                break;
            default:
                using (var slot = Gorunum.Yuvarlak(izgara, 3))
                {
                    g.FillPath(vurgu, slot);
                    g.DrawPath(kalem, slot);
                }

                using (var beyaz = new Pen(Color.White, 1.4f))
                {
                    g.DrawLine(beyaz, izgara.X + 3, izgara.Y + izgara.Height * 0.38f, izgara.Right - 3, izgara.Y + izgara.Height * 0.38f);
                    g.DrawLine(beyaz, izgara.X + 3, izgara.Y + izgara.Height * 0.64f, izgara.Right - 3, izgara.Y + izgara.Height * 0.64f);
                }

                break;
        }

        var far = new RectangleF(izgara.Right + 3, izgara.Y - v * 0.15f, _cizgi.Far == 1 ? u * 3.4f : u * 2.3f, v * 0.95f);
        if (_cizgi.Far == 2)
        {
            PointF[] kama =
            [
                new(far.X, far.Bottom),
                new(far.X + far.Width * 0.2f, far.Y),
                new(far.Right, far.Y + far.Height * 0.35f),
                new(far.Right - 2, far.Bottom)
            ];
            g.FillPolygon(cam, kama);
            g.DrawPolygon(kalem, kama);
        }
        else
        {
            g.FillEllipse(cam, far);
            g.DrawEllipse(kalem, far);
        }

        float lambaY = sinir.Top + sinir.Height * (_kasa == "Van" ? 0.28f : 0.42f);
        var lamba = new RectangleF(sinir.Right - u * 1.35f, lambaY, u * 1.05f, _kasa == "Van" ? v * 2.2f : v * 1.55f);
        using var lambaYol = Gorunum.Yuvarlak(lamba, 3);
        g.FillPath(vurgu, lambaYol);
        g.DrawPath(kalem, lambaYol);
    }

    private void CizTekerlekler(Graphics g, RectangleF kutu)
    {
        CizTeker(g, TekerMerkez(kutu, 0), TekerYaricap(kutu));
        CizTeker(g, TekerMerkez(kutu, 1), TekerYaricap(kutu));
    }

    private void CizTeker(Graphics g, PointF c, float r)
    {
        using var lastik = new SolidBrush(Color.FromArgb(28, 32, 38));
        using var jant = new SolidBrush(Color.FromArgb(248, 249, 251));
        using var kalem = new Pen(Gorunum.Murekkep, 1.6f);
        g.FillEllipse(lastik, c.X - r, c.Y - r, r * 2, r * 2);
        g.DrawEllipse(kalem, c.X - r, c.Y - r, r * 2, r * 2);
        float ic = r * 0.68f;
        g.FillEllipse(jant, c.X - ic, c.Y - ic, ic * 2, ic * 2);
        g.DrawEllipse(kalem, c.X - ic, c.Y - ic, ic * 2, ic * 2);
        float gobek = r * 0.16f;
        using var vurgu = new SolidBrush(_cizgi.Vurgu);
        for (var i = 0; i < 5; i++)
        {
            var aci = -Math.PI / 2 + i * 2 * Math.PI / 5;
            var dis = new PointF(c.X + (float)Math.Cos(aci) * ic * 0.86f, c.Y + (float)Math.Sin(aci) * ic * 0.86f);
            g.DrawLine(kalem, c, dis);
        }

        g.FillEllipse(vurgu, c.X - gobek, c.Y - gobek, gobek * 2, gobek * 2);
    }

    private void CizNumaralar(Graphics g, RectangleF kutu)
    {
        for (var i = 0; i < AracBolgesi.Tum.Length; i++)
        {
            var bolge = AracBolgesi.Tum[i];
            var merkez = Nokta(kutu, Morf(Konum(bolge.Ad)));
            var secili = _secili?.Ad == bolge.Ad;
            CizRozet(g, merkez.X, merkez.Y, secili ? 26 : 22, (i + 1).ToString(), secili);
            _vuruslar.Add((new RectangleF(merkez.X - 16, merkez.Y - 16, 32, 32), bolge));
        }
    }

    private void CizRozet(Graphics g, float cx, float cy, float cap, string no, bool secili)
    {
        var daire = new RectangleF(cx - cap / 2f, cy - cap / 2f, cap, cap);
        using var dolgu = new SolidBrush(secili ? Gorunum.Bakir : Color.White);
        using var kalem = new Pen(secili ? Gorunum.Bakir : Gorunum.Murekkep, 1.45f);
        if (secili)
        {
            using var hale = new SolidBrush(Color.FromArgb(50, Gorunum.Bakir));
            g.FillEllipse(hale, daire.X - 4, daire.Y - 4, daire.Width + 8, daire.Height + 8);
        }

        g.FillEllipse(dolgu, daire);
        g.DrawEllipse(kalem, daire);
        TextRenderer.DrawText(
            g,
            no,
            _rozetFont,
            Rectangle.Round(daire),
            secili ? Color.White : Gorunum.Murekkep,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void CizAltYazi(Graphics g, RectangleF kutu)
    {
        var alan = new Rectangle((int)kutu.X, Height - 28, (int)kutu.Width, 20);
        TextRenderer.DrawText(
            g,
            _baslik,
            _altFont,
            alan,
            Gorunum.Soluk,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
    }

    private RectangleF AracKutusu()
    {
        var sahne = new RectangleF(214, 12, Math.Max(220, Width - 230), Math.Max(160, Height - 48));
        float oran = _kasa switch
        {
            "Sedan" => 2.85f,
            "Van" => 2.05f,
            _ => 2.45f
        };
        var genislik = sahne.Width;
        var yukseklik = genislik / oran;
        if (yukseklik > sahne.Height)
        {
            yukseklik = sahne.Height;
            genislik = yukseklik * oran;
        }

        return new RectangleF(
            sahne.X + (sahne.Width - genislik) / 2f,
            sahne.Y + (sahne.Height - yukseklik) / 2f - 6,
            genislik,
            yukseklik);
    }

    private PointF TekerMerkez(RectangleF kutu, int indeks)
    {
        var ham = _kasa switch
        {
            "Sedan" => indeks == 0 ? new PointF(0.22f, 0.70f) : new PointF(0.72f, 0.70f),
            "Van" => indeks == 0 ? new PointF(0.22f, 0.74f) : new PointF(0.78f, 0.74f),
            _ => indeks == 0 ? new PointF(0.24f, 0.70f) : new PointF(0.76f, 0.70f)
        };
        return Nokta(kutu, Morf(ham));
    }

    private float TekerYaricap(RectangleF kutu)
    {
        float taban = _kasa == "Van" ? 0.095f : 0.112f;
        return taban * _cizgi.Teker * kutu.Height;
    }

    private PointF Konum(string ad)
    {
        return (ad, _kasa) switch
        {
            ("Ön fren", "Van") => new(0.16f, 0.66f),
            ("Ön fren", _) => new(0.16f, 0.60f),
            ("Hava filtresi", "Van") => new(0.14f, 0.40f),
            ("Hava filtresi", _) => new(0.20f, 0.40f),
            ("Motor", "Van") => new(0.22f, 0.56f),
            ("Motor", _) => new(0.30f, 0.50f),
            ("Yağlama", "Van") => new(0.30f, 0.64f),
            ("Yağlama", _) => new(0.40f, 0.58f),
            ("Kabin", "Van") => new(0.60f, 0.30f),
            ("Kabin", "Sedan") => new(0.52f, 0.30f),
            ("Kabin", _) => new(0.64f, 0.30f),
            ("Yürür aksam", _) => new(0.48f, _kasa == "Van" ? 0.70f : 0.64f),
            ("Debriyaj", "Van") => new(0.36f, 0.58f),
            ("Debriyaj", _) => new(0.48f, 0.52f),
            ("Sıvılar", "Van") => new(0.90f, 0.40f),
            ("Sıvılar", _) => new(0.88f, 0.50f),
            _ => new(0.5f, 0.5f)
        };
    }

    private PointF Morf(float x, float y) => Morf(new PointF(x, y));

    private PointF Morf(PointF p)
    {
        float guc = _kasa == "Van" ? 0.4f : 1f;
        float x = p.X;
        float y = p.Y;
        if (x < 0.5f)
            x += _cizgi.Burun * (0.5f - x) * 1.7f * guc;
        if (y < 0.42f)
            y += _cizgi.Tavan * guc;
        if (x > 0.62f)
            x += _cizgi.Kuyruk * ((x - 0.62f) / 0.38f) * guc;
        return new PointF(Math.Clamp(x, 0.02f, 0.98f), Math.Clamp(y, 0.08f, 0.9f));
    }

    private PointF[] GovdeNoktalari() => _kasa switch
    {
        "Sedan" =>
        [
            new(0.05f, 0.60f), new(0.04f, 0.52f), new(0.08f, 0.46f), new(0.18f, 0.435f),
            new(0.34f, 0.42f), new(0.42f, 0.36f), new(0.50f, 0.24f), new(0.58f, 0.19f),
            new(0.66f, 0.185f), new(0.72f, 0.24f), new(0.78f, 0.31f), new(0.90f, 0.325f),
            new(0.96f, 0.40f), new(0.975f, 0.52f), new(0.96f, 0.64f), new(0.88f, 0.685f),
            new(0.70f, 0.71f), new(0.46f, 0.715f), new(0.26f, 0.69f), new(0.12f, 0.65f)
        ],
        "Van" =>
        [
            new(0.05f, 0.64f), new(0.045f, 0.52f), new(0.09f, 0.46f), new(0.18f, 0.42f),
            new(0.26f, 0.26f), new(0.34f, 0.15f), new(0.42f, 0.125f), new(0.88f, 0.12f),
            new(0.95f, 0.16f), new(0.975f, 0.28f), new(0.985f, 0.48f), new(0.98f, 0.66f),
            new(0.94f, 0.73f), new(0.72f, 0.75f), new(0.42f, 0.745f), new(0.18f, 0.70f),
            new(0.07f, 0.66f)
        ],
        _ =>
        [
            new(0.05f, 0.60f), new(0.04f, 0.52f), new(0.08f, 0.46f), new(0.18f, 0.435f),
            new(0.32f, 0.42f), new(0.40f, 0.36f), new(0.48f, 0.24f), new(0.56f, 0.19f),
            new(0.70f, 0.18f), new(0.78f, 0.22f), new(0.86f, 0.34f), new(0.93f, 0.48f),
            new(0.945f, 0.58f), new(0.92f, 0.66f), new(0.80f, 0.695f), new(0.58f, 0.715f),
            new(0.36f, 0.70f), new(0.18f, 0.66f), new(0.08f, 0.63f)
        ]
    };

    private PointF[][] CamGruplari() => _kasa switch
    {
        "Sedan" =>
        [
            [new(0.44f, 0.36f), new(0.52f, 0.23f), new(0.64f, 0.21f), new(0.66f, 0.34f), new(0.48f, 0.40f)],
            [new(0.68f, 0.33f), new(0.70f, 0.24f), new(0.75f, 0.30f), new(0.74f, 0.35f)]
        ],
        "Van" =>
        [
            [new(0.22f, 0.40f), new(0.30f, 0.20f), new(0.40f, 0.16f), new(0.40f, 0.40f)],
            [new(0.48f, 0.20f), new(0.78f, 0.185f), new(0.78f, 0.40f), new(0.48f, 0.40f)]
        ],
        _ =>
        [
            [new(0.43f, 0.36f), new(0.51f, 0.23f), new(0.70f, 0.21f), new(0.78f, 0.28f), new(0.72f, 0.40f), new(0.46f, 0.42f)]
        ]
    };

    private AracBolgesi? Vurus(Point nokta)
    {
        for (var i = _vuruslar.Count - 1; i >= 0; i--)
        {
            if (_vuruslar[i].Alan.Contains(nokta))
                return _vuruslar[i].Bolge;
        }

        return null;
    }

    private static PointF Nokta(RectangleF kutu, PointF oran) =>
        new(kutu.X + oran.X * kutu.Width, kutu.Y + oran.Y * kutu.Height);

    private RectangleF Dikdortgen(RectangleF kutu, float x, float y, float w, float h)
    {
        var a = Nokta(kutu, Morf(new PointF(x, y)));
        var b = Nokta(kutu, Morf(new PointF(x + w, y + h)));
        return RectangleF.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
    }
}
