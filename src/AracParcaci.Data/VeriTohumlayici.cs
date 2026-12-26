using AracParcaci.Entities;

namespace AracParcaci.Data;

public static class VeriTohumlayici
{
    public static void Tohumla(AppDbContext db)
    {
        try
        {
            if (db.Markalar.Any())
                return;

            var vw = MarkaEkle(db, "Volkswagen");
            var renault = MarkaEkle(db, "Renault");
            var fiat = MarkaEkle(db, "Fiat");
            var ford = MarkaEkle(db, "Ford");
            var toyota = MarkaEkle(db, "Toyota");
            var hyundai = MarkaEkle(db, "Hyundai");
            var opel = MarkaEkle(db, "Opel");
            var peugeot = MarkaEkle(db, "Peugeot");

            var golf = ModelEkle(vw, "Golf 7", "Hatchback", "CLHA 1.6 TDI", 2013, 2020);
            var passat = ModelEkle(vw, "Passat B8", "Sedan", "DCXA 1.6 TDI", 2015, 2019);
            var clio = ModelEkle(renault, "Clio 4", "Hatchback", "K9K 1.5 dCi", 2012, 2019);
            var megane = ModelEkle(renault, "Megane 4", "Sedan", "K9K 1.5 dCi", 2016, 2022);
            var egea13 = ModelEkle(fiat, "Egea", "Sedan", "1.3 Multijet", 2015, 2023);
            var egea16 = ModelEkle(fiat, "Egea", "Sedan", "1.6 Multijet", 2016, 2023);
            var focus = ModelEkle(ford, "Focus 3", "Hatchback", "T1DA 1.6 TDCi", 2011, 2018);
            var courier = ModelEkle(ford, "Courier", "Van", "UGCA 1.5 TDCi", 2014, 2023);
            var corolla180 = ModelEkle(toyota, "Corolla E180", "Sedan", "1ZR-FE 1.6", 2013, 2019);
            var corolla210 = ModelEkle(toyota, "Corolla E210", "Sedan", "M15A 1.5", 2019, 2025);
            var i20 = ModelEkle(hyundai, "i20", "Hatchback", "Kappa 1.4", 2014, 2020);
            var astra = ModelEkle(opel, "Astra J", "Hatchback", "A16XER 1.6", 2010, 2015);
            var p301 = ModelEkle(peugeot, "301", "Sedan", "DV6 1.6 HDi", 2012, 2018);
            var p308 = ModelEkle(peugeot, "308", "Hatchback", "DV6 1.6 BlueHDi", 2014, 2021);

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-FRN-GOLF-ON",
                OemNo = "5Q0698151",
                Barkod = "8691000000001",
                Ad = "Ön Fren Balatası",
                RafKonumu = "A-01",
                AlisFiyati = 820,
                SatisFiyati = 1280,
                StokAdedi = 14,
                KritikStokSiniri = 4,
                UreticiMarka = "Volkswagen"
            }, (golf, "Ön aks"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-FRN-GOLF-ON",
                OemNo = "5Q0698151",
                Barkod = "8691000000002",
                Ad = "Ön Fren Balatası",
                RafKonumu = "A-02",
                AlisFiyati = 460,
                SatisFiyati = 790,
                StokAdedi = 1,
                KritikStokSiniri = 4,
                MuadilMarka = "TRW",
                KaliteSinifi = "A"
            }, (golf, "Ön aks muadil"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-YAG-GOLF",
                OemNo = "04E115561H",
                Barkod = "8691000000003",
                Ad = "Yağ Filtresi",
                RafKonumu = "B-02",
                AlisFiyati = 185,
                SatisFiyati = 310,
                StokAdedi = 22,
                KritikStokSiniri = 6,
                UreticiMarka = "Volkswagen"
            }, (golf, "1.6 TDI"), (passat, "1.6 TDI"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-YAG-K9K",
                OemNo = "8200768927",
                Barkod = "8691000000004",
                Ad = "Yağ Filtresi 1.5 dCi",
                RafKonumu = "B-04",
                AlisFiyati = 95,
                SatisFiyati = 175,
                StokAdedi = 3,
                KritikStokSiniri = 10,
                MuadilMarka = "Mann",
                KaliteSinifi = "A"
            }, (clio, "K9K"), (megane, "K9K"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-HAVA-K9K",
                OemNo = "165467802R",
                Barkod = "8691000000005",
                Ad = "Hava Filtresi 1.5 dCi",
                RafKonumu = "B-05",
                AlisFiyati = 210,
                SatisFiyati = 360,
                StokAdedi = 11,
                KritikStokSiniri = 4,
                UreticiMarka = "Renault"
            }, (clio, null), (megane, null));

            ParcaEkle(db, new SarfMalzeme
            {
                ParcaKodu = "SARF-POLEN-UNI",
                Barkod = "8691000000006",
                Ad = "Polen Filtresi Karbonlu",
                RafKonumu = "B-11",
                AlisFiyati = 70,
                SatisFiyati = 140,
                StokAdedi = 2,
                KritikStokSiniri = 8,
                Birim = "Adet",
                RafOmruAy = 12
            }, (golf, "Kabin"), (clio, "Kabin"), (egea16, "Kabin"), (focus, "Kabin"), (i20, "Kabin"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-TRG-GOLF",
                OemNo = "04L198119C",
                Barkod = "8691000000007",
                Ad = "Triger Seti 1.6 TDI",
                RafKonumu = "C-01",
                AlisFiyati = 2450,
                SatisFiyati = 3650,
                StokAdedi = 4,
                KritikStokSiniri = 2,
                UreticiMarka = "Volkswagen"
            }, (golf, "Triger"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-TRG-K9K",
                OemNo = "130C17529R",
                Barkod = "8691000000008",
                Ad = "Triger Seti 1.5 dCi",
                RafKonumu = "C-02",
                AlisFiyati = 1980,
                SatisFiyati = 2890,
                StokAdedi = 0,
                KritikStokSiniri = 2,
                UreticiMarka = "Renault"
            }, (clio, "Triger"), (megane, "Triger"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-BUJI-1ZR",
                OemNo = "90919-01253",
                Barkod = "8691000000009",
                Ad = "Buji Takımı",
                RafKonumu = "D-03",
                AlisFiyati = 280,
                SatisFiyati = 490,
                StokAdedi = 16,
                KritikStokSiniri = 4,
                MuadilMarka = "NGK",
                KaliteSinifi = "A"
            }, (corolla180, "4 adet"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-AMR-I20",
                OemNo = "54651-C4000",
                Barkod = "8691000000010",
                Ad = "Ön Amortisör",
                RafKonumu = "E-01",
                AlisFiyati = 1450,
                SatisFiyati = 2190,
                StokAdedi = 6,
                KritikStokSiniri = 2,
                UreticiMarka = "Hyundai"
            }, (i20, "Ön sağ/sol ayrı satılır"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-DEB-EGEA",
                OemNo = "55282557",
                Barkod = "8691000000011",
                Ad = "Debriyaj Seti 1.6 Multijet",
                RafKonumu = "E-06",
                AlisFiyati = 3200,
                SatisFiyati = 4750,
                StokAdedi = 2,
                KritikStokSiniri = 2,
                MuadilMarka = "Valeo",
                KaliteSinifi = "A"
            }, (egea16, "Baskı-balata-bilya"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-ROT-FOCUS",
                OemNo = "BV61-3A130",
                Barkod = "8691000000012",
                Ad = "Rot Başı",
                RafKonumu = "E-08",
                AlisFiyati = 240,
                SatisFiyati = 410,
                StokAdedi = 9,
                KritikStokSiniri = 4,
                UreticiMarka = "Ford"
            }, (focus, "Ön"));

            ParcaEkle(db, new SarfMalzeme
            {
                ParcaKodu = "SARF-YAG-5W30",
                Barkod = "8691000000013",
                Ad = "Motor Yağı 5W-30 4 Litre",
                RafKonumu = "F-01",
                AlisFiyati = 520,
                SatisFiyati = 780,
                StokAdedi = 18,
                KritikStokSiniri = 6,
                Birim = "Adet",
                RafOmruAy = 24
            }, (golf, "Dizel"), (passat, "Dizel"), (focus, "Dizel"), (corolla210, "Benzin"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-YAG-EGEA16",
                OemNo = "73500049",
                Barkod = "8691000000014",
                Ad = "Yağ Filtresi 1.6 Multijet",
                RafKonumu = "B-07",
                AlisFiyati = 140,
                SatisFiyati = 250,
                StokAdedi = 7,
                KritikStokSiniri = 5,
                UreticiMarka = "Fiat"
            }, (egea16, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-HAVA-EGEA",
                OemNo = "51937932",
                Barkod = "8691000000015",
                Ad = "Hava Filtresi Egea",
                RafKonumu = "B-08",
                AlisFiyati = 175,
                SatisFiyati = 295,
                StokAdedi = 8,
                KritikStokSiniri = 3,
                UreticiMarka = "Fiat"
            }, (egea13, null), (egea16, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-FRN-CLIO",
                OemNo = "410607115R",
                Barkod = "8691000000016",
                Ad = "Ön Fren Balatası",
                RafKonumu = "A-06",
                AlisFiyati = 640,
                SatisFiyati = 980,
                StokAdedi = 5,
                KritikStokSiniri = 3,
                UreticiMarka = "Renault"
            }, (clio, "Ön"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-FRN-301",
                OemNo = "4254A7",
                Barkod = "8691000000017",
                Ad = "Ön Fren Balatası",
                RafKonumu = "A-09",
                AlisFiyati = 390,
                SatisFiyati = 670,
                StokAdedi = 4,
                KritikStokSiniri = 3,
                MuadilMarka = "Ferodo",
                KaliteSinifi = "B"
            }, (p301, "Ön"), (p308, "Ön"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-TRG-DV6",
                OemNo = "0831T3",
                Barkod = "8691000000018",
                Ad = "Triger Seti 1.6 HDi",
                RafKonumu = "C-04",
                AlisFiyati = 2100,
                SatisFiyati = 3100,
                StokAdedi = 1,
                KritikStokSiniri = 2,
                UreticiMarka = "Peugeot"
            }, (p301, "Triger"), (p308, "Triger"));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-YAG-DV6",
                OemNo = "1109AY",
                Barkod = "8691000000019",
                Ad = "Yağ Filtresi 1.6 HDi",
                RafKonumu = "B-09",
                AlisFiyati = 130,
                SatisFiyati = 230,
                StokAdedi = 15,
                KritikStokSiniri = 5,
                UreticiMarka = "Peugeot"
            }, (p301, null), (p308, null));

            ParcaEkle(db, new SarfMalzeme
            {
                ParcaKodu = "SARF-ANT-1L",
                Barkod = "8691000000020",
                Ad = "Antifriz 1 Litre",
                RafKonumu = "F-04",
                AlisFiyati = 90,
                SatisFiyati = 160,
                StokAdedi = 20,
                KritikStokSiniri = 6,
                Birim = "Adet",
                RafOmruAy = 36
            }, (golf, null), (egea16, null), (focus, null), (astra, null), (i20, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-SAL-ASTRA",
                OemNo = "352356",
                Barkod = "8691000000021",
                Ad = "Salıncak Burcu",
                RafKonumu = "E-12",
                AlisFiyati = 180,
                SatisFiyati = 320,
                StokAdedi = 10,
                KritikStokSiniri = 4,
                UreticiMarka = "Opel"
            }, (astra, "Ön salıncak"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-HAVA-COR",
                OemNo = "17801-0T020",
                Barkod = "8691000000022",
                Ad = "Hava Filtresi",
                RafKonumu = "B-12",
                AlisFiyati = 150,
                SatisFiyati = 270,
                StokAdedi = 6,
                KritikStokSiniri = 3,
                MuadilMarka = "Filtron",
                KaliteSinifi = "A"
            }, (corolla180, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-YAG-COR210",
                OemNo = "90915-YZZD4",
                Barkod = "8691000000023",
                Ad = "Yağ Filtresi",
                RafKonumu = "B-13",
                AlisFiyati = 195,
                SatisFiyati = 330,
                StokAdedi = 9,
                KritikStokSiniri = 4,
                UreticiMarka = "Toyota"
            }, (corolla210, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-FRN-COURIER",
                OemNo = "2139673",
                Barkod = "8691000000024",
                Ad = "Ön Fren Balatası",
                RafKonumu = "A-11",
                AlisFiyati = 700,
                SatisFiyati = 1090,
                StokAdedi = 3,
                KritikStokSiniri = 2,
                UreticiMarka = "Ford"
            }, (courier, "Ön"));

            ParcaEkle(db, new MuadilParca
            {
                ParcaKodu = "MUAD-YAG-FOCUS",
                OemNo = "1784682",
                Barkod = "8691000000025",
                Ad = "Yağ Filtresi 1.6 TDCi",
                RafKonumu = "B-14",
                AlisFiyati = 110,
                SatisFiyati = 195,
                StokAdedi = 12,
                KritikStokSiniri = 5,
                MuadilMarka = "Bosch",
                KaliteSinifi = "A"
            }, (focus, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-POLEN-GOLF",
                OemNo = "5Q0819653",
                Barkod = "8691000000026",
                Ad = "Polen Filtresi",
                RafKonumu = "B-03",
                AlisFiyati = 220,
                SatisFiyati = 380,
                StokAdedi = 5,
                KritikStokSiniri = 3,
                UreticiMarka = "Volkswagen"
            }, (golf, "Kabin"), (passat, "Kabin"));

            ParcaEkle(db, new SarfMalzeme
            {
                ParcaKodu = "SARF-FREN-DOT4",
                Barkod = "8691000000027",
                Ad = "Fren Hidrolik Yağı DOT4 500 ml",
                RafKonumu = "F-06",
                AlisFiyati = 75,
                SatisFiyati = 135,
                StokAdedi = 14,
                KritikStokSiniri = 4,
                Birim = "Adet",
                RafOmruAy = 24
            }, (golf, null), (clio, null), (egea16, null), (focus, null), (p301, null));

            ParcaEkle(db, new OrijinalParca
            {
                ParcaKodu = "ORJ-KAYIS-I20",
                OemNo = "25212-2B020",
                Barkod = "8691000000028",
                Ad = "V Kayışı",
                RafKonumu = "C-08",
                AlisFiyati = 160,
                SatisFiyati = 280,
                StokAdedi = 7,
                KritikStokSiniri = 3,
                UreticiMarka = "Hyundai"
            }, (i20, null));

            db.Cariler.Add(new Musteri
            {
                Kod = "MUS-0001",
                Unvan = "Ahmet Yılmaz",
                Telefon = "0532 111 22 33",
                Eposta = "ahmet.yilmaz@ornekposta.com",
                Adres = "Nilüfer, Bursa",
                TcVergiNo = "10000000146",
                MusteriSinifi = "Bireysel"
            });
            db.Cariler.Add(new Musteri
            {
                Kod = "MUS-0002",
                Unvan = "Demir Nakliyat Ltd. Şti.",
                Telefon = "0224 000 00 01",
                Eposta = "satinalma@demirnakliyat.example",
                Adres = "Osmangazi, Bursa",
                TcVergiNo = "1234567890",
                MusteriSinifi = "Filo"
            });
            db.Cariler.Add(new UstaServis
            {
                Kod = "SRV-0001",
                Unvan = "Kardeşler Oto Servis",
                Telefon = "0533 444 55 66",
                Eposta = "kardesler@ornekposta.com",
                Adres = "Yıldırım, Bursa",
                YetkiliKisi = "Mehmet Kardeş",
                Uzmanlik = "Dizel mekanik"
            });
            db.Cariler.Add(new UstaServis
            {
                Kod = "SRV-0002",
                Unvan = "Nilüfer Dizel Servis",
                Telefon = "0541 777 88 99",
                Eposta = "niluferdizel@ornekposta.com",
                Adres = "Nilüfer, Bursa",
                YetkiliKisi = "Ayşe Demir",
                Uzmanlik = "Fren ve yürür aksam"
            });
            db.Cariler.Add(new Tedarikci
            {
                Kod = "TED-0001",
                Unvan = "Marmara Oto Yedek Parça A.Ş.",
                Telefon = "0212 000 00 10",
                Eposta = "siparis@marmaraoto.example",
                Adres = "İkitelli, İstanbul",
                VergiDairesi = "İkitelli",
                VadeGunu = 30
            });
            db.Cariler.Add(new Tedarikci
            {
                Kod = "TED-0002",
                Unvan = "Anadolu Filtre Dağıtım",
                Telefon = "0312 000 00 20",
                Eposta = "depo@anadolufiltre.example",
                Adres = "Ostim, Ankara",
                VergiDairesi = "Ostim",
                VadeGunu = 15
            });
            db.Cariler.Add(new Tedarikci
            {
                Kod = "TED-0003",
                Unvan = "Ege Triger ve Kayış",
                Telefon = "0232 000 00 30",
                Eposta = "satis@egetriger.example",
                Adres = "Bornova, İzmir",
                VergiDairesi = "Bornova",
                VadeGunu = 21
            });

            db.SaveChanges();
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException("Örnek veriler yazılamadı.", ex);
        }
    }

    private static Marka MarkaEkle(AppDbContext db, string ad)
    {
        var marka = new Marka { Ad = ad };
        db.Markalar.Add(marka);
        return marka;
    }

    private static AracModel ModelEkle(Marka marka, string model, string kasa, string motor, int yilBas, int yilBit)
    {
        var kayit = new AracModel
        {
            Marka = marka,
            ModelAdi = model,
            KasaTipi = kasa,
            MotorKodu = motor
        };
        kayit.YillariAyarla(yilBas, yilBit);
        marka.Modeller.Add(kayit);
        return kayit;
    }

    private static void ParcaEkle(AppDbContext db, Parca parca, params (AracModel Model, string? Not)[] uyumlar)
    {
        foreach (var uyum in uyumlar)
        {
            parca.Uyumlar.Add(new ParcaAracUyumu
            {
                AracModel = uyum.Model,
                Not = uyum.Not
            });
        }

        db.Parcalar.Add(parca);
    }
}
