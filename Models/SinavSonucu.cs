namespace DershaneTakipSistemi.Models;

/// <summary>
/// SOYUTLAMA (Abstraction) & ÇOK BİÇİMLİLİK (Polymorphism) & KAPSÜLLEME (Encapsulation):
/// TYT ve AYT deneme sınavlarının ortak soyut taban sınıfı.
/// Her sınav türü kendi net ve puan hesaplama formülünü (override) uygular.
/// </summary>
public abstract class SinavSonucu : BaseEntity
{
    private string _sinavAdi = string.Empty;

    public int OgrenciId { get; set; }
    public string? OgrenciAdi { get; set; }
    public string? OgrenciNo { get; set; }
    public string? SinifAdi { get; set; }

    public string SinavAdi
    {
        get => _sinavAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Sınav adı boş bırakılamaz.");
            _sinavAdi = value.Trim();
        }
    }

    public DateTime SinavTarihi { get; set; } = DateTime.Today;

    // 4 bölümün doğru/yanlış sayıları (TYT: Türkçe, Sosyal, Mat, Fen | AYT: Mat, Fen, Edebiyat/Sos1, Sos2)
    public int Bolum1Dogru { get; protected set; }
    public int Bolum1Yanlis { get; protected set; }
    public int Bolum2Dogru { get; protected set; }
    public int Bolum2Yanlis { get; protected set; }
    public int Bolum3Dogru { get; protected set; }
    public int Bolum3Yanlis { get; protected set; }
    public int Bolum4Dogru { get; protected set; }
    public int Bolum4Yanlis { get; protected set; }

    public abstract string SinavTuru { get; }
    public abstract decimal NetHesapla();
    public abstract decimal PuanHesapla();
    public abstract Dictionary<string, object> BolumDetaylariGetir();

    /// <summary>KAPSÜLLEME: 4 yanlış 1 doğru götürür kuralı ile bölüm neti hesaplar.</summary>
    protected static decimal BolumNeti(int dogru, int yanlis)
        => Math.Round(dogru - (yanlis / 4m), 2);

    protected static void SoruSiniriDogrula(string bolumAdi, int dogru, int yanlis, int maxSoru)
    {
        if (dogru < 0 || yanlis < 0)
            throw new ArgumentException($"{bolumAdi} doğru veya yanlış sayısı negatif olamaz.");
        if (dogru + yanlis > maxSoru)
            throw new ArgumentException($"{bolumAdi} toplam soru sayısı {maxSoru}'ı geçemez (Girilen: {dogru + yanlis}).");
    }

    public override string GetOzetBilgi()
        => $"{SinavAdi} ({SinavTuru}) — {OgrenciAdi}: {NetHesapla():F2} Net / {PuanHesapla():F2} Puan";
}

/// <summary>
/// KALITIM (Inheritance) & ÇOK BİÇİMLİLİK (Polymorphism):
/// TYT Deneme Sınavı (Türkçe 40, Sosyal 20, Matematik 40, Fen 20 = 120 Soru).
/// </summary>
public class TytSinavSonucu : SinavSonucu
{
    public override string SinavTuru => "TYT";

    public void SonuclariAyarla(
        int turkceD, int turkceY,
        int sosyalD, int sosyalY,
        int matematikD, int matematikY,
        int fenD, int fenY)
    {
        SoruSiniriDogrula("TYT Türkçe", turkceD, turkceY, 40);
        SoruSiniriDogrula("TYT Sosyal", sosyalD, sosyalY, 20);
        SoruSiniriDogrula("TYT Matematik", matematikD, matematikY, 40);
        SoruSiniriDogrula("TYT Fen", fenD, fenY, 20);

        Bolum1Dogru = turkceD; Bolum1Yanlis = turkceY;
        Bolum2Dogru = sosyalD; Bolum2Yanlis = sosyalY;
        Bolum3Dogru = matematikD; Bolum3Yanlis = matematikY;
        Bolum4Dogru = fenD; Bolum4Yanlis = fenY;
    }

    public override decimal NetHesapla()
        => BolumNeti(Bolum1Dogru, Bolum1Yanlis)
         + BolumNeti(Bolum2Dogru, Bolum2Yanlis)
         + BolumNeti(Bolum3Dogru, Bolum3Yanlis)
         + BolumNeti(Bolum4Dogru, Bolum4Yanlis);

    /// <summary>ÖSYM yaklaşık TYT katsayıları: Taban 100 + Türkçe(3.3) + Sosyal(3.4) + Mat(3.3) + Fen(3.4)</summary>
    public override decimal PuanHesapla()
    {
        var puan = 100m
            + BolumNeti(Bolum1Dogru, Bolum1Yanlis) * 3.30m
            + BolumNeti(Bolum2Dogru, Bolum2Yanlis) * 3.40m
            + BolumNeti(Bolum3Dogru, Bolum3Yanlis) * 3.30m
            + BolumNeti(Bolum4Dogru, Bolum4Yanlis) * 3.40m;
        return Math.Round(Math.Clamp(puan, 100m, 500m), 2);
    }

    public override Dictionary<string, object> BolumDetaylariGetir() => new()
    {
        ["Türkçe (40)"] = new { dogru = Bolum1Dogru, yanlis = Bolum1Yanlis, net = BolumNeti(Bolum1Dogru, Bolum1Yanlis) },
        ["Sosyal (20)"] = new { dogru = Bolum2Dogru, yanlis = Bolum2Yanlis, net = BolumNeti(Bolum2Dogru, Bolum2Yanlis) },
        ["Matematik (40)"] = new { dogru = Bolum3Dogru, yanlis = Bolum3Yanlis, net = BolumNeti(Bolum3Dogru, Bolum3Yanlis) },
        ["Fen (20)"] = new { dogru = Bolum4Dogru, yanlis = Bolum4Yanlis, net = BolumNeti(Bolum4Dogru, Bolum4Yanlis) }
    };
}

/// <summary>
/// KALITIM (Inheritance) & ÇOK BİÇİMLİLİK (Polymorphism):
/// AYT Deneme Sınavı (Matematik 40, Fen 40, Edebiyat-Sos1 40, Sos2 40).
/// </summary>
public class AytSinavSonucu : SinavSonucu
{
    public override string SinavTuru => "AYT";

    public void SonuclariAyarla(
        int matD, int matY,
        int fenD, int fenY,
        int edebiyatSos1D, int edebiyatSos1Y,
        int sos2D, int sos2Y)
    {
        SoruSiniriDogrula("AYT Matematik", matD, matY, 40);
        SoruSiniriDogrula("AYT Fen", fenD, fenY, 40);
        SoruSiniriDogrula("AYT Edebiyat-Sos1", edebiyatSos1D, edebiyatSos1Y, 40);
        SoruSiniriDogrula("AYT Sosyal-2", sos2D, sos2Y, 40);

        Bolum1Dogru = matD; Bolum1Yanlis = matY;
        Bolum2Dogru = fenD; Bolum2Yanlis = fenY;
        Bolum3Dogru = edebiyatSos1D; Bolum3Yanlis = edebiyatSos1Y;
        Bolum4Dogru = sos2D; Bolum4Yanlis = sos2Y;
    }

    public override decimal NetHesapla()
        => BolumNeti(Bolum1Dogru, Bolum1Yanlis)
         + BolumNeti(Bolum2Dogru, Bolum2Yanlis)
         + BolumNeti(Bolum3Dogru, Bolum3Yanlis)
         + BolumNeti(Bolum4Dogru, Bolum4Yanlis);

    /// <summary>AYT katsayıları (SAY/EA/SOZ ağırlıklı genel hesap): Taban 100 + Net * 3.05 + Mat/Fen katsayı farkı</summary>
    public override decimal PuanHesapla()
    {
        var matNet = BolumNeti(Bolum1Dogru, Bolum1Yanlis);
        var fenNet = BolumNeti(Bolum2Dogru, Bolum2Yanlis);
        var edbNet = BolumNeti(Bolum3Dogru, Bolum3Yanlis);
        var sos2Net = BolumNeti(Bolum4Dogru, Bolum4Yanlis);

        var puan = 100m + (matNet * 3.20m) + (fenNet * 3.10m) + (edbNet * 3.00m) + (sos2Net * 2.95m);
        return Math.Round(Math.Clamp(puan, 100m, 500m), 2);
    }

    public override Dictionary<string, object> BolumDetaylariGetir() => new()
    {
        ["AYT Matematik (40)"] = new { dogru = Bolum1Dogru, yanlis = Bolum1Yanlis, net = BolumNeti(Bolum1Dogru, Bolum1Yanlis) },
        ["AYT Fen (40)"] = new { dogru = Bolum2Dogru, yanlis = Bolum2Yanlis, net = BolumNeti(Bolum2Dogru, Bolum2Yanlis) },
        ["Edebiyat-Sos1 (40)"] = new { dogru = Bolum3Dogru, yanlis = Bolum3Yanlis, net = BolumNeti(Bolum3Dogru, Bolum3Yanlis) },
        ["Sosyal-2 (40)"] = new { dogru = Bolum4Dogru, yanlis = Bolum4Yanlis, net = BolumNeti(Bolum4Dogru, Bolum4Yanlis) }
    };
}
