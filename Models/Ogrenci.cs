namespace DershaneTakipSistemi.Models;

/// <summary>
/// KALITIM (Inheritance) & ÇOK BİÇİMLİLİK (Polymorphism) & KAPSÜLLEME (Encapsulation):
/// Kisi soyut sınıfından türeyen Öğrenci varlığı.
/// </summary>
public class Ogrenci : Kisi
{
    private static readonly string[] GecerliAlanlar = ["SAY", "EA", "SOZ", "DIL", "TYT"];
    private string _alan = "SAY";
    private string _ogrenciNo = string.Empty;

    public string OgrenciNo
    {
        get => _ogrenciNo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Öğrenci numarası boş olamaz.");
            _ogrenciNo = value.Trim().ToUpperInvariant();
        }
    }

    public string Alan
    {
        get => _alan;
        set
        {
            var normalized = (value ?? "SAY").Trim().ToUpperInvariant();
            if (!GecerliAlanlar.Contains(normalized))
                throw new ArgumentException($"Geçersiz alan: {value}. Geçerli alanlar: {string.Join(", ", GecerliAlanlar)}");
            _alan = normalized;
        }
    }

    public int? SinifId { get; set; }
    public string? SinifAdi { get; set; }
    public int? VeliId { get; set; }
    public string? VeliAdSoyad { get; set; }
    public string? VeliTelefon { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.Today;
    public bool AktifMi { get; set; } = true;

    public override string RolAdi => "Öğrenci";

    public override string YetkiAciklamasiGetir()
        => "Kendi ders programını, devamsızlık geçmişini, TYT/AYT deneme sonuçlarını ve taksit durumunu görüntüleyebilir.";

    public override string GetOzetBilgi()
        => $"[{OgrenciNo}] {TamAd} — Alan: {Alan}, Sınıf: {SinifAdi ?? "Atanmadı"} ({(AktifMi ? "Aktif" : "Pasif")})";

    public override string IletisimKartiGetir()
        => $"{base.IletisimKartiGetir()} | No: {OgrenciNo} | Veli: {VeliAdSoyad ?? "-"}";

    /// <summary>KAPSÜLLEME: Sınıf değişikliğini kontrollü metot ile uygular.</summary>
    public void SinifDegistir(int? yeniSinifId)
    {
        SinifId = yeniSinifId;
        GuncellemeDamgasiVur();
    }

    public void DurumDegistir(bool aktif)
    {
        AktifMi = aktif;
        GuncellemeDamgasiVur();
    }
}
