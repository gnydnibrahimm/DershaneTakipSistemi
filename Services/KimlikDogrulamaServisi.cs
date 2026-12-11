using System.Security.Cryptography;
using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Models;
using DershaneTakipSistemi.Repositories;

namespace DershaneTakipSistemi.Services;

/// <summary>
/// IKimlikDogrulamaServisi arayüzünün PBKDF2-SHA256 tabanlı somut uygulaması.
/// </summary>
public class KimlikDogrulamaServisi : IKimlikDogrulamaServisi
{
    private readonly KullaniciRepository _kullaniciRepository;

    public KimlikDogrulamaServisi(KullaniciRepository kullaniciRepository)
    {
        _kullaniciRepository = kullaniciRepository;
    }

    public string SifreHashle(string duzMetinSifre)
    {
        if (string.IsNullOrWhiteSpace(duzMetinSifre))
            throw new ArgumentException("Şifre boş olamaz.");

        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(duzMetinSifre, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool SifreDogrula(string duzMetinSifre, string kayitliHash)
    {
        var parcalar = kayitliHash.Split('.');
        if (parcalar.Length != 2) return false;

        var salt = Convert.FromBase64String(parcalar[0]);
        var beklenenHash = Convert.FromBase64String(parcalar[1]);
        var girilenHash = Rfc2898DeriveBytes.Pbkdf2(duzMetinSifre, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(beklenenHash, girilenHash);
    }

    public async Task<Kullanici?> GirisYapAsync(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            return null;

        var kullanici = await _kullaniciRepository.GetByKullaniciAdiAsync(kullaniciAdi);
        if (kullanici is null) return null;

        return SifreDogrula(sifre, kullanici.SifreHash) ? kullanici : null;
    }
}
