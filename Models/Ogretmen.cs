namespace DershaneTakipSistemi.Models;

/// <summary>
/// KALITIM (Inheritance) & KAPSÜLLEME (Encapsulation):
/// Kisi soyut sınıfından türeyen Öğretmen varlığı.
/// </summary>
public class Ogretmen : Kisi
{
    private string _brans = string.Empty;
    private decimal _maas;

    public string Brans
    {
        get => _brans;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Öğretmen branşı boş bırakılamaz.");
            _brans = value.Trim();
        }
    }

    public decimal Maas
    {
        get => _maas;
        set
        {
            if (value < 0)
                throw new ArgumentException("Maaş negatif olamaz.");
            _maas = value;
        }
    }

    public DateTime IseBaslamaTarihi { get; set; } = DateTime.Today;

    public override string RolAdi => "Öğretmen";

    public override string YetkiAciklamasiGetir()
        => "Sınıfları ve haftalık ders programını görüntüler, yoklama alır, TYT/AYT deneme sonuçlarını sisteme girer.";

    public override string GetOzetBilgi()
        => $"{TamAd} — Branş: {Brans} (Başlangıç: {IseBaslamaTarihi:dd.MM.yyyy})";

    public void MaasGuncelle(decimal yeniMaas)
    {
        if (yeniMaas <= 0)
            throw new ArgumentException("Yeni maaş sıfırdan büyük olmalıdır.");
        Maas = yeniMaas;
        GuncellemeDamgasiVur();
    }
}
