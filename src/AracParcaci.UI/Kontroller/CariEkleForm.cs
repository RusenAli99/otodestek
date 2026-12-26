using AracParcaci.Interfaces;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace AracParcaci.UI.Kontroller;

public class CariEkleForm : XtraForm
{
    private readonly ICariServisi _servis;
    private readonly LookUpEdit _tip = new();
    private readonly TextEdit _unvan = new();
    private readonly TextEdit _telefon = new();
    private readonly TextEdit _eposta = new();
    private readonly MemoEdit _adres = new();
    private readonly TextEdit _ek1 = new();
    private readonly TextEdit _ek2 = new();
    private readonly SpinEdit _vade = new();

    public CariEkleForm(ICariServisi servis)
    {
        _servis = servis;
        Text = "Yeni cari";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 420);

        var duzen = new LayoutControl { Dock = DockStyle.Fill };
        _tip.Properties.DataSource = new[]
        {
            new { Kod = "Musteri", Ad = "Müşteri" },
            new { Kod = "UstaServis", Ad = "Usta / Servis" },
            new { Kod = "Tedarikci", Ad = "Tedarikçi" }
        };
        _tip.Properties.DisplayMember = "Ad";
        _tip.Properties.ValueMember = "Kod";
        _tip.Properties.ShowHeader = false;
        _tip.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad"));
        _tip.EditValue = "Musteri";
        _vade.Properties.IsFloatValue = false;
        _vade.Properties.MinValue = 0;
        _vade.Properties.MaxValue = 365;
        _vade.Value = 30;
        duzen.AddItem("Cari tipi", _tip);
        duzen.AddItem("Ünvan", _unvan);
        duzen.AddItem("Telefon", _telefon);
        duzen.AddItem("E-posta", _eposta);
        duzen.AddItem("Adres", _adres);
        var ek1 = duzen.AddItem("Ek bilgi 1", _ek1);
        var ek2 = duzen.AddItem("Ek bilgi 2", _ek2);
        var vade = duzen.AddItem("Vade (gün)", _vade);
        _tip.EditValueChanged += (_, _) =>
        {
            var kod = _tip.EditValue as string;
            ek1.Text = kod switch
            {
                "UstaServis" => "Yetkili",
                "Tedarikci" => "Vergi dairesi",
                _ => "T.C. / vergi no"
            };
            ek2.Text = kod == "UstaServis" ? "Uzmanlık" : kod == "Musteri" ? "Müşteri sınıfı" : "Not";
            ek2.Visibility = kod == "Tedarikci" ? DevExpress.XtraLayout.Utils.LayoutVisibility.Never : DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            vade.Visibility = kod == "Tedarikci" ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        };

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 48 };
        var kaydet = new SimpleButton { Text = "Kaydet", DialogResult = DialogResult.None, Location = new Point(250, 10), Width = 90 };
        var vazgec = new SimpleButton { Text = "Vazgeç", DialogResult = DialogResult.Cancel, Location = new Point(348, 10), Width = 90 };
        kaydet.Click += (_, _) => Kaydet();
        alt.Controls.AddRange(new Control[] { kaydet, vazgec });
        CancelButton = vazgec;
        _tip.EditValue = "Tedarikci";
        _tip.EditValue = "Musteri";
        Controls.Add(duzen);
        Controls.Add(alt);
    }

    private void Kaydet()
    {
        try
        {
            var kod = _tip.EditValue as string ?? "Musteri";
            _servis.Kaydet(new CariKayitIstegi
            {
                CariTipi = kod,
                Unvan = _unvan.Text,
                Telefon = _telefon.Text,
                Eposta = _eposta.Text,
                Adres = _adres.Text,
                TcVergiNo = kod == "Musteri" ? _ek1.Text : null,
                MusteriSinifi = kod == "Musteri" ? _ek2.Text : null,
                YetkiliKisi = kod == "UstaServis" ? _ek1.Text : null,
                Uzmanlik = kod == "UstaServis" ? _ek2.Text : null,
                VergiDairesi = kod == "Tedarikci" ? _ek1.Text : null,
                VadeGunu = (int)_vade.Value
            });
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Yardimcilar.Mesaj.Hata(this, ex);
        }
    }
}
