using AracParcaci.Interfaces;
using AracParcaci.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracParcaci.UI.Kontroller;

public class DashboardControl : XtraUserControl, IGridKaynagi
{
    private readonly IDashboardServisi _servis;
    private readonly GridView _view;
    private readonly LabelControl _parcaCesidi;
    private readonly LabelControl _toplamStok;
    private readonly LabelControl _kritik;
    private readonly LabelControl _bugun;
    private readonly LabelControl _maliyet;
    private readonly LabelControl _satisDegeri;
    private readonly LabelControl _alacak;
    private readonly LabelControl _borc;

    public GridView? RaporGrid => _view;

    public DashboardControl(IDashboardServisi servis)
    {
        _servis = servis;
        Dock = DockStyle.Fill;
        BackColor = Yardimcilar.Gorunum.Zemin;

        var serit = new PanelControl { Dock = DockStyle.Top, Height = 64 };
        Yardimcilar.Gorunum.Yuzey(serit);
        var baslik = new LabelControl { Text = "Tezgah özeti", Location = new Point(16, 8) };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 14F);
        baslik.Appearance.ForeColor = Yardimcilar.Gorunum.Murekkep;
        baslik.Appearance.Options.UseFont = true;
        baslik.Appearance.Options.UseForeColor = true;
        var aciklama = new LabelControl
        {
            Text = "Kritik stok sınırındaki parçalar kırmızı satırla gösterilir.",
            Location = new Point(16, 34)
        };
        aciklama.Appearance.ForeColor = Yardimcilar.Gorunum.Soluk;
        aciklama.Appearance.Options.UseForeColor = true;
        var yenile = new SimpleButton { Text = "Yenile", Width = 100, Height = 28 };
        serit.Controls.Add(baslik);
        serit.Controls.Add(aciklama);
        serit.Controls.Add(yenile);
        serit.Resize += (_, _) => yenile.Location = new Point(serit.ClientSize.Width - 112, 8);
        yenile.Click += (_, _) => Yenile();

        var kartlar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 196,
            ColumnCount = 4,
            RowCount = 2,
            Padding = new Padding(0, 8, 0, 4),
            BackColor = Yardimcilar.Gorunum.Zemin
        };
        for (var i = 0; i < 4; i++)
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var yazi = Yardimcilar.Gorunum.Murekkep;
        var cizgi = Yardimcilar.Gorunum.Cizgi;
        var vurgu = Yardimcilar.Gorunum.Bakir;
        _parcaCesidi = Kart(kartlar, 0, 0, "Parça çeşidi", yazi, cizgi);
        _toplamStok = Kart(kartlar, 1, 0, "Toplam stok adedi", yazi, cizgi);
        _kritik = Kart(kartlar, 2, 0, "Kritik stok", vurgu, vurgu);
        _bugun = Kart(kartlar, 3, 0, "Bugünkü işlem", yazi, cizgi);
        _maliyet = Kart(kartlar, 0, 1, "Stok maliyeti", yazi, cizgi);
        _satisDegeri = Kart(kartlar, 1, 1, "Stok satış değeri", yazi, cizgi);
        _alacak = Kart(kartlar, 2, 1, "Müşteri / servis alacağı", yazi, cizgi);
        _borc = Kart(kartlar, 3, 1, "Tedarikçi borcu", yazi, cizgi);

        var grid = new GridControl { Dock = DockStyle.Fill };
        _view = GridYardimcisi.Hazirla(grid);
        GridYardimcisi.KritikVurgula(_view);

        Controls.Add(grid);
        Controls.Add(kartlar);
        Controls.Add(serit);
        Load += (_, _) => Yenile();
    }

    public void Yenile()
    {
        try
        {
            var ozet = _servis.OzetGetir();
            _parcaCesidi.Text = ozet.ParcaCesidi.ToString("n0");
            _toplamStok.Text = ozet.ToplamStokAdedi.ToString("n0");
            _kritik.Text = ozet.KritikStokSayisi.ToString("n0");
            _bugun.Text = ozet.BugunkuIslem.ToString("n0");
            _maliyet.Text = ozet.StokMaliyetTutari.ToString("n2") + " TL";
            _satisDegeri.Text = ozet.StokSatisTutari.ToString("n2") + " TL";
            _alacak.Text = ozet.MusteriAlacak.ToString("n2") + " TL";
            _borc.Text = ozet.TedarikciBorc.ToString("n2") + " TL";
            _view.GridControl.DataSource = ozet.KritikParcalar;
            GridYardimcisi.Basliklar(_view, new Dictionary<string, string>
            {
                ["ParcaKodu"] = "Parça Kodu",
                ["ParcaTipi"] = "Tip",
                ["Ad"] = "Parça",
                ["RafKonumu"] = "Raf",
                ["StokAdedi"] = "Stok",
                ["KritikStokSiniri"] = "Kritik Sınır",
                ["AlisFiyati"] = "Alış",
                ["SatisFiyati"] = "Satış",
                ["GarantiAy"] = "Garanti (ay)",
                ["EkBilgi"] = "Ek Bilgi"
            });
            GridYardimcisi.Para(_view, "AlisFiyati", "SatisFiyati");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private static LabelControl Kart(TableLayoutPanel tablo, int kolon, int satir, string baslik, Color renk, Color seritRenk)
    {
        var kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 12) };
        Yardimcilar.Gorunum.Yuzey(kart);
        kart.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        kart.Appearance.BorderColor = Yardimcilar.Gorunum.Cizgi;
        kart.Appearance.Options.UseBorderColor = true;
        var serit = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = seritRenk };
        var yazi = new LabelControl
        {
            Text = baslik,
            Dock = DockStyle.Top,
            Padding = new Padding(14, 10, 8, 0),
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        yazi.Appearance.ForeColor = Yardimcilar.Gorunum.Soluk;
        yazi.Appearance.Options.UseForeColor = true;
        var deger = new LabelControl
        {
            Text = "0",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Padding = new Padding(14, 2, 8, 8)
        };
        deger.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        deger.Appearance.ForeColor = renk;
        deger.Appearance.Options.UseFont = true;
        deger.Appearance.Options.UseForeColor = true;
        kart.Controls.Add(deger);
        kart.Controls.Add(yazi);
        kart.Controls.Add(serit);
        tablo.Controls.Add(kart, kolon, satir);
        return deger;
    }
}
