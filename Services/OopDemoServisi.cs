using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using DershaneTakipSistemi.Repositories;
using MySqlConnector;

namespace DershaneTakipSistemi.Services;

/// <summary>
/// Derste OOP sunumu için canlı Kalıtım, Kapsülleme, Çok Biçimlilik, Soyutlama ve MySQL İlişkisel Şema verisi üretir.
/// </summary>
public class OopDemoServisi
{
    private readonly OgrenciRepository _ogrenciRepo;
    private readonly OgretmenRepository _ogretmenRepo;
    private readonly VeliRepository _veliRepo;
    private readonly SinavRepository _sinavRepo;
    private readonly DatabaseConnectionFactory _dbFactory;

    public OopDemoServisi(
        OgrenciRepository ogrenciRepo,
        OgretmenRepository ogretmenRepo,
        VeliRepository veliRepo,
        SinavRepository sinavRepo,
        DatabaseConnectionFactory dbFactory)
    {
        _ogrenciRepo = ogrenciRepo;
        _ogretmenRepo = ogretmenRepo;
        _veliRepo = veliRepo;
        _sinavRepo = sinavRepo;
        _dbFactory = dbFactory;
    }

    public async Task<object> GetCanliOopSunumVerisiAsync()
    {
        // 1. ÇOK BİÇİMLİLİK (Polymorphism) — Farklı alt sınıflar ortak soyut List<Kisi> koleksiyonunda toplanır
        var kisiler = new List<Kisi>();
        var ogrenciler = await _ogrenciRepo.GetAllAsync();
        var ogretmenler = await _ogretmenRepo.GetAllAsync();
        var veliler = await _veliRepo.GetAllAsync();

        kisiler.Add(new Yonetici
        {
            Id = 1,
            Ad = "Ahmet",
            Soyad = "Kaya",
            Telefon = "0530 100 00 01",
            Email = "admin@dershane.edu.tr",
            Unvan = "Kurum Müdürü",
            Departman = "Akademik Yönetim"
        });
        kisiler.AddRange(ogretmenler.Take(3));
        kisiler.AddRange(ogrenciler.Take(3));
        kisiler.AddRange(veliler.Take(2));

        // Her biri Kisi referansı üzerinden kendi override ettiği metotları çağırır!
        var kisiPolimorfizmListesi = kisiler.Select(k => new
        {
            sinifAdi = k.GetType().Name,
            tabanSinif = k.GetType().BaseType?.Name,
            rolAdi = k.RolAdi,
            tamAd = k.TamAd,
            ozetBilgi = k.GetOzetBilgi(),
            iletisimKarti = k.IletisimKartiGetir(),
            yetkiAciklamasi = k.YetkiAciklamasiGetir()
        }).ToList();

        // 2. ÇOK BİÇİMLİLİK (Polymorphism) — SinavSonucu referansı üzerinden TYT & AYT Net/Puan hesabı
        var sinavlar = (await _sinavRepo.GetAllAsync()).Take(6).ToList();
        var sinavPolimorfizmListesi = sinavlar.Select(s => new
        {
            sinifAdi = s.GetType().Name,
            tabanSinif = s.GetType().BaseType?.Name,
            sinavTuru = s.SinavTuru,
            sinavAdi = s.SinavAdi,
            ogrenciAdi = s.OgrenciAdi,
            net = s.NetHesapla(),
            puan = s.PuanHesapla(),
            ozetBilgi = s.GetOzetBilgi()
        }).ToList();

        // 3. KAPSÜLLEME (Encapsulation) — İş kuralı koruma testi (canlı exception yakalama)
        var kapsullemeTestleri = new List<object>();
        void TestCalistir(string kural, string giris, Action aksiyon)
        {
            try
            {
                aksiyon();
                kapsullemeTestleri.Add(new { kural, giris, engellendi = false, mesaj = "Kabul edildi" });
            }
            catch (Exception ex)
            {
                kapsullemeTestleri.Add(new { kural, giris, engellendi = true, mesaj = ex.Message });
            }
        }

        TestCalistir("Kisi.TcKimlikNo (11 Hane Kontrolü)", "TcKimlikNo = \"12345\"",
            () => _ = new Ogrenci { Ad = "Test", Soyad = "Öğrenci", TcKimlikNo = "12345" });
        TestCalistir("TytSinavSonucu (Max 40 Soru Sınırı)", "Türkçe: 35 Doğru + 10 Yanlış",
            () => { var t = new TytSinavSonucu(); t.SonuclariAyarla(35, 10, 0, 0, 0, 0, 0, 0); });
        TestCalistir("Odeme.OdemeAl (Fazla Ödeme Engeli)", "Toplam 1000 TL için 1500 TL ödeme",
            () => { var od = new Odeme { ToplamTutar = 1000m }; od.OdemeAl(1500m); });
        TestCalistir("Sinif.Kontenjan (1-100 Sınırı)", "Kontenjan = 250",
            () => _ = new Sinif { SinifAdi = "Test", Kontenjan = 250 });

        // 4. MySQL İlişkisel Tablo ve Foreign Key Bilgileri (canlı veritabanından!)
        var tablolar = new List<object>();
        var foreignKeys = new List<object>();

        await using var conn = await _dbFactory.CreateOpenConnectionAsync();
        string[] tabloAdlari =
        [
            "veliler", "ogretmenler", "siniflar", "ogrenciler", "dersler",
            "ders_programi", "yoklamalar", "sinav_sonuclari", "odemeler", "kullanicilar"
        ];

        foreach (var tablo in tabloAdlari)
        {
            await using var cmd = new MySqlCommand($"SELECT COUNT(*) FROM `{tablo}`", conn);
            var adet = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            tablolar.Add(new { tabloAdi = tablo, kayitSayisi = adet });
        }

        await using (var fkCmd = new MySqlCommand(
            @"SELECT TABLE_NAME, COLUMN_NAME, CONSTRAINT_NAME, REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME
              FROM information_schema.KEY_COLUMN_USAGE
              WHERE TABLE_SCHEMA = DATABASE() AND REFERENCED_TABLE_NAME IS NOT NULL
              ORDER BY TABLE_NAME, COLUMN_NAME", conn))
        await using (var r = await fkCmd.ExecuteReaderAsync())
        {
            while (await r.ReadAsync())
            {
                foreignKeys.Add(new
                {
                    tablo = r.GetString("TABLE_NAME"),
                    sutun = r.GetString("COLUMN_NAME"),
                    kisitAdi = r.GetString("CONSTRAINT_NAME"),
                    hedefTablo = r.GetString("REFERENCED_TABLE_NAME"),
                    hedefSutun = r.GetString("REFERENCED_COLUMN_NAME")
                });
            }
        }

        return new
        {
            ilkeler = new[]
            {
                new { ad = "Soyutlama (Abstraction)", ornekler = "BaseEntity, Kisi, SinavSonucu, BaseRepository<T>, IRepository<T>, IOdemeHesaplayici, IKimlikDogrulamaServisi" },
                new { ad = "Kalıtım (Inheritance)", ornekler = "BaseEntity → Kisi → (Ogrenci, Ogretmen, Veli, Yonetici) | BaseEntity → SinavSonucu → (TytSinavSonucu, AytSinavSonucu)" },
                new { ad = "Kapsülleme (Encapsulation)", ornekler = "Private alanlar + kontrollü setter'lar (TC, Email, Kontenjan, Soru Sınırı) + private set ile Odeme.OdemeAl() & Kullanici.SifreHash" },
                new { ad = "Çok Biçimlilik (Polymorphism)", ornekler = "Kisi.GetOzetBilgi() / RolAdi / YetkiAciklamasiGetir(), SinavSonucu.NetHesapla() / PuanHesapla(), IOdemeHesaplayici.TaksitPlaniOlustur() overload" }
            },
            kisiPolimorfizmListesi,
            sinavPolimorfizmListesi,
            kapsullemeTestleri,
            veritabani = new { motor = "MySQL 8.0", veritabaniAdi = conn.Database, tablolar, foreignKeys }
        };
    }
}
