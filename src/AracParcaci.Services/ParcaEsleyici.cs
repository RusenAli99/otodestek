using AracParcaci.Entities;
using AracParcaci.Interfaces;

namespace AracParcaci.Services;

internal static class ParcaEsleyici
{
    public static ParcaListeSatiri Satir(Parca parca, int uyumSayisi)
    {
        return new ParcaListeSatiri
        {
            Id = parca.Id,
            ParcaKodu = parca.ParcaKodu,
            ParcaTipi = parca.ParcaTipiAdi,
            Ad = parca.Ad,
            OemNo = parca.OemNo,
            Barkod = parca.Barkod,
            RafKonumu = parca.RafKonumu,
            AlisFiyati = parca.AlisFiyati,
            SatisFiyati = parca.SatisFiyati,
            StokAdedi = parca.StokAdedi,
            KritikStokSiniri = parca.KritikStokSiniri,
            GarantiAy = parca.GarantiAy,
            KdvOrani = parca.KdvOrani,
            UyumSayisi = uyumSayisi,
            Kritik = parca.KritikStoktaMi,
            EkBilgi = parca switch
            {
                OrijinalParca orijinal => orijinal.UreticiMarka,
                MuadilParca muadil => $"{muadil.MuadilMarka} / {muadil.KaliteSinifi}",
                SarfMalzeme sarf => $"{sarf.Birim}, raf ömrü {sarf.RafOmruAy} ay",
                _ => string.Empty
            }
        };
    }

    public static Dictionary<int, int> UyumSayilari(IEnumerable<ParcaAracUyumu> uyumlar)
    {
        return uyumlar
            .GroupBy(u => u.ParcaId)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
