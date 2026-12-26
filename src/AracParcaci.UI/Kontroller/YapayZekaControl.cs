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
    private readonly GridView _secimView;
    private readonly GridView _gecmisView;
    private readonly LabelControl _mod = new() { Dock = DockStyle.Top, Padding = new Padding(8, 6, 8, 0), AutoSizeMode = LabelAutoSizeMode.Vertical };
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

        var ust = new PanelControl { Dock = DockStyle.Top, Height = 150 };
        var soruBaslik = new LabelControl
        {
            Text = "Örnek: 2016 Golf 7 1.6 TDI fren balatası ve yağ filtresi, rafta var mı?",
            Dock = DockStyle.Top,
            Padding = new Padding(8, 6, 8, 0)
        };
        var dugmeler = new PanelControl { Dock = DockStyle.Bottom, Height = 40 };
        _ara = new SimpleButton { Text = "Parça ara", Location = new Point(8, 6), Width = 110 };
        _teklif = new SimpleButton { Text = "Teklif metni", Location = new Point(126, 6), Width = 120 };
        _kritik = new SimpleButton { Text = "Kritik stok yorumu", Location = new Point(254, 6), Width = 150 };
        _ara.Click += async (_, _) => await CalistirAsync("Parça ara", () => _asistan.ParcaAraAsync(_soru.Text));
        _teklif.Click += async (_, _) => await TeklifAsync();
        _kritik.Click += async (_, _) => await CalistirAsync("Kritik stok", () => _asistan.KritikStokYorumuAsync());
        dugmeler.Controls.AddRange(new Control[] { _ara, _teklif, _kritik });
        ust.Controls.Add(_soru);
        ust.Controls.Add(dugmeler);
        ust.Controls.Add(soruBaslik);

        var sol = new PanelControl { Dock = DockStyle.Left, Width = 380 };
        var secimUst = new PanelControl { Dock = DockStyle.Top, Height = 150 };
        _parca.Location = new Point(8, 24);
        _parca.Width = 250;
        _miktar.Location = new Point(266, 24);
        _miktar.Width = 70;
        _miktar.Properties.IsFloatValue = false;
        _miktar.Properties.MinValue = 1;
        _miktar.Properties.MaxValue = 1000;
        _miktar.Value = 1;
        _cari.Location = new Point(8, 78);
        _cari.Width = 330;
        var secimGrid = new GridControl { Dock = DockStyle.Fill, DataSource = _secilenler };
        _secimView = GridYardimcisi.Hazirla(secimGrid, false);
        var ekle = new SimpleButton { Text = "Teklife ekle", Location = new Point(8, 112), Width = 110 };
        var cikar = new SimpleButton { Text = "Çıkar", Location = new Point(126, 112), Width = 80 };
        ekle.Click += (_, _) => SecimeEkle();
        cikar.Click += (_, _) =>
        {
            if (_secimView.GetFocusedRow() is SeciliParca satir)
                _secilenler.Remove(satir);
        };
        secimUst.Controls.AddRange(new Control[]
        {
            new LabelControl { Text = "Teklif parçası", Location = new Point(8, 4) }, _parca,
            new LabelControl { Text = "Adet", Location = new Point(266, 4) }, _miktar,
            new LabelControl { Text = "Teklif carisi (isteğe bağlı)", Location = new Point(8, 58) }, _cari,
            ekle, cikar
        });
        sol.Controls.Add(secimGrid);
        sol.Controls.Add(secimUst);

        var gecmis = new GridControl { Dock = DockStyle.Bottom, Height = 180 };
        _gecmisView = GridYardimcisi.Hazirla(gecmis);
        var sonuc = new PanelControl { Dock = DockStyle.Fill };
        _yanit.Properties.ReadOnly = true;
        sonuc.Controls.Add(_yanit);
        sonuc.Controls.Add(_mod);

        Controls.Add(sonuc);
        Controls.Add(sol);
        Controls.Add(gecmis);
        Controls.Add(ust);
        Load += (_, _) => Yenile();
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
                _parca.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Parça"));

            var cariler = _cariler.Listele(null);
            _cari.Properties.DataSource = cariler;
            _cari.Properties.DisplayMember = "Unvan";
            _cari.Properties.ValueMember = "Id";
            _cari.Properties.NullText = "Cari seçilmedi";
            if (_cari.Properties.Columns["Unvan"] == null)
                _cari.Properties.Columns.Add(new LookUpColumnInfo("Unvan", "Cari"));

            if (_secimView.Columns.Count == 0)
            {
                GridYardimcisi.Basliklar(_secimView, new Dictionary<string, string>
                {
                    ["ParcaKodu"] = "Kod",
                    ["Ad"] = "Parça",
                    ["Miktar"] = "Adet"
                });
            }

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
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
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
            _mod.Text = sonuc.Mod == "Api"
                ? "Yanıt bulut servisinden alındı."
                : sonuc.Uyari == null
                    ? "API anahtarı tanımlı değil. Yanıt veritabanındaki kurallarla üretildi."
                    : "Servise bağlanılamadı, kural tabanlı yedek kullanıldı. " + sonuc.Uyari;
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
