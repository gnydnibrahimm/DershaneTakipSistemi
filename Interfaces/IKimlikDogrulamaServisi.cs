using DershaneTakipSistemi.Models;

namespace DershaneTakipSistemi.Interfaces;

/// <summary>
/// SOYUTLAMA (Abstraction):
/// Kimlik doğrulama ve parola özetleme (hashing) işlemlerini tanımlar.
/// </summary>
public interface IKimlikDogrulamaServisi
{
    string SifreHashle(string duzMetinSifre);
    bool SifreDogrula(string duzMetinSifre, string kayitliHash);
    Task<Kullanici?> GirisYapAsync(string kullaniciAdi, string sifre);
}
