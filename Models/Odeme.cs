namespace DershaneTakipSistemi.Models;

public enum OdemeDurumu
{
    Bekliyor,
    KismiOdendi,
    Odendi,
    Gecikti
}

/// <summary>
/// KAPSÜLLEME (Encapsulation):
/// Ödeme tutarı, ödenen miktar ve durum geçişleri yalnızca kontrollü iş kurallarıyla değiştirilir.
/// </summary>
public class Odeme : BaseEntity
{
    private decimal _toplamTutar;
    private decimal _odenenTutar;

    public int OgrenciId { get; set; }
    public string? OgrenciAdi { get; set; }
    public string? OgrenciNo { get; set; }
    public string Aciklama { get; set; } = "Dershane Kayıt Taksiti";

    public decimal ToplamTutar
    {
        get => _toplamTutar;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Taksit tutarı sıfırdan büyük olmalıdır.");
            _toplamTutar = Math.Round(value, 2);
        }
    }

    public decimal OdenenTutar
    {
        get => _odenenTutar;
        private set => _odenenTutar = Math.Round(Math.Max(0, value), 2);
    }

    public decimal KalanTutar => Math.Max(0, Math.Round(ToplamTutar - OdenenTutar, 2));
    public int TaksitNo { get; set; } = 1;
    public int ToplamTaksit { get; set; } = 1;
    public DateTime SonOdemeTarihi { get; set; } = DateTime.Today.AddMonths(1);
    public DateTime? OdemeTarihi { get; private set; }
    public OdemeDurumu Durum { get; private set; } = OdemeDurumu.Bekliyor;
    public string DurumMetni => Durum.ToString();

    /// <summary>Veritabanından okurken durumu güvenli biçimde yükler.</summary>
    public void VeritabanindanYukle(decimal odenenTutar, DateTime? odemeTarihi, string durumStr)
    {
        OdenenTutar = odenenTutar;
        OdemeTarihi = odemeTarihi;
        if (Enum.TryParse<OdemeDurumu>(durumStr, true, out var d))
            Durum = d;
        GecikmeKontrolEt();
    }

    /// <summary>
    /// KAPSÜLLEME: Kısmi veya tam tahsilat alır, fazla ödemeyi engeller ve durumu otomatik günceller.
    /// </summary>
    public void OdemeAl(decimal miktar)
    {
        if (miktar <= 0)
            throw new ArgumentException("Ödeme miktarı sıfırdan büyük olmalıdır.");
        if (miktar > KalanTutar + 0.01m)
            throw new InvalidOperationException($"Ödeme miktarı kalan borcu ({KalanTutar:N2} TL) aşamaz.");

        OdenenTutar = Math.Min(ToplamTutar, OdenenTutar + miktar);
        OdemeTarihi = DateTime.Now;
        Durum = KalanTutar <= 0.01m ? OdemeDurumu.Odendi : OdemeDurumu.KismiOdendi;
        GuncellemeDamgasiVur();
    }

    public void GecikmeKontrolEt()
    {
        if (Durum != OdemeDurumu.Odendi && SonOdemeTarihi.Date < DateTime.Today)
            Durum = OdemeDurumu.Gecikti;
    }

    public override string GetOzetBilgi()
        => $"{OgrenciAdi} | Taksit {TaksitNo}/{ToplamTaksit} — {OdenenTutar:N2}/{ToplamTutar:N2} TL ({Durum})";
}
