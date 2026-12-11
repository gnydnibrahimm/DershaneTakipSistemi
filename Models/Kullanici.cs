namespace DershaneTakipSistemi.Models;

public enum KullaniciRolu
{
    Yonetici,
    Ogretmen,
    Ogrenci
}

/// <summary>
/// KAPSÜLLEME (Encapsulation):
/// Şifre hash değeri dışarıdan doğrudan değiştirilemez; yalnızca SifreHashAyarla üzerinden yönetilir.
/// </summary>
public class Kullanici : BaseEntity
{
    private string _kullaniciAdi = string.Empty;

    public string KullaniciAdi
    {
        get => _kullaniciAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalıdır.");
            _kullaniciAdi = value.Trim().ToLowerInvariant();
        }
    }

    public string SifreHash { get; private set; } = string.Empty;
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Ogrenci;
    public string RolMetni => Rol.ToString();
    public int? KisiId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;

    public void SifreHashAyarla(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Şifre özeti boş olamaz.");
        SifreHash = hash;
    }

    public override string GetOzetBilgi()
        => $"{KullaniciAdi} ({AdSoyad} — {Rol})";
}
