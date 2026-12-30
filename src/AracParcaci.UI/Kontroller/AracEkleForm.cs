using AracParcaci.Interfaces;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;

namespace AracParcaci.UI.Kontroller;

public class AracEkleForm : XtraForm
{
    private readonly IParcaServisi _servis;
    private readonly TextEdit _marka = new();
    private readonly LookUpEdit _markaSec = new();
    private readonly TextEdit _model = new();
    private readonly LookUpEdit _kasa = new();
    private readonly TextEdit _motor = new();
    private readonly SpinEdit _yilBas = new();
    private readonly SpinEdit _yilBit = new();
    private readonly GridView _markaView;
    private readonly GridView _modelView;
    private int _markaId;
    private int _modelId;

    public AracEkleForm(IParcaServisi servis)
    {
        _servis = servis;
        Text = "Marka ve model";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(760, 560);

        var duzen = new LayoutControl { Dock = DockStyle.Top, Height = 250 };
        _markaSec.Properties.DisplayMember = "Ad";
        _markaSec.Properties.ValueMember = "Id";
        _markaSec.Properties.NullText = "Kayıtlı marka seçin";
        _markaSec.Properties.ShowHeader = false;
        _markaSec.Properties.Columns.Add(new LookUpColumnInfo("Ad"));
        _kasa.Properties.DataSource = new[] { "Hatchback", "Sedan", "Van" };
        _kasa.Properties.NullText = "Kasa tipi";
        _kasa.EditValue = "Hatchback";
        YilKutusu(_yilBas, 2015);
        YilKutusu(_yilBit, 2024);
        duzen.AddItem("Marka adı", _marka);
        duzen.AddItem("Model için marka", _markaSec);
        duzen.AddItem("Model adı", _model);
        duzen.AddItem("Kasa tipi", _kasa);
        duzen.AddItem("Motor kodu", _motor);
        duzen.AddItem("Başlangıç yılı", _yilBas);
        duzen.AddItem("Bitiş yılı", _yilBit);

        var dugmeler = new PanelControl { Dock = DockStyle.Top, Height = 46 };
        var markaKaydet = new SimpleButton { Text = "Markayı kaydet", Location = new Point(12, 9), Width = 120 };
        var markaSil = new SimpleButton { Text = "Markayı sil", Location = new Point(140, 9), Width = 100 };
        var modelKaydet = new SimpleButton { Text = "Modeli kaydet", Location = new Point(256, 9), Width = 120 };
        var modelSil = new SimpleButton { Text = "Modeli sil", Location = new Point(384, 9), Width = 100 };
        var yeni = new SimpleButton { Text = "Yeni", Location = new Point(492, 9), Width = 80 };
        var kapat = new SimpleButton { Text = "Kapat", DialogResult = DialogResult.OK, Location = new Point(658, 9), Width = 90 };
        markaKaydet.Click += (_, _) => MarkaKaydet();
        markaSil.Click += (_, _) => MarkaSil();
        modelKaydet.Click += (_, _) => ModelKaydet();
        modelSil.Click += (_, _) => ModelSil();
        yeni.Click += (_, _) => FormuTemizle();
        dugmeler.Controls.AddRange(new Control[] { markaKaydet, markaSil, modelKaydet, modelSil, yeni, kapat });

        var listeler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(8) };
        listeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        listeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        var markaGrid = new GridControl { Dock = DockStyle.Fill };
        var modelGrid = new GridControl { Dock = DockStyle.Fill };
        _markaView = Yardimcilar.GridYardimcisi.Hazirla(markaGrid, false);
        _modelView = Yardimcilar.GridYardimcisi.Hazirla(modelGrid, false);
        _markaView.FocusedRowChanged += (_, _) => MarkaSatiriSecildi();
        _modelView.FocusedRowChanged += (_, _) => ModelSatiriSecildi();
        listeler.Controls.Add(markaGrid, 0, 0);
        listeler.Controls.Add(modelGrid, 1, 0);

        CancelButton = kapat;
        Controls.Add(listeler);
        Controls.Add(dugmeler);
        Controls.Add(duzen);
        _markaSec.EditValueChanged += (_, _) =>
        {
            if (_markaSec.EditValue is int id || (_markaSec.EditValue != null && int.TryParse(_markaSec.EditValue.ToString(), out id)))
                ModelleriBagla(Convert.ToInt32(_markaSec.EditValue));
        };
        ListeleriYenile();
    }

    private void ListeleriYenile()
    {
        var markalar = _servis.MarkalariGetir();
        _markaSec.Properties.DataSource = markalar;
        _markaView.GridControl.DataSource = markalar;
        Yardimcilar.GridYardimcisi.Basliklar(_markaView, new Dictionary<string, string> { ["Ad"] = "Marka" });
        _markaView.OptionsView.ColumnAutoWidth = true;
        if (_markaId > 0)
            _markaSec.EditValue = _markaId;
        ModelleriBagla(_markaSec.EditValue == null ? null : Convert.ToInt32(_markaSec.EditValue));
    }

    private void ModelleriBagla(int? markaId)
    {
        _modelView.GridControl.DataSource = _servis.ModelleriGetir(markaId);
        Yardimcilar.GridYardimcisi.Basliklar(_modelView, new Dictionary<string, string>
        {
            ["ModelAdi"] = "Model",
            ["KasaTipi"] = "Kasa",
            ["MotorKodu"] = "Motor",
            ["YilBaslangic"] = "Başlangıç",
            ["YilBitis"] = "Bitiş"
        });
        _modelView.OptionsView.ColumnAutoWidth = true;
    }

    private void MarkaSatiriSecildi()
    {
        if (_markaView.GetFocusedRow() is not MarkaSecim marka)
            return;
        _markaId = marka.Id;
        _marka.Text = marka.Ad;
        _markaSec.EditValue = marka.Id;
        _modelId = 0;
    }

    private void ModelSatiriSecildi()
    {
        if (_modelView.GetFocusedRow() is not ModelSecim model)
            return;
        _modelId = model.Id;
        _markaId = model.MarkaId;
        _markaSec.EditValue = model.MarkaId;
        _model.Text = model.ModelAdi;
        _kasa.EditValue = model.KasaTipi;
        _motor.Text = model.MotorKodu;
        _yilBas.Value = model.YilBaslangic;
        _yilBit.Value = model.YilBitis;
    }

    private void FormuTemizle()
    {
        _markaId = 0;
        _modelId = 0;
        _marka.Text = string.Empty;
        _model.Text = string.Empty;
        _motor.Text = string.Empty;
        _kasa.EditValue = "Hatchback";
        _yilBas.Value = 2015;
        _yilBit.Value = 2024;
    }

    private void MarkaKaydet()
    {
        try
        {
            if (_markaId > 0)
                _servis.MarkaGuncelle(_markaId, _marka.Text);
            else
                _servis.MarkaEkle(_marka.Text);

            Yardimcilar.Mesaj.Bilgi(this, _markaId > 0 ? "Marka güncellendi." : "Marka kaydedildi.");
            _markaId = 0;
            _marka.Text = string.Empty;
            ListeleriYenile();
        }
        catch (Exception ex)
        {
            Yardimcilar.Mesaj.Hata(this, ex);
        }
    }

    private void MarkaSil()
    {
        try
        {
            if (_markaId <= 0)
                throw new AracParcaci.Entities.DomainException("Silmek için listeden bir marka seçin.");
            if (!Yardimcilar.Mesaj.Onay(this, _marka.Text + " markasını silmek istiyor musunuz?"))
                return;
            _servis.MarkaSil(_markaId);
            FormuTemizle();
            ListeleriYenile();
        }
        catch (Exception ex)
        {
            Yardimcilar.Mesaj.Hata(this, ex);
        }
    }

    private void ModelKaydet()
    {
        try
        {
            if (_markaSec.EditValue == null || _markaSec.EditValue == DBNull.Value)
                throw new AracParcaci.Entities.DomainException("Model için listeden bir marka seçin.");
            var markaId = Convert.ToInt32(_markaSec.EditValue);
            if (_modelId > 0)
                _servis.ModelGuncelle(_modelId, markaId, _model.Text, _kasa.EditValue as string ?? "Hatchback", _motor.Text, (int)_yilBas.Value, (int)_yilBit.Value);
            else
                _servis.ModelEkle(markaId, _model.Text, _kasa.EditValue as string ?? "Hatchback", _motor.Text, (int)_yilBas.Value, (int)_yilBit.Value);

            Yardimcilar.Mesaj.Bilgi(this, _modelId > 0 ? "Model güncellendi." : "Model kaydedildi.");
            _modelId = 0;
            ListeleriYenile();
        }
        catch (Exception ex)
        {
            Yardimcilar.Mesaj.Hata(this, ex);
        }
    }

    private void ModelSil()
    {
        try
        {
            if (_modelId <= 0)
                throw new AracParcaci.Entities.DomainException("Silmek için listeden bir model seçin.");
            if (!Yardimcilar.Mesaj.Onay(this, "Seçili modeli silmek istiyor musunuz? Bu modele bağlı parça uyumları da kalkar."))
                return;
            _servis.ModelSil(_modelId);
            _modelId = 0;
            _model.Text = string.Empty;
            _motor.Text = string.Empty;
            ListeleriYenile();
        }
        catch (Exception ex)
        {
            Yardimcilar.Mesaj.Hata(this, ex);
        }
    }

    private static void YilKutusu(SpinEdit kutu, int deger)
    {
        kutu.Properties.IsFloatValue = false;
        kutu.Properties.MinValue = 1950;
        kutu.Properties.MaxValue = 2100;
        kutu.Value = deger;
    }
}
