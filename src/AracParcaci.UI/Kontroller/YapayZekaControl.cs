using System.ComponentModel;
using AracParcaci.Interfaces;
using AracParcaci.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AracParcaci.UI.Kontroller;

public class YapayZekaControl : XtraUserControl, IGridKaynagi
{
    private readonly IYapayZekaAsistani _asistan;
    private readonly IParcaServisi _parcalar;
    private readonly ICariServisi _cariler;
    private readonly MemoEdit _soru = new() { Dock = DockStyle.Fill };
    private readonly MemoEdit _yanit = new() { Dock = DockStyle.Fill };
    private readonly LookUpEdit _parca = new();
    private readonly LookUpEdit _cari = new();
    private readonly SpinEdit _miktar = new();
    private readonly BindingList<SeciliParca> _secilenler = new();
    private GridView _secimView = null!;
    private GridView _gecmisView = null!;
    private readonly LabelControl _mod = new() { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
    private readonly SimpleButton _ara;
    private readonly SimpleButton _teklif;
    private readonly SimpleButton _kritik;

    public GridView? RaporGrid => _gecmisView;

    public YapayZekaControl(IYapayZekaAsistani asistan, IParcaServisi parcalar, ICariServisi cariler)
    {
        _asistan = asistan;
        _parcalar = parcalar;
        _cariler = cariler;
        Dock = DockStyle.Fill;
        BackColor = Gorunum.Zemin;

        _ara = Dugme("Parça ara", 118, true);
        _teklif = Dugme("Teklif metni", 124, true);
        _kritik = Dugme("Kritik stok yorumu", 156, false);
        _ara.Click += async (_, _) => await CalistirAsync("Parça ara", () => _asistan.ParcaAraAsync(_soru.Text));
        _teklif.Click += async (_, _) => await TeklifAsync();
        _kritik.Click += async (_, _) => await CalistirAsync("Kritik stok", () => _asistan.KritikStokYorumuAsync());

        var kok = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Gorunum.Zemin
        };
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 214));
        kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 168));
        kok.Controls.Add(Baslik(), 0, 0);
        kok.Controls.Add(CalismaAlani(), 0, 1);
        kok.Controls.Add(TeklifKarti(), 0, 2);
        kok.Controls.Add(GecmisKarti(), 0, 3);
        Controls.Add(kok);
        Load += (_, _) =>
        {
            Yenile();
            BeginInvoke(SecimKolonlari);
        };
    }

    public void Yenile()
    {
        try
        {
            var parcalar = _parcalar.Listele(new ParcaFiltre());
            _parca.Properties.DataSource = parcalar;
            _parca.Properties.DisplayMember = "Ad";
            _parca.Properties.ValueMember = "Id";
            _parca.Properties.NullText = "Parça seçin";
            if (_parca.Properties.Columns["Ad"] == null)
            {
                _parca.Properties.Columns.Add(new LookUpColumnInfo("ParcaKodu", "Kod", 110));
                _parca.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Parça", 180));
                _parca.Properties.Columns.Add(new LookUpColumnInfo("StokAdedi", "Stok", 50));
            }

            var cariler = _cariler.Listele(null);
            _cari.Properties.DataSource = cariler;
            _cari.Properties.DisplayMember = "Unvan";
            _cari.Properties.ValueMember = "Id";
            _cari.Properties.NullText = "Cari seçilmedi";
            if (_cari.Properties.Columns["Unvan"] == null)
                _cari.Properties.Columns.Add(new LookUpColumnInfo("Unvan", "Cari"));

            SecimKolonlari();

            _gecmisView.GridControl.DataSource = _asistan.SonKayitlariGetir();
            GridYardimcisi.Basliklar(_gecmisView, new Dictionary<string, string>
            {
                ["Tarih"] = "Tarih",
                ["SorguTipi"] = "Tür",
                ["Mod"] = "Mod",
                ["Soru"] = "Soru",
                ["Basarili"] = "Başarılı"
            });
            GridYardimcisi.Tarih(_gecmisView, "Tarih");
            GecmisKolonlariniYay();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private Control Baslik()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Gorunum.Zemin };
        panel.Paint += (_, e) =>
        {
            TextRenderer.DrawText(e.Graphics, "Yapay zeka", new Font("Segoe UI Semibold", 16F), new Point(2, 2), Gorunum.Murekkep);
            TextRenderer.DrawText(e.Graphics, "Parça sor, teklif metni yaz, kritik stoğu yorumlat. Yanıt mağaza kayıtlarına dayanır.", new Font("Segoe UI", 9.25F), new Point(4, 32), Gorunum.Soluk);
        };
        return panel;
    }

    private Control CalismaAlani()
    {
        var alan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Gorunum.Zemin,
            Padding = new Padding(0, 4, 0, 8)
        };
        alan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        alan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        alan.Controls.Add(SoruKarti(), 0, 0);
        alan.Controls.Add(YanitKarti(), 1, 0);
        return alan;
    }

    private Control SoruKarti()
    {
        var kart = Kart();
        kart.Margin = new Padding(0, 0, 8, 0);

        var baslik = KartBaslik("Soru");
        var ipucu = new LabelControl
        {
            Text = "Marka, model ve parça adını birlikte yaz.",
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 6)
        };
        Soluk(ipucu);

        Kutu(_soru);
        _soru.Properties.NullValuePrompt = "Örnek: 2016 Golf 7 1.6 TDI fren balatası, rafta var mı?";
        _soru.Properties.NullValuePromptShowForEmptyValue = true;

        var ornekler = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            BackColor = Gorunum.Kagit,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 0)
        };
        ornekler.Controls.Add(Ornek("Golf fren balatası", "2016 Golf 7 1.6 TDI fren balatası"));
        ornekler.Controls.Add(Ornek("Yağ filtresi", "Golf 7 yağ filtresi stokta var mı?"));
        ornekler.Controls.Add(Ornek("Triger seti", "Clio 4 1.5 dCi triger seti"));

        var dugmeler = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Gorunum.Kagit };
        _ara.Location = new Point(0, 6);
        _kritik.Location = new Point(128, 6);
        dugmeler.Controls.Add(_ara);
        dugmeler.Controls.Add(_kritik);

        var soruKutu = new Panel { Dock = DockStyle.Fill, BackColor = Gorunum.Kagit, Padding = new Padding(0, 4, 0, 4) };
        soruKutu.Controls.Add(_soru);

        kart.Controls.Add(soruKutu);
        kart.Controls.Add(ornekler);
        kart.Controls.Add(dugmeler);
        kart.Controls.Add(ipucu);
        kart.Controls.Add(baslik);
        return kart;
    }

    private Control YanitKarti()
    {
        var kart = Kart();
        kart.Margin = new Padding(8, 0, 0, 0);
        var baslik = KartBaslik("Yanıt");
        _mod.Text = "Henüz soru sorulmadı.";
        _mod.Padding = new Padding(0, 0, 0, 8);
        Soluk(_mod);
        Kutu(_yanit);
        _yanit.Properties.ReadOnly = true;
        _yanit.Text = "Soldan bir soru yazıp Parça ara’ya bas. Teklif için alttaki listeyi doldur.";

        var yanitKutu = new Panel { Dock = DockStyle.Fill, BackColor = Gorunum.Kagit, Padding = new Padding(0, 2, 0, 0) };
        yanitKutu.Controls.Add(_yanit);
        kart.Controls.Add(yanitKutu);
        kart.Controls.Add(_mod);
        kart.Controls.Add(baslik);
        return kart;
    }

    private Control TeklifKarti()
    {
        var kart = Kart();
        kart.Margin = new Padding(0, 0, 0, 8);
        var baslik = KartBaslik("Teklif");

        _parca.Dock = DockStyle.Fill;
        _miktar.Dock = DockStyle.Fill;
        _miktar.Properties.IsFloatValue = false;
        _miktar.Properties.MinValue = 1;
        _miktar.Properties.MaxValue = 1000;
        _miktar.Value = 1;
        _cari.Dock = DockStyle.Fill;
        var ekle = Dugme("Ekle", 72, false);
        var cikar = Dugme("Çıkar", 72, false);
        ekle.Dock = DockStyle.Fill;
        cikar.Dock = DockStyle.Fill;
        _teklif.Dock = DockStyle.Fill;
        ekle.Click += (_, _) => SecimeEkle();
        cikar.Click += (_, _) =>
        {
            if (_secimView.GetFocusedRow() is SeciliParca secili)
                _secilenler.Remove(secili);
        };

        var satir = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 62,
            ColumnCount = 6,
            RowCount = 2,
            BackColor = Gorunum.Kagit
        };
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
        satir.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        satir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        satir.Controls.Add(Etiket("Parça", 0, 0), 0, 0);
        satir.Controls.Add(Etiket("Adet", 0, 0), 1, 0);
        satir.Controls.Add(Etiket("Cari", 0, 0), 2, 0);
        satir.Controls.Add(_parca, 0, 1);
        satir.Controls.Add(_miktar, 1, 1);
        satir.Controls.Add(_cari, 2, 1);
        satir.Controls.Add(ekle, 3, 1);
        satir.Controls.Add(cikar, 4, 1);
        satir.Controls.Add(_teklif, 5, 1);

        var grid = new GridControl { Dock = DockStyle.Fill, DataSource = _secilenler };
        _secimView = GridYardimcisi.Hazirla(grid, false);
        grid.HandleCreated += (_, _) => BeginInvoke(SecimKolonlari);
        kart.Controls.Add(grid);
        kart.Controls.Add(satir);
        kart.Controls.Add(baslik);
        return kart;
    }

    private Control GecmisKarti()
    {
        var kart = Kart();
        var baslik = KartBaslik("Son sorgular");
        var grid = new GridControl { Dock = DockStyle.Fill };
        _gecmisView = GridYardimcisi.Hazirla(grid);
        grid.SizeChanged += (_, _) => GecmisKolonlariniYay();
        kart.Controls.Add(grid);
        kart.Controls.Add(baslik);
        return kart;
    }

    private SimpleButton Ornek(string yazi, string soru)
    {
        var dugme = new SimpleButton
        {
            Text = yazi,
            Height = 28,
            Width = Math.Max(118, yazi.Length * 9),
            Margin = new Padding(0, 0, 8, 0)
        };
        dugme.Click += (_, _) =>
        {
            _soru.Text = soru;
            _soru.Focus();
        };
        return dugme;
    }

    private static PanelControl Kart()
    {
        var kart = new PanelControl
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 10, 14, 12)
        };
        Gorunum.Yuzey(kart);
        kart.BorderStyle = BorderStyles.Simple;
        kart.Appearance.BorderColor = Gorunum.Cizgi;
        kart.Appearance.Options.UseBorderColor = true;
        return kart;
    }

    private static LabelControl KartBaslik(string yazi)
    {
        var etiket = new LabelControl
        {
            Text = yazi,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 0, 0, 6)
        };
        etiket.Appearance.Font = new Font("Segoe UI Semibold", 11.5F);
        etiket.Appearance.ForeColor = Gorunum.Murekkep;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        return etiket;
    }

    private static LabelControl Etiket(string yazi, int x, int y)
    {
        var etiket = new LabelControl { Text = yazi, Location = new Point(x, y), Dock = DockStyle.Fill };
        Soluk(etiket);
        return etiket;
    }

    private void SecimKolonlari()
    {
        if (_secimView.GridControl == null || !_secimView.GridControl.IsHandleCreated)
            return;

        _secimView.PopulateColumns();
        foreach (DevExpress.XtraGrid.Columns.GridColumn kolon in _secimView.Columns)
        {
            kolon.Caption = kolon.FieldName switch
            {
                "ParcaKodu" => "Kod",
                "Ad" => "Parça",
                "Miktar" => "Adet",
                _ => kolon.Caption
            };
            kolon.Visible = kolon.FieldName is "ParcaKodu" or "Ad" or "Miktar";
        }
        _secimView.OptionsView.ColumnAutoWidth = true;
    }

    private void GecmisKolonlariniYay()
    {
        if (_gecmisView.Columns["Soru"] == null)
            return;

        _gecmisView.OptionsView.ColumnAutoWidth = false;
        Sutun(_gecmisView, "Tarih", 150);
        Sutun(_gecmisView, "SorguTipi", 120);
        Sutun(_gecmisView, "Mod", 110);
        Sutun(_gecmisView, "Basarili", 90);
        var kullanilan = 150 + 120 + 110 + 90 + 36;
        var kalan = _gecmisView.GridControl.ClientSize.Width - kullanilan;
        _gecmisView.Columns["Soru"].MinWidth = 220;
        _gecmisView.Columns["Soru"].Width = Math.Max(220, kalan);
    }

    private static void Sutun(GridView view, string alan, int genislik)
    {
        if (view.Columns[alan] != null)
            view.Columns[alan].Width = genislik;
    }

    private static void Soluk(LabelControl etiket)
    {
        etiket.Appearance.ForeColor = Gorunum.Soluk;
        etiket.Appearance.Options.UseForeColor = true;
    }

    private static void Kutu(MemoEdit kutu)
    {
        kutu.Properties.Appearance.Font = new Font("Segoe UI", 10.25F);
        kutu.Properties.Appearance.Options.UseFont = true;
        kutu.Properties.BorderStyle = BorderStyles.Simple;
    }

    private static SimpleButton Dugme(string yazi, int genislik, bool birincil)
    {
        var dugme = new SimpleButton { Text = yazi, Width = genislik, Height = 32 };
        if (!birincil)
            return dugme;

        dugme.Appearance.BackColor = Gorunum.Bakir;
        dugme.Appearance.ForeColor = Color.White;
        dugme.Appearance.Options.UseBackColor = true;
        dugme.Appearance.Options.UseForeColor = true;
        return dugme;
    }

    private async Task TeklifAsync()
    {
        if (_secilenler.Count == 0)
        {
            Mesaj.Uyari(FindForm(), "Teklif listesine en az bir parça ekleyin.");
            return;
        }

        int? cariId = _cari.EditValue == null ? null : Convert.ToInt32(_cari.EditValue);
        var kalemler = _secilenler.Select(s => new TeklifKalemi { ParcaId = s.ParcaId, Miktar = s.Miktar }).ToList();
        await CalistirAsync("Teklif", () => _asistan.TeklifMetniOlusturAsync(kalemler, cariId));
    }

    private async Task CalistirAsync(string baslik, Func<Task<AiSonuc>> islem)
    {
        try
        {
            Butonlar(false);
            _mod.Text = baslik + " hazırlanıyor...";
            var sonuc = await islem();
            _yanit.Text = sonuc.Yanit;
            _mod.Text = sonuc.Mod == "Ollama"
                ? "Yerel Ollama" + (string.IsNullOrWhiteSpace(sonuc.Uyari) ? "" : " · " + sonuc.Uyari)
                : sonuc.Mod == "Api"
                    ? "Bulut servisi"
                    : sonuc.Uyari == null
                        ? "Kural tabanlı yedek"
                        : "Kural tabanlı yedek · " + sonuc.Uyari;
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex, "Yapay zeka");
        }
        finally
        {
            Butonlar(true);
        }
    }

    private void SecimeEkle()
    {
        if (_parca.GetSelectedDataRow() is not ParcaListeSatiri parca)
        {
            Mesaj.Uyari(FindForm(), "Parça seçin.");
            return;
        }

        var mevcut = _secilenler.FirstOrDefault(s => s.ParcaId == parca.Id);
        if (mevcut != null)
            mevcut.Miktar += (int)_miktar.Value;
        else
        {
            _secilenler.Add(new SeciliParca
            {
                ParcaId = parca.Id,
                ParcaKodu = parca.ParcaKodu,
                Ad = parca.Ad,
                Miktar = (int)_miktar.Value
            });
        }

        _secimView.RefreshData();
    }

    private void Butonlar(bool acik)
    {
        _ara.Enabled = acik;
        _teklif.Enabled = acik;
        _kritik.Enabled = acik;
    }

    private sealed class SeciliParca
    {
        public string ParcaKodu { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public int Miktar { get; set; }
        public int ParcaId { get; set; }
    }
}
