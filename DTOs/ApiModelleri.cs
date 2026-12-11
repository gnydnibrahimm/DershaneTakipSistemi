namespace DershaneTakipSistemi.DTOs;

public record GirisIstegi(string KullaniciAdi, string Sifre);

public record OgrenciIstegi(
    string OgrenciNo,
    string Ad,
    string Soyad,
    string? TcKimlikNo,
    string? Telefon,
    string? Email,
    string Alan,
    int? SinifId,
    int? VeliId,
    DateTime? KayitTarihi,
    bool AktifMi = true);

public record VeliIstegi(
    string Ad,
    string Soyad,
    string? TcKimlikNo,
    string Telefon,
    string? Email,
    string YakinlikDerecesi,
    string? Adres,
    string? Meslek);

public record OgretmenIstegi(
    string Ad,
    string Soyad,
    string? TcKimlikNo,
    string Telefon,
    string? Email,
    string Brans,
    decimal Maas,
    DateTime? IseBaslamaTarihi);

public record SinifIstegi(
    string SinifAdi,
    string Seviye,
    string Alan,
    int Kontenjan,
    int? DanismanOgretmenId);

public record DersIstegi(string DersAdi, string Alan, int HaftalikSaat);

public record DersProgramiIstegi(
    int SinifId,
    int DersId,
    int OgretmenId,
    string Gun,
    string BaslangicSaati,
    string BitisSaati,
    string Derslik);

public record YoklamaSatirIstegi(int OgrenciId, string Durum, string? Aciklama);
public record TopluYoklamaIstegi(int DersProgramiId, DateTime Tarih, List<YoklamaSatirIstegi> Kayitlar);

public record SinavIstegi(
    int OgrenciId,
    string SinavAdi,
    string SinavTuru,
    DateTime SinavTarihi,
    int Bolum1Dogru, int Bolum1Yanlis,
    int Bolum2Dogru, int Bolum2Yanlis,
    int Bolum3Dogru, int Bolum3Yanlis,
    int Bolum4Dogru, int Bolum4Yanlis);

public record TaksitPlaniIstegi(
    int OgrenciId,
    string Aciklama,
    decimal ToplamTutar,
    int TaksitSayisi,
    DateTime BaslangicTarihi,
    decimal Pesinat = 0,
    decimal IndirimOrani = 0);

public record OdemeTahsilatIstegi(decimal Tutar);
