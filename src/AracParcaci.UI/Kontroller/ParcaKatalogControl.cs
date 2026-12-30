using AracParcaci.Interfaces;
using AracParcaci.UI.Yardimcilar;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace AracParcaci.UI.Kontroller;

public class ParcaKatalogControl : XtraUserControl, IGridKaynagi
{
    private readonly IParcaServisi _servis;
    private readonly GridView _view;
    private GridView _uyumView = null!;
    private bool _dolduruluyor;
    private int _seciliId;

    private readonly LookUpEdit _marka = new();
    private readonly LookUpEdit _model = new();
    private readonly TextEdit _motor = new();
    private readonly TextEdit _arama = new();
    private readonly LookUpEdit _tip = new();
    private readonly TextEdit _kod = new();
    private readonly TextEdit _oem = new();
    private readonly TextEdit _barkod = new();
    private readonly TextEdit _ad = new();
    private readonly TextEdit _raf = new();
    private readonly SpinEdit _alis = ParaKutusu();
    private readonly SpinEdit _satis = ParaKutusu();
    private readonly SpinEdit _stok = AdetKutusu();
    private readonly SpinEdit _kritik = AdetKutusu();
    private readonly TextEdit _uretici = new();
    private readonly TextEdit _muadilMarka = new();
    private readonly LookUpEdit _kalite = new();
    private readonly LookUpEdit _birim = new();
    private readonly SpinEdit _rafOmru = AdetKutusu();
    private readonly LookUpEdit _uyumModel = new();
    private readonly TextEdit _uyumNot = new();
    private readonly LabelControl _kural = new();
    private LayoutControlItem _ureticiOge = null!;
    private LayoutControlItem _muadilOge = null!;
    private LayoutControlItem _kaliteOge = null!;
    private LayoutControlItem _birimOge = null!;
    private LayoutControlItem _omurOge = null!;

    public GridView? RaporGrid => _view;

    public event EventHandler? VeriDegisti;

    public ParcaKatalogControl(IParcaServisi servis)
    {
        _servis = servis;
        Dock = DockStyle.Fill;
        BackColor = Gorunum.Zemin;

        var filtre = FiltreSeridi();
        var alt = AltPanel();
        var grid = new GridControl { Dock = DockStyle.Fill };
        _view = GridYardimcisi.Hazirla(grid);
        GridYardimcisi.KritikVurgula(_view);
        _view.FocusedRowChanged += (_, _) =>
        {
            if (_dolduruluyor)
                return;
            if (_view.GetFocusedRow() is ParcaListeSatiri satir)
                DetayYukle(satir.Id);
        };

        Controls.Add(grid);
        Controls.Add(alt);
        Controls.Add(filtre);
        Load += (_, _) => Yenile();
    }

    public void Yenile()
    {
        try
        {
            _dolduruluyor = true;
            LookUpDoldur(_marka, _servis.MarkalariGetir(), "Ad", "Id");
            ModelleriBagla();
            LookUpDoldur(_uyumModel, _servis.ModelleriGetir(null), "Gorunen", "Id");
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
        finally
        {
            _dolduruluyor = false;
        }
    }

    private Control FiltreSeridi()
    {
        var panel = new PanelControl { Dock = DockStyle.Top, Height = 78 };
        Yardimcilar.Gorunum.Yuzey(panel);
        var satir = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 2,
            Padding = new System.Windows.Forms.Padding(8, 6, 8, 6)
        };
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        satir.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        satir.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        satir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _marka.Dock = DockStyle.Fill;
        _model.Dock = DockStyle.Fill;
        _motor.Dock = DockStyle.Fill;
        _arama.Dock = DockStyle.Fill;
        var ara = new SimpleButton { Text = "Uyumlu parçalar", Dock = DockStyle.Fill };
        var temizle = new SimpleButton { Text = "Tümü", Dock = DockStyle.Fill };
        satir.Controls.Add(FiltreEtiketi("Marka"), 0, 0);
        satir.Controls.Add(FiltreEtiketi("Model"), 1, 0);
        satir.Controls.Add(FiltreEtiketi("Motor"), 2, 0);
        satir.Controls.Add(FiltreEtiketi("Kod / ad / OEM"), 3, 0);
        satir.Controls.Add(_marka, 0, 1);
        satir.Controls.Add(_model, 1, 1);
        satir.Controls.Add(_motor, 2, 1);
        satir.Controls.Add(_arama, 3, 1);
        satir.Controls.Add(ara, 4, 1);
        satir.Controls.Add(temizle, 5, 1);
        panel.Controls.Add(satir);
        _marka.EditValueChanged += (_, _) =>
        {
            if (!_dolduruluyor)
                ModelleriBagla();
        };
        ara.Click += (_, _) => Listele();
        temizle.Click += (_, _) =>
        {
            _dolduruluyor = true;
            _marka.EditValue = null;
            _model.EditValue = null;
            _motor.Text = string.Empty;
            _arama.Text = string.Empty;
            _dolduruluyor = false;
            ModelleriBagla();
            Listele();
        };
        return panel;
    }

    private Control AltPanel()
    {
        var panel = new PanelControl { Dock = DockStyle.Bottom, Height = 340 };
        var duzen = new LayoutControl { Dock = DockStyle.Left, Width = 760 };
        TipLookUp();
        KaliteVeBirim();
        _ureticiOge = duzen.AddItem("Üretici marka", _uretici);
        _muadilOge = duzen.AddItem("Muadil marka", _muadilMarka);
        _kaliteOge = duzen.AddItem("Kalite sınıfı", _kalite);
        _birimOge = duzen.AddItem("Birim", _birim);
        _omurOge = duzen.AddItem("Raf ömrü (ay)", _rafOmru);
        duzen.AddItem("Parça tipi", _tip);
        duzen.AddItem("Parça kodu", _kod);
        duzen.AddItem("OEM no", _oem);
        duzen.AddItem("Barkod", _barkod);
        duzen.AddItem("Ad", _ad);
        duzen.AddItem("Raf", _raf);
        duzen.AddItem("Alış fiyatı", _alis);
        duzen.AddItem("Satış fiyatı", _satis);
        duzen.AddItem("Stok", _stok);
        duzen.AddItem("Kritik sınır", _kritik);
        _kural.AutoSizeMode = LabelAutoSizeMode.Vertical;
        duzen.AddItem("Fiyat kuralı", _kural);
        _tip.EditValueChanged += (_, _) =>
        {
            if (!_dolduruluyor)
                TipGorunumu();
        };

        var dugmeler = new PanelControl { Dock = DockStyle.Bottom, Height = 42 };
        var kaydet = new SimpleButton { Text = "Kaydet", Location = new Point(8, 6), Width = 90 };
        var yeni = new SimpleButton { Text = "Yeni", Location = new Point(104, 6), Width = 80 };
        var sil = new SimpleButton { Text = "Sil", Location = new Point(190, 6), Width = 80 };
        var aracEkle = new SimpleButton { Text = "Marka / model", Location = new Point(278, 6), Width = 130 };
        kaydet.Click += (_, _) => Kaydet();
        yeni.Click += (_, _) => FormuTemizle();
        sil.Click += (_, _) => Sil();
        aracEkle.Click += (_, _) =>
        {
            using var form = new AracEkleForm(_servis);
            form.ShowDialog(FindForm());
            Yenile();
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        };
        dugmeler.Controls.AddRange(new Control[] { kaydet, yeni, sil, aracEkle });

        var sol = new PanelControl { Dock = DockStyle.Left, Width = 760 };
        sol.Controls.Add(duzen);
        sol.Controls.Add(dugmeler);

        var uyum = UyumPaneli();
        panel.Controls.Add(uyum);
        panel.Controls.Add(sol);
        TipGorunumu();
        return panel;
    }

    private Control UyumPaneli()
    {
        var grup = new GroupControl { Dock = DockStyle.Fill, Text = "Araç uyumu" };
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 70 };
        _uyumModel.Location = new Point(8, 28);
        _uyumModel.Width = 280;
        _uyumNot.Location = new Point(296, 28);
        _uyumNot.Width = 140;
        var ekle = new SimpleButton { Text = "Uyum ekle", Location = new Point(444, 26), Width = 90 };
        var sil = new SimpleButton { Text = "Uyum sil", Location = new Point(540, 26), Width = 80 };
        ust.Controls.AddRange(new Control[]
        {
            Etiket("Model", 8, 8), _uyumModel,
            Etiket("Not", 296, 8), _uyumNot,
            ekle, sil
        });
        var grid = new GridControl { Dock = DockStyle.Fill };
        _uyumView = GridYardimcisi.Hazirla(grid, false);
        ekle.Click += (_, _) => UyumEkle();
        sil.Click += (_, _) => UyumSil();
        grup.Controls.Add(grid);
        grup.Controls.Add(ust);
        return grup;
    }

    public void DisaridanAra(string metin)
    {
        _dolduruluyor = true;
        _marka.EditValue = null;
        _model.EditValue = null;
        _motor.Text = string.Empty;
        _arama.Text = metin;
        _dolduruluyor = false;
        ModelleriBagla();
        Listele();
    }

    private void Listele()
    {
        try
        {
            _dolduruluyor = true;
            var filtre = new ParcaFiltre
            {
                MarkaId = SecimId(_marka),
                AracModelId = SecimId(_model),
                MotorKodu = _motor.Text,
                Arama = _arama.Text
            };
            _view.GridControl.DataSource = _servis.Listele(filtre);
            GridYardimcisi.Basliklar(_view, new Dictionary<string, string>
            {
                ["ParcaKodu"] = "Parça Kodu",
                ["ParcaTipi"] = "Tip",
                ["Ad"] = "Parça",
                ["OemNo"] = "OEM",
                ["RafKonumu"] = "Raf",
                ["AlisFiyati"] = "Alış",
                ["SatisFiyati"] = "Satış",
                ["StokAdedi"] = "Stok",
                ["KritikStokSiniri"] = "Kritik",
                ["GarantiAy"] = "Garanti",
                ["EkBilgi"] = "Ek Bilgi",
                ["UyumSayisi"] = "Uyum"
            });
            GridYardimcisi.Para(_view, "AlisFiyati", "SatisFiyati");
            if (_seciliId > 0)
            {
                var handle = _view.LocateByValue("Id", _seciliId);
                if (handle >= 0)
                    _view.FocusedRowHandle = handle;
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
        finally
        {
            _dolduruluyor = false;
        }
    }

    private void DetayYukle(int id)
    {
        try
        {
            var detay = _servis.DetayGetir(id);
            if (detay == null)
                return;
            _dolduruluyor = true;
            _seciliId = detay.Id;
            _tip.EditValue = detay.ParcaTipi;
            _tip.Enabled = false;
            _kod.Text = detay.ParcaKodu;
            _oem.Text = detay.OemNo ?? string.Empty;
            _barkod.Text = detay.Barkod ?? string.Empty;
            _ad.Text = detay.Ad;
            _raf.Text = detay.RafKonumu ?? string.Empty;
            _alis.Value = detay.AlisFiyati;
            _satis.Value = detay.SatisFiyati;
            _stok.Value = detay.StokAdedi;
            _kritik.Value = detay.KritikStokSiniri;
            _uretici.Text = detay.UreticiMarka ?? string.Empty;
            _muadilMarka.Text = detay.MuadilMarka ?? string.Empty;
            _kalite.EditValue = detay.KaliteSinifi ?? "A";
            _birim.EditValue = detay.Birim ?? "Adet";
            _rafOmru.Value = detay.RafOmruAy.GetValueOrDefault(12);
            TipGorunumu();
            UyumlariYukle();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
        finally
        {
            _dolduruluyor = false;
        }
    }

    private void Kaydet()
    {
        try
        {
            var tip = TipKodu();
            _servis.Kaydet(new ParcaKayitIstegi
            {
                Id = _seciliId,
                ParcaTipi = tip,
                ParcaKodu = _kod.Text,
                OemNo = _oem.Text,
                Barkod = _barkod.Text,
                Ad = _ad.Text,
                RafKonumu = _raf.Text,
                AlisFiyati = _alis.Value,
                SatisFiyati = _satis.Value,
                StokAdedi = (int)_stok.Value,
                KritikStokSiniri = (int)_kritik.Value,
                UreticiMarka = _uretici.Text,
                MuadilMarka = _muadilMarka.Text,
                KaliteSinifi = _kalite.EditValue as string,
                Birim = _birim.EditValue as string,
                RafOmruAy = (int)_rafOmru.Value
            });
            Mesaj.Bilgi(FindForm(), _seciliId == 0 ? "Parça eklendi." : "Parça güncellendi.");
            Listele();
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void Sil()
    {
        if (_seciliId == 0)
        {
            Mesaj.Uyari(FindForm(), "Silmek için listeden bir parça seçin.");
            return;
        }

        if (!Mesaj.Onay(FindForm(), "Seçili parça ve araç uyumları silinsin mi?"))
            return;

        try
        {
            _servis.Sil(_seciliId);
            FormuTemizle();
            Listele();
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void FormuTemizle()
    {
        _dolduruluyor = true;
        _seciliId = 0;
        _tip.Enabled = true;
        _tip.EditValue = "Orijinal";
        _kod.Text = string.Empty;
        _oem.Text = string.Empty;
        _barkod.Text = string.Empty;
        _ad.Text = string.Empty;
        _raf.Text = string.Empty;
        _alis.Value = 0;
        _satis.Value = 0;
        _stok.Value = 0;
        _kritik.Value = 0;
        _uretici.Text = string.Empty;
        _muadilMarka.Text = string.Empty;
        _kalite.EditValue = "A";
        _birim.EditValue = "Adet";
        _rafOmru.Value = 12;
        _uyumView.GridControl.DataSource = null;
        TipGorunumu();
        _dolduruluyor = false;
    }

    private void UyumlariYukle()
    {
        _uyumView.GridControl.DataSource = _seciliId == 0 ? null : _servis.UyumlariGetir(_seciliId);
        GridYardimcisi.Basliklar(_uyumView, new Dictionary<string, string>
        {
            ["Marka"] = "Marka",
            ["Model"] = "Model",
            ["KasaTipi"] = "Kasa",
            ["MotorKodu"] = "Motor",
            ["YilBaslangic"] = "Yıl başlangıç",
            ["YilBitis"] = "Yıl bitiş",
            ["Not"] = "Not"
        });
    }

    private void UyumEkle()
    {
        if (_seciliId == 0)
        {
            Mesaj.Uyari(FindForm(), "Önce parçayı kaydedin, sonra araç uyumu ekleyin.");
            return;
        }

        var modelId = SecimId(_uyumModel);
        if (modelId is null)
        {
            Mesaj.Uyari(FindForm(), "Uyumluluk için bir model seçin.");
            return;
        }

        try
        {
            _servis.UyumEkle(_seciliId, modelId.Value, _uyumNot.Text);
            _uyumNot.Text = string.Empty;
            UyumlariYukle();
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void UyumSil()
    {
        if (_uyumView.GetFocusedRow() is not UyumSatiri satir)
        {
            Mesaj.Uyari(FindForm(), "Silinecek uyumu seçin.");
            return;
        }

        try
        {
            _servis.UyumSil(satir.Id);
            UyumlariYukle();
            Listele();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void ModelleriBagla()
    {
        try
        {
            LookUpDoldur(_model, _servis.ModelleriGetir(SecimId(_marka)), "Gorunen", "Id");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void TipLookUp()
    {
        _tip.Properties.DataSource = new[]
        {
            new { Kod = "Orijinal", Ad = "Orijinal parça" },
            new { Kod = "Muadil", Ad = "Muadil parça" },
            new { Kod = "Sarf", Ad = "Sarf malzeme" }
        };
        _tip.Properties.DisplayMember = "Ad";
        _tip.Properties.ValueMember = "Kod";
        _tip.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
        _tip.Properties.ShowHeader = false;
        _tip.EditValue = "Orijinal";
    }

    private void KaliteVeBirim()
    {
        _kalite.Properties.DataSource = new[] { "A", "B", "C" };
        _kalite.EditValue = "A";
        _birim.Properties.DataSource = new[] { "Adet", "Litre", "Takım" };
        _birim.EditValue = "Adet";
    }

    private void TipGorunumu()
    {
        var tip = TipKodu();
        _ureticiOge.Visibility = tip == "Orijinal" ? LayoutVisibility.Always : LayoutVisibility.Never;
        _muadilOge.Visibility = tip == "Muadil" ? LayoutVisibility.Always : LayoutVisibility.Never;
        _kaliteOge.Visibility = tip == "Muadil" ? LayoutVisibility.Always : LayoutVisibility.Never;
        _birimOge.Visibility = tip == "Sarf" ? LayoutVisibility.Always : LayoutVisibility.Never;
        _omurOge.Visibility = tip == "Sarf" ? LayoutVisibility.Always : LayoutVisibility.Never;
        _kural.Text = tip switch
        {
            "Muadil" => "Muadil: KDV %20, azami iskonto %15, garanti 12 ay.",
            "Sarf" => "Sarf: KDV %20, azami iskonto %10, garanti 6 ay.",
            _ => "Orijinal: KDV %20, azami iskonto %5, garanti 24 ay."
        };
    }

    private string TipKodu() => _tip.EditValue as string ?? "Orijinal";

    private static void LookUpDoldur(LookUpEdit edit, object kaynak, string goster, string deger)
    {
        edit.Properties.DataSource = kaynak;
        edit.Properties.DisplayMember = goster;
        edit.Properties.ValueMember = deger;
        edit.Properties.NullText = "Seçiniz";
        edit.Properties.ShowHeader = false;
        if (edit.Properties.Columns.Count == 0)
            edit.Properties.Columns.Add(new LookUpColumnInfo(goster));
    }

    private static int? SecimId(LookUpEdit edit)
    {
        if (edit.EditValue == null || edit.EditValue is DBNull)
            return null;
        return Convert.ToInt32(edit.EditValue);
    }

    private static LabelControl Etiket(string yazi, int x, int y) =>
        new() { Text = yazi, Location = new Point(x, y) };

    private static LabelControl FiltreEtiketi(string yazi) =>
        new() { Text = yazi, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };

    private static SpinEdit ParaKutusu()
    {
        var spin = new SpinEdit();
        spin.Properties.IsFloatValue = true;
        spin.Properties.MinValue = 0;
        spin.Properties.MaxValue = 10000000;
        spin.Properties.Increment = 10;
        spin.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        spin.Properties.DisplayFormat.FormatString = "n2";
        spin.Properties.EditFormat.FormatType = FormatType.Numeric;
        spin.Properties.EditFormat.FormatString = "n2";
        return spin;
    }

    private static SpinEdit AdetKutusu()
    {
        var spin = new SpinEdit();
        spin.Properties.IsFloatValue = false;
        spin.Properties.MinValue = 0;
        spin.Properties.MaxValue = 100000;
        return spin;
    }
}
