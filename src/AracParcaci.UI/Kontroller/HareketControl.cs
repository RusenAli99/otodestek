using System.ComponentModel;
using AracParcaci.Interfaces;
using AracParcaci.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace AracParcaci.UI.Kontroller;

public class HareketControl : XtraUserControl, IGridKaynagi
{
    private readonly IStokServisi _stok;
    private readonly IParcaServisi _parcalar;
    private readonly ICariServisi _cariler;
    private readonly BindingList<KalemSatiri> _kalemler = new();
    private readonly XtraTabControl _sekme = new() { Dock = DockStyle.Fill };
    private readonly LookUpEdit _islemTipi = new();
    private readonly LookUpEdit _iadeYonu = new();
    private readonly LookUpEdit _cari = new();
    private readonly DateEdit _tarih = new();
    private readonly LookUpEdit _parca = new();
    private readonly SpinEdit _miktar = new();
    private readonly SpinEdit _iskonto = new();
    private readonly MemoEdit _aciklama = new();
    private readonly LabelControl _bakiye = new();
    private readonly LabelControl _toplam = new();
    private readonly GridView _kalemView;
    private readonly GridView _hareketView;
    private readonly GridView _cariView;
    private List<ParcaListeSatiri> _parcaListe = new();

    public event EventHandler? VeriDegisti;

    public GridView? RaporGrid => _sekme.SelectedTabPageIndex == 1 ? _cariView : _hareketView;

    public HareketControl(IStokServisi stok, IParcaServisi parcalar, ICariServisi cariler)
    {
        _stok = stok;
        _parcalar = parcalar;
        _cariler = cariler;
        Dock = DockStyle.Fill;
        BackColor = Gorunum.Zemin;

        var islemSayfa = new XtraTabPage { Text = "Alış / Satış / İade" };
        var cariSayfa = new XtraTabPage { Text = "Cariler" };
        islemSayfa.Controls.Add(IslemYerlesimi(out _kalemView, out _hareketView));
        cariSayfa.Controls.Add(CariYerlesimi(out _cariView));
        _cariView.DoubleClick += (_, _) => CariDuzenle();
        _sekme.TabPages.AddRange(new[] { islemSayfa, cariSayfa });
        Controls.Add(_sekme);
        _kalemler.ListChanged += (_, _) => ToplamiYaz();
        Load += (_, _) => Yenile();
    }

    public void Yenile()
    {
        try
        {
            _parcaListe = _parcalar.Listele(new ParcaFiltre());
            _parca.Properties.DataSource = _parcaListe;
            _parca.Properties.DisplayMember = "Ad";
            _parca.Properties.ValueMember = "Id";
            _parca.Properties.NullText = "Parça seçin";
            if (_parca.Properties.Columns["Ad"] == null)
            {
                _parca.Properties.Columns.Add(new LookUpColumnInfo("ParcaKodu", "Kod", 80));
                _parca.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Parça", 180));
                _parca.Properties.Columns.Add(new LookUpColumnInfo("StokAdedi", "Stok", 50));
            }

            CarileriBagla();
            _hareketView.GridControl.DataSource = _cariler.SonHareketler(100);
            GridYardimcisi.Basliklar(_hareketView, new Dictionary<string, string>
            {
                ["IslemNo"] = "İşlem No",
                ["Tarih"] = "Tarih",
                ["IslemTipi"] = "Tip",
                ["CariUnvan"] = "Cari",
                ["CariTipi"] = "Cari tipi",
                ["GenelToplam"] = "Genel toplam",
                ["KalemSayisi"] = "Kalem",
                ["Aciklama"] = "Açıklama"
            });
            GridYardimcisi.Para(_hareketView, "GenelToplam");
            GridYardimcisi.Tarih(_hareketView, "Tarih");

            _cariView.GridControl.DataSource = _cariler.Listele(null);
            GridYardimcisi.Basliklar(_cariView, new Dictionary<string, string>
            {
                ["Kod"] = "Kod",
                ["CariTipi"] = "Tip",
                ["Unvan"] = "Ünvan",
                ["Telefon"] = "Telefon",
                ["Bakiye"] = "Bakiye",
                ["EkBilgi"] = "Ek bilgi"
            });
            GridYardimcisi.Para(_cariView, "Bakiye");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private Control IslemYerlesimi(out GridView kalemView, out GridView hareketView)
    {
        var kok = new PanelControl { Dock = DockStyle.Fill };
        var ust = new PanelControl { Dock = DockStyle.Top, Height = 78 };
        _islemTipi.Location = new Point(12, 30);
        _islemTipi.Width = 140;
        _islemTipi.Properties.DataSource = new[]
        {
            new { Kod = "Alis", Ad = "Alış" },
            new { Kod = "Satis", Ad = "Satış" },
            new { Kod = "Iade", Ad = "İade" }
        };
        _islemTipi.Properties.DisplayMember = "Ad";
        _islemTipi.Properties.ValueMember = "Kod";
        _islemTipi.Properties.ShowHeader = false;
        _islemTipi.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
        _islemTipi.EditValue = "Satis";
        _iadeYonu.Location = new Point(164, 30);
        _iadeYonu.Width = 230;
        _iadeYonu.Properties.DataSource = new[]
        {
            new { Kod = "Musteri", Ad = "Müşteri iadesi (stok girer)" },
            new { Kod = "Tedarikci", Ad = "Tedarikçiye iade (stok çıkar)" }
        };
        _iadeYonu.Properties.DisplayMember = "Ad";
        _iadeYonu.Properties.ValueMember = "Kod";
        _iadeYonu.Properties.ShowHeader = false;
        _iadeYonu.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
        _iadeYonu.EditValue = "Musteri";
        _iadeYonu.Visible = false;
        _cari.Location = new Point(406, 30);
        _cari.Width = 280;
        _tarih.Location = new Point(698, 30);
        _tarih.Width = 130;
        _tarih.DateTime = DateTime.Today;
        _bakiye.Location = new Point(840, 34);
        _bakiye.Text = "Bakiye: -";
        ust.Controls.AddRange(new Control[]
        {
            Etiket("İşlem", 12, 8), _islemTipi,
            _iadeYonu, _cari, Etiket("Cari", 406, 8),
            Etiket("Tarih", 698, 8), _tarih, _bakiye
        });
        _islemTipi.EditValueChanged += (_, _) =>
        {
            _iadeYonu.Visible = IslemKodu() == "Iade";
            CarileriBagla();
        };
        _iadeYonu.EditValueChanged += (_, _) => CarileriBagla();
        _cari.EditValueChanged += (_, _) => BakiyeyiYaz();

        var kalemSerit = new PanelControl { Dock = DockStyle.Top, Height = 70 };
        _parca.Location = new Point(12, 28);
        _parca.Width = 320;
        _miktar.Location = new Point(344, 28);
        _miktar.Width = 80;
        _miktar.Properties.IsFloatValue = false;
        _miktar.Properties.MinValue = 1;
        _miktar.Properties.MaxValue = 10000;
        _miktar.Value = 1;
        _iskonto.Location = new Point(436, 28);
        _iskonto.Width = 80;
        _iskonto.Properties.IsFloatValue = true;
        _iskonto.Properties.MinValue = 0;
        _iskonto.Properties.MaxValue = 30;
        var ekle = new SimpleButton { Text = "Kalem ekle", Location = new Point(528, 26), Width = 100 };
        var cikar = new SimpleButton { Text = "Kalemi sil", Location = new Point(636, 26), Width = 90 };
        ekle.Click += (_, _) => KalemEkle();
        cikar.Click += (_, _) => KalemSil();
        kalemSerit.Controls.AddRange(new Control[]
        {
            Etiket("Parça", 12, 8), _parca,
            Etiket("Miktar", 344, 8), _miktar,
            Etiket("İskonto %", 436, 8), _iskonto,
            ekle, cikar
        });

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 210 };
        var kayit = new PanelControl { Dock = DockStyle.Top, Height = 78 };
        _aciklama.Location = new Point(12, 8);
        _aciklama.Size = new Size(460, 60);
        _toplam.Location = new Point(484, 8);
        _toplam.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _toplam.Text = "Genel toplam: 0,00 TL";
        var tamamla = new SimpleButton { Text = "İşlemi tamamla", Location = new Point(484, 40), Width = 140, Height = 28 };
        var temizle = new SimpleButton { Text = "Temizle", Location = new Point(632, 40), Width = 90, Height = 28 };
        var excel = new SimpleButton { Text = "Excel", Location = new Point(760, 40), Width = 80, Height = 28 };
        var pdf = new SimpleButton { Text = "PDF", Location = new Point(846, 40), Width = 80, Height = 28 };
        tamamla.Click += (_, _) => Tamamla();
        temizle.Click += (_, _) => _kalemler.Clear();
        excel.Click += (_, _) => DisaAktarma.Excel(_hareketView, FindForm());
        pdf.Click += (_, _) => DisaAktarma.Pdf(_hareketView, FindForm());
        kayit.Controls.AddRange(new Control[] { _aciklama, _toplam, tamamla, temizle, excel, pdf });

        var gecmis = new GridControl { Dock = DockStyle.Fill };
        hareketView = GridYardimcisi.Hazirla(gecmis);
        alt.Controls.Add(gecmis);
        alt.Controls.Add(kayit);

        var kalemGrid = new GridControl { Dock = DockStyle.Fill, DataSource = _kalemler };
        kalemView = GridYardimcisi.Hazirla(kalemGrid, false);
        kalemView.OptionsBehavior.Editable = false;

        kok.Controls.Add(kalemGrid);
        kok.Controls.Add(alt);
        kok.Controls.Add(kalemSerit);
        kok.Controls.Add(ust);
        return kok;
    }

    private Control CariYerlesimi(out GridView cariView)
    {
        var kok = new PanelControl { Dock = DockStyle.Fill };
        var serit = new PanelControl { Dock = DockStyle.Top, Height = 46 };
        var yeni = new SimpleButton { Text = "Yeni cari", Location = new Point(12, 8), Width = 110 };
        var duzenle = new SimpleButton { Text = "Düzenle", Location = new Point(130, 8), Width = 100 };
        var sil = new SimpleButton { Text = "Sil", Location = new Point(238, 8), Width = 80 };
        yeni.Click += (_, _) => CariFormunuAc(0);
        duzenle.Click += (_, _) => CariDuzenle();
        sil.Click += (_, _) => CariSil();
        serit.Controls.AddRange(new Control[] { yeni, duzenle, sil });
        var grid = new GridControl { Dock = DockStyle.Fill };
        cariView = GridYardimcisi.Hazirla(grid);
        kok.Controls.Add(grid);
        kok.Controls.Add(serit);
        return kok;
    }

    private void CarileriBagla()
    {
        try
        {
            var tip = IslemKodu() == "Alis" || (IslemKodu() == "Iade" && _iadeYonu.EditValue as string == "Tedarikci")
                ? "Tedarikci"
                : "Satis";
            var liste = _cariler.Listele(tip);
            _cari.Properties.DataSource = liste;
            _cari.Properties.DisplayMember = "Unvan";
            _cari.Properties.ValueMember = "Id";
            _cari.Properties.NullText = "Cari seçin";
            if (_cari.Properties.Columns["Unvan"] == null)
            {
                _cari.Properties.Columns.Add(new LookUpColumnInfo("CariTipi", "Tip", 90));
                _cari.Properties.Columns.Add(new LookUpColumnInfo("Unvan", "Ünvan", 200));
            }
            _cari.EditValue = null;
            BakiyeyiYaz();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void BakiyeyiYaz()
    {
        if (_cari.GetSelectedDataRow() is CariListeSatiri cari)
            _bakiye.Text = $"Bakiye: {cari.Bakiye:n2} TL";
        else
            _bakiye.Text = "Bakiye: -";
    }

    private void KalemEkle()
    {
        try
        {
            if (_parca.GetSelectedDataRow() is not ParcaListeSatiri parca)
            {
                Mesaj.Uyari(FindForm(), "Parça seçin.");
                return;
            }

            var miktar = (int)_miktar.Value;
            if (miktar <= 0)
            {
                Mesaj.Uyari(FindForm(), "Miktar sıfırdan büyük olmalı.");
                return;
            }

            var cikis = IslemKodu() == "Satis" || (IslemKodu() == "Iade" && _iadeYonu.EditValue as string == "Tedarikci");
            var ayrilan = _kalemler.Where(k => k.ParcaId == parca.Id).Sum(k => k.Miktar);
            if (cikis && parca.StokAdedi < ayrilan + miktar)
            {
                Mesaj.Uyari(FindForm(), $"Yetersiz stok: {parca.Ad}. Rafta {parca.StokAdedi} adet var.");
                return;
            }

            var alisFiyati = IslemKodu() == "Alis"
                || (IslemKodu() == "Iade" && _iadeYonu.EditValue as string == "Tedarikci");
            var fiyat = _parcalar.FiyatOnizle(parca.Id, miktar, _iskonto.Value, alisFiyati);
            _kalemler.Add(new KalemSatiri
            {
                ParcaId = parca.Id,
                ParcaKodu = parca.ParcaKodu,
                Ad = parca.Ad,
                Miktar = miktar,
                BirimFiyat = fiyat.BirimFiyat,
                IskontoOrani = fiyat.IskontoOrani,
                KdvOrani = fiyat.KdvOrani,
                SatirTutari = fiyat.GenelToplam,
                GarantiAy = fiyat.GarantiAy
            });
            if (_kalemView.Columns.Count == 0)
            {
                GridYardimcisi.Basliklar(_kalemView, new Dictionary<string, string>
                {
                    ["ParcaKodu"] = "Kod",
                    ["Ad"] = "Parça",
                    ["Miktar"] = "Miktar",
                    ["BirimFiyat"] = "Birim",
                    ["IskontoOrani"] = "İskonto %",
                    ["KdvOrani"] = "KDV %",
                    ["SatirTutari"] = "Tutar",
                    ["GarantiAy"] = "Garanti"
                });
                GridYardimcisi.Para(_kalemView, "BirimFiyat", "SatirTutari");
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void KalemSil()
    {
        if (_kalemView.GetFocusedRow() is KalemSatiri satir)
            _kalemler.Remove(satir);
    }

    private void ToplamiYaz()
    {
        _toplam.Text = "Genel toplam: " + _kalemler.Sum(k => k.SatirTutari).ToString("n2") + " TL";
    }

    private void Tamamla()
    {
        try
        {
            if (_cari.EditValue == null)
            {
                Mesaj.Uyari(FindForm(), "Cari seçin.");
                return;
            }

            if (_kalemler.Count == 0)
            {
                Mesaj.Uyari(FindForm(), "En az bir kalem ekleyin.");
                return;
            }

            _stok.HareketiKaydet(new HareketIstegi
            {
                IslemTipi = IslemKodu(),
                TedarikciyeIade = IslemKodu() == "Iade" && _iadeYonu.EditValue as string == "Tedarikci",
                CariId = Convert.ToInt32(_cari.EditValue),
                Tarih = _tarih.DateTime == default ? DateTime.Now : _tarih.DateTime,
                Aciklama = _aciklama.Text,
                Kalemler = _kalemler.Select(k => new HareketKalemIstegi
                {
                    ParcaId = k.ParcaId,
                    Miktar = k.Miktar,
                    EkstraIskonto = k.IskontoOrani
                }).ToList()
            });
            _kalemler.Clear();
            _aciklama.Text = string.Empty;
            Mesaj.Bilgi(FindForm(), "İşlem kaydedildi. Stok ve cari bakiyesi güncellendi.");
            Yenile();
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private void CariFormunuAc(int id)
    {
        try
        {
            using var form = new CariEkleForm(_cariler, id);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                Yenile();
                VeriDegisti?.Invoke(this, EventArgs.Empty);
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private int? SeciliCariId()
    {
        if (_cariView.GetFocusedRow() is CariListeSatiri satir)
            return satir.Id;

        Mesaj.Uyari(FindForm(), "Önce listeden bir cari seçin.");
        return null;
    }

    private void CariDuzenle()
    {
        if (SeciliCariId() is int id)
            CariFormunuAc(id);
    }

    private void CariSil()
    {
        if (SeciliCariId() is not int id)
            return;
        if (_cariView.GetFocusedRow() is not CariListeSatiri satir)
            return;
        if (!Mesaj.Onay(FindForm(), satir.Unvan + " carisini silmek istiyor musunuz?"))
            return;

        try
        {
            _cariler.Sil(id);
            Yenile();
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
    }

    private string IslemKodu() => _islemTipi.EditValue as string ?? "Satis";

    private static LabelControl Etiket(string yazi, int x, int y) =>
        new() { Text = yazi, Location = new Point(x, y) };

    private sealed class KalemSatiri
    {
        public string ParcaKodu { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public int Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal IskontoOrani { get; set; }
        public decimal KdvOrani { get; set; }
        public decimal SatirTutari { get; set; }
        public int GarantiAy { get; set; }
        public int ParcaId { get; set; }
    }
}
