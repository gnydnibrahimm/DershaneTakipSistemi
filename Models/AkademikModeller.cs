namespace DershaneTakipSistemi.Models;

/// <summary>
/// KAPSÜLLEME (Encapsulation): Kontenjan doğrulamalı Sınıf varlığı.
/// </summary>
public class Sinif : BaseEntity
{
    private string _sinifAdi = string.Empty;
    private int _kontenjan = 20;

    public string SinifAdi
    {
        get => _sinifAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Sınıf adı boş bırakılamaz.");
            _sinifAdi = value.Trim();
        }
    }

    public string Seviye { get; set; } = "12. Sınıf";
    public string Alan { get; set; } = "SAY";

    public int Kontenjan
    {
        get => _kontenjan;
        set
        {
            if (value < 1 || value > 100)
                throw new ArgumentException("Sınıf kontenjanı 1 ile 100 arasında olmalıdır.");
            _kontenjan = value;
        }
    }

    public int? DanismanOgretmenId { get; set; }
    public string? DanismanOgretmenAdi { get; set; }
    public int MevcutOgrenciSayisi { get; set; }

    public bool KontenjanDoluMu => MevcutOgrenciSayisi >= Kontenjan;

    public override string GetOzetBilgi()
        => $"{SinifAdi} ({Seviye} / {Alan}) — Doluluk: {MevcutOgrenciSayisi}/{Kontenjan}";
}

public class Ders : BaseEntity
{
    private string _dersAdi = string.Empty;
    private int _haftalikSaat = 2;

    public string DersAdi
    {
        get => _dersAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ders adı boş bırakılamaz.");
            _dersAdi = value.Trim();
        }
    }

    public string Alan { get; set; } = "ORTAK";

    public int HaftalikSaat
    {
        get => _haftalikSaat;
        set
        {
            if (value < 1 || value > 20)
                throw new ArgumentException("Haftalık ders saati 1-20 arasında olmalıdır.");
            _haftalikSaat = value;
        }
    }

    public override string GetOzetBilgi() => $"{DersAdi} ({Alan}, {HaftalikSaat} saat/hafta)";
}

public class DersProgramiKaydi : BaseEntity
{
    public int SinifId { get; set; }
    public string? SinifAdi { get; set; }
    public int DersId { get; set; }
    public string? DersAdi { get; set; }
    public int OgretmenId { get; set; }
    public string? OgretmenAdi { get; set; }
    public string Gun { get; set; } = "Pazartesi";
    public string BaslangicSaati { get; set; } = "09:00";
    public string BitisSaati { get; set; } = "09:45";
    public string Derslik { get; set; } = "D-101";

    public override string GetOzetBilgi()
        => $"{Gun} {BaslangicSaati}-{BitisSaati} | {SinifAdi} — {DersAdi} ({OgretmenAdi}) [{Derslik}]";
}
