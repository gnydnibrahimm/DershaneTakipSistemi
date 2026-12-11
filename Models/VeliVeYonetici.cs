namespace DershaneTakipSistemi.Models;

/// <summary>
/// KALITIM (Inheritance): Kisi soyut sınıfından türeyen Veli varlığı.
/// </summary>
public class Veli : Kisi
{
    public string YakinlikDerecesi { get; set; } = "Veli";
    public string Adres { get; set; } = string.Empty;
    public string Meslek { get; set; } = string.Empty;

    public override string RolAdi => "Veli";

    public override string YetkiAciklamasiGetir()
        => "Öğrencinin devamsızlık, sınav başarısı ve ödeme bilgilendirmeleri için birincil iletişim kişisidir.";

    public override string GetOzetBilgi()
        => $"{TamAd} ({YakinlikDerecesi}) — Tel: {Telefon}";
}

/// <summary>
/// KALITIM (Inheritance): Kisi soyut sınıfından türeyen Kurum Yöneticisi varlığı.
/// </summary>
public class Yonetici : Kisi
{
    public string Unvan { get; set; } = "Kurum Müdürü";
    public string Departman { get; set; } = "Yönetim";

    public override string RolAdi => "Yönetici";

    public override string YetkiAciklamasiGetir()
        => "Tüm öğrenci, veli, öğretmen, sınıf, ders programı, yoklama, sınav ve ödeme modüllerinde tam CRUD yetkisine sahiptir.";

    public override string GetOzetBilgi()
        => $"{TamAd} — {Unvan} ({Departman})";
}
