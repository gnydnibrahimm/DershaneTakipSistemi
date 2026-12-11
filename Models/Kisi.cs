using System.Text.RegularExpressions;

namespace DershaneTakipSistemi.Models;

/// <summary>
/// SOYUTLAMA (Abstraction) & KAPSÜLLEME (Encapsulation):
/// Dershanedeki tüm gerçek kişilerin (Öğrenci, Öğretmen, Veli, Yönetici) ortak soyut taban sınıfı.
/// Private alanlar ve doğrulamalı property setter'ları ile veri bütünlüğü kapsüllenir.
/// </summary>
public abstract class Kisi : BaseEntity
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _tcKimlikNo = string.Empty;
    private string _telefon = string.Empty;
    private string _email = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad alanı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Soyad alanı boş bırakılamaz.");
            _soyad = value.Trim();
        }
    }

    /// <summary>
    /// KAPSÜLLEME: TC Kimlik Numarasının 11 haneli sayısal formatta olmasını zorunlu kılar.
    /// </summary>
    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            var temiz = (value ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(temiz) && !Regex.IsMatch(temiz, @"^\d{11}$"))
                throw new ArgumentException("TC Kimlik No tam olarak 11 rakamdan oluşmalıdır.");
            _tcKimlikNo = temiz;
        }
    }

    public string Telefon
    {
        get => _telefon;
        set => _telefon = (value ?? string.Empty).Trim();
    }

    /// <summary>
    /// KAPSÜLLEME: E-posta girilmişse temel '@' formatını denetler.
    /// </summary>
    public string Email
    {
        get => _email;
        set
        {
            var temiz = (value ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(temiz) && (!temiz.Contains('@') || !temiz.Contains('.')))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _email = temiz;
        }
    }

    public string TamAd => $"{Ad} {Soyad}".Trim();

    /// <summary>
    /// ÇOK BİÇİMLİLİK (Polymorphism): Her alt sınıf kendi kurumsal rol adını döndürür.
    /// </summary>
    public abstract string RolAdi { get; }

    /// <summary>
    /// ÇOK BİÇİMLİLİK (Polymorphism): Her kişi türünün sistemdeki yetki kapsamını döndürür.
    /// </summary>
    public abstract string YetkiAciklamasiGetir();

    /// <summary>
    /// Sanal (virtual) metot: Alt sınıflar isteğe bağlı olarak ezebilir (override).
    /// </summary>
    public virtual string IletisimKartiGetir()
    {
        return $"{TamAd} ({RolAdi}) - Tel: {(string.IsNullOrEmpty(Telefon) ? "Belirtilmedi" : Telefon)}";
    }
}
