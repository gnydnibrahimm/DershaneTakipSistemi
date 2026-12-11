using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Database;

/// <summary>
/// Uygulama açıldığında MySQL tablolarının varlığını doğrular ve veritabanı boşsa sunuma hazır gerçekçi demo verileri yükler.
/// </summary>
public class DatabaseInitializer
{
    private readonly DatabaseConnectionFactory _connectionFactory;
    private readonly IKimlikDogrulamaServisi _authService;

    public DatabaseInitializer(DatabaseConnectionFactory connectionFactory, IKimlikDogrulamaServisi authService)
    {
        _connectionFactory = connectionFactory;
        _authService = authService;
    }

    public async Task InitializeAsync()
    {
        await using var conn = await _connectionFactory.CreateOpenConnectionAsync();

        var schemaPath = Path.Combine(AppContext.BaseDirectory, "Database", "schema.sql");
        if (!File.Exists(schemaPath))
            schemaPath = Path.Combine(Directory.GetCurrentDirectory(), "Database", "schema.sql");

        var sql = await File.ReadAllTextAsync(schemaPath);
        // CREATE DATABASE ve USE satırlarını zaten bağlı olduğumuz veritabanında atla
        var statements = sql
            .Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrWhiteSpace(s)
                     && !s.StartsWith("CREATE DATABASE", StringComparison.OrdinalIgnoreCase)
                     && !s.StartsWith("USE ", StringComparison.OrdinalIgnoreCase));

        foreach (var stmt in statements)
        {
            await using var cmd = new MySqlCommand(stmt, conn);
            await cmd.ExecuteNonQueryAsync();
        }

        // Kullanıcı tablosu boşsa demo verilerini yükle
        await using var countCmd = new MySqlCommand("SELECT COUNT(*) FROM kullanicilar", conn);
        var existingUsers = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
        if (existingUsers == 0)
        {
            await SeedDemoDataAsync(conn);
        }
    }

    private async Task SeedDemoDataAsync(MySqlConnection conn)
    {
        // 1. Veliler
        var veliIds = new List<int>();
        var veliler = new[]
        {
            ("Mehmet", "Yılmaz", "12345678901", "0532 411 22 33", "mehmet.yilmaz@ornek.com", "Baba", "Çankaya, Ankara", "Mühendis"),
            ("Fatma", "Kaya", "23456789012", "0533 522 33 44", "fatma.kaya@ornek.com", "Anne", "Kadıköy, İstanbul", "Öğretmen"),
            ("Hakan", "Demir", "34567890123", "0535 633 44 55", "hakan.demir@ornek.com", "Baba", "Bornova, İzmir", "Doktor"),
            ("Ayşe", "Şahin", "45678901234", "0536 744 55 66", "ayse.sahin@ornek.com", "Anne", "Nilüfer, Bursa", "Eczacı")
        };

        foreach (var v in veliler)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO veliler (ad, soyad, tc_kimlik_no, telefon, email, yakinlik_derecesi, adres, meslek)
                  VALUES (@ad, @soyad, @tc, @tel, @email, @yak, @adr, @mes); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@ad", v.Item1);
            cmd.Parameters.AddWithValue("@soyad", v.Item2);
            cmd.Parameters.AddWithValue("@tc", v.Item3);
            cmd.Parameters.AddWithValue("@tel", v.Item4);
            cmd.Parameters.AddWithValue("@email", v.Item5);
            cmd.Parameters.AddWithValue("@yak", v.Item6);
            cmd.Parameters.AddWithValue("@adr", v.Item7);
            cmd.Parameters.AddWithValue("@mes", v.Item8);
            veliIds.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));
        }

        // 2. Öğretmenler
        var ogretmenIds = new List<int>();
        var ogretmenler = new[]
        {
            ("Selin", "Aydın", "51234567890", "0541 210 11 22", "selin.aydin@dershane.edu.tr", "Matematik", 48000m, "2022-09-01"),
            ("Burak", "Çelik", "52345678901", "0542 320 22 33", "burak.celik@dershane.edu.tr", "Fizik", 45000m, "2023-08-15"),
            ("Zeynep", "Arslan", "53456789012", "0543 430 33 44", "zeynep.arslan@dershane.edu.tr", "Türkçe / Edebiyat", 44000m, "2021-09-01"),
            ("Emre", "Koç", "54567890123", "0544 540 44 55", "emre.koc@dershane.edu.tr", "Kimya", 43500m, "2024-02-01")
        };

        foreach (var o in ogretmenler)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO ogretmenler (ad, soyad, tc_kimlik_no, telefon, email, brans, maas, ise_baslama_tarihi)
                  VALUES (@ad, @soyad, @tc, @tel, @email, @brans, @maas, @tarih); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@ad", o.Item1);
            cmd.Parameters.AddWithValue("@soyad", o.Item2);
            cmd.Parameters.AddWithValue("@tc", o.Item3);
            cmd.Parameters.AddWithValue("@tel", o.Item4);
            cmd.Parameters.AddWithValue("@email", o.Item5);
            cmd.Parameters.AddWithValue("@brans", o.Item6);
            cmd.Parameters.AddWithValue("@maas", o.Item7);
            cmd.Parameters.AddWithValue("@tarih", o.Item8);
            ogretmenIds.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));
        }

        // 3. Sınıflar
        var sinifIds = new List<int>();
        var siniflar = new[]
        {
            ("12-SAY-A", "12. Sınıf", "SAY", 18, ogretmenIds[0]),
            ("12-EA-A", "12. Sınıf", "EA", 20, ogretmenIds[2]),
            ("MEZUN-SAY", "Mezun", "SAY", 16, ogretmenIds[1])
        };

        foreach (var s in siniflar)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO siniflar (sinif_adi, seviye, alan, kontenjan, danisman_ogretmen_id)
                  VALUES (@adi, @sev, @alan, @kont, @dan); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@adi", s.Item1);
            cmd.Parameters.AddWithValue("@sev", s.Item2);
            cmd.Parameters.AddWithValue("@alan", s.Item3);
            cmd.Parameters.AddWithValue("@kont", s.Item4);
            cmd.Parameters.AddWithValue("@dan", s.Item5);
            sinifIds.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));
        }

        // 4. Dersler
        var dersIds = new List<int>();
        var dersler = new[]
        {
            ("TYT-AYT Matematik", "SAY", 6),
            ("Fizik", "SAY", 4),
            ("Türkçe & Paragraf", "ORTAK", 4),
            ("Kimya", "SAY", 3),
            ("Türk Dili ve Edebiyatı", "EA", 4),
            ("Geometri", "ORTAK", 2)
        };

        foreach (var d in dersler)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO dersler (ders_adi, alan, haftalik_saat)
                  VALUES (@adi, @alan, @saat); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@adi", d.Item1);
            cmd.Parameters.AddWithValue("@alan", d.Item2);
            cmd.Parameters.AddWithValue("@saat", d.Item3);
            dersIds.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));
        }

        // 5. Öğrenciler
        var ogrenciIds = new List<int>();
        var ogrenciler = new[]
        {
            ("2026-101", "Kerem", "Yılmaz", "61111111111", "0551 101 11 11", "kerem.yilmaz@ogrenci.edu.tr", "SAY", sinifIds[0], veliIds[0], "2026-09-05"),
            ("2026-102", "Elif", "Kaya", "62222222222", "0552 102 22 22", "elif.kaya@ogrenci.edu.tr", "SAY", sinifIds[0], veliIds[1], "2026-09-06"),
            ("2026-103", "Mert", "Demir", "63333333333", "0553 103 33 33", "mert.demir@ogrenci.edu.tr", "SAY", sinifIds[0], veliIds[2], "2026-09-07"),
            ("2026-104", "Defne", "Şahin", "64444444444", "0554 104 44 44", "defne.sahin@ogrenci.edu.tr", "EA", sinifIds[1], veliIds[3], "2026-09-08"),
            ("2026-105", "Arda", "Öztürk", "65555555555", "0555 105 55 55", "arda.ozturk@ogrenci.edu.tr", "EA", sinifIds[1], veliIds[0], "2026-09-10"),
            ("2026-106", "Zehra", "Aksoy", "66666666666", "0556 106 66 66", "zehra.aksoy@ogrenci.edu.tr", "SAY", sinifIds[2], veliIds[1], "2026-09-12")
        };

        foreach (var ogr in ogrenciler)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO ogrenciler (ogrenci_no, ad, soyad, tc_kimlik_no, telefon, email, alan, sinif_id, veli_id, kayit_tarihi, aktif_mi)
                  VALUES (@no, @ad, @soyad, @tc, @tel, @email, @alan, @sid, @vid, @kt, 1); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@no", ogr.Item1);
            cmd.Parameters.AddWithValue("@ad", ogr.Item2);
            cmd.Parameters.AddWithValue("@soyad", ogr.Item3);
            cmd.Parameters.AddWithValue("@tc", ogr.Item4);
            cmd.Parameters.AddWithValue("@tel", ogr.Item5);
            cmd.Parameters.AddWithValue("@email", ogr.Item6);
            cmd.Parameters.AddWithValue("@alan", ogr.Item7);
            cmd.Parameters.AddWithValue("@sid", ogr.Item8);
            cmd.Parameters.AddWithValue("@vid", ogr.Item9);
            cmd.Parameters.AddWithValue("@kt", ogr.Item10);
            ogrenciIds.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));
        }

        // 6. Haftalık Ders Programı
        var programIds = new List<int>();
        var programlar = new[]
        {
            (sinifIds[0], dersIds[0], ogretmenIds[0], "Pazartesi", "09:00", "10:30", "D-101"),
            (sinifIds[0], dersIds[1], ogretmenIds[1], "Pazartesi", "10:45", "12:15", "D-101"),
            (sinifIds[0], dersIds[2], ogretmenIds[2], "Salı",      "09:00", "10:30", "D-101"),
            (sinifIds[0], dersIds[3], ogretmenIds[3], "Çarşamba",  "13:30", "15:00", "LAB-1"),
            (sinifIds[0], dersIds[5], ogretmenIds[0], "Perşembe",  "09:00", "10:30", "D-101"),
            (sinifIds[1], dersIds[4], ogretmenIds[2], "Pazartesi", "09:00", "10:30", "D-202"),
            (sinifIds[1], dersIds[0], ogretmenIds[0], "Salı",      "10:45", "12:15", "D-202"),
            (sinifIds[2], dersIds[1], ogretmenIds[1], "Cuma",      "10:45", "12:15", "D-301")
        };

        foreach (var p in programlar)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO ders_programi (sinif_id, ders_id, ogretmen_id, gun, baslangic_saati, bitis_saati, derslik)
                  VALUES (@sid, @did, @oid, @gun, @bas, @bit, @derslik); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@sid", p.Item1);
            cmd.Parameters.AddWithValue("@did", p.Item2);
            cmd.Parameters.AddWithValue("@oid", p.Item3);
            cmd.Parameters.AddWithValue("@gun", p.Item4);
            cmd.Parameters.AddWithValue("@bas", p.Item5);
            cmd.Parameters.AddWithValue("@bit", p.Item6);
            cmd.Parameters.AddWithValue("@derslik", p.Item7);
            programIds.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));
        }

        // 7. Yoklamalar
        var bugun = DateTime.Today;
        var yoklamalar = new[]
        {
            (ogrenciIds[0], programIds[0], bugun.AddDays(-4), "Geldi", ""),
            (ogrenciIds[1], programIds[0], bugun.AddDays(-4), "Geldi", ""),
            (ogrenciIds[2], programIds[0], bugun.AddDays(-4), "GecKaldi", "10 dk gecikme"),
            (ogrenciIds[0], programIds[1], bugun.AddDays(-3), "Geldi", ""),
            (ogrenciIds[1], programIds[1], bugun.AddDays(-3), "Gelmedi", "Veliye bilgi verildi"),
            (ogrenciIds[2], programIds[1], bugun.AddDays(-3), "Geldi", ""),
            (ogrenciIds[0], programIds[2], bugun.AddDays(-1), "Geldi", ""),
            (ogrenciIds[1], programIds[2], bugun.AddDays(-1), "Geldi", ""),
            (ogrenciIds[2], programIds[2], bugun.AddDays(-1), "Izinli", "Sağlık raporu"),
            (ogrenciIds[3], programIds[5], bugun.AddDays(-1), "Geldi", ""),
            (ogrenciIds[4], programIds[5], bugun.AddDays(-1), "Geldi", ""),
            (ogrenciIds[5], programIds[7], bugun,             "Geldi", "")
        };

        foreach (var y in yoklamalar)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO yoklamalar (ogrenci_id, ders_programi_id, tarih, durum, aciklama)
                  VALUES (@oid, @pid, @tarih, @durum, @aciklama);", conn);
            cmd.Parameters.AddWithValue("@oid", y.Item1);
            cmd.Parameters.AddWithValue("@pid", y.Item2);
            cmd.Parameters.AddWithValue("@tarih", y.Item3.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@durum", y.Item4);
            cmd.Parameters.AddWithValue("@aciklama", y.Item5);
            await cmd.ExecuteNonQueryAsync();
        }

        // 8. Deneme Sınavı Sonuçları (TYT & AYT polimorfik sınıflarıyla hesaplanarak kaydedilir)
        var sinavListesi = new List<SinavSonucu>();

        void TytEkle(int ogrId, string ad, DateTime tarih, int tD, int tY, int sD, int sY, int mD, int mY, int fD, int fY)
        {
            var tyt = new TytSinavSonucu { OgrenciId = ogrId, SinavAdi = ad, SinavTarihi = tarih };
            tyt.SonuclariAyarla(tD, tY, sD, sY, mD, mY, fD, fY);
            sinavListesi.Add(tyt);
        }

        void AytEkle(int ogrId, string ad, DateTime tarih, int mD, int mY, int fD, int fY, int eD, int eY, int s2D, int s2Y)
        {
            var ayt = new AytSinavSonucu { OgrenciId = ogrId, SinavAdi = ad, SinavTarihi = tarih };
            ayt.SonuclariAyarla(mD, mY, fD, fY, eD, eY, s2D, s2Y);
            sinavListesi.Add(ayt);
        }

        TytEkle(ogrenciIds[0], "Kurum Geneli TYT-1", bugun.AddDays(-42), 31, 5, 15, 3, 28, 4, 14, 4);
        TytEkle(ogrenciIds[0], "Kurum Geneli TYT-2", bugun.AddDays(-24), 34, 4, 16, 2, 32, 3, 16, 2);
        TytEkle(ogrenciIds[0], "Kurum Geneli TYT-3", bugun.AddDays(-7),  36, 2, 17, 2, 35, 2, 18, 1);
        AytEkle(ogrenciIds[0], "Alan Denemesi AYT-1", bugun.AddDays(-12), 33, 4, 31, 5, 0, 0, 0, 0);

        TytEkle(ogrenciIds[1], "Kurum Geneli TYT-2", bugun.AddDays(-24), 35, 3, 17, 2, 30, 4, 17, 2);
        TytEkle(ogrenciIds[1], "Kurum Geneli TYT-3", bugun.AddDays(-7),  37, 2, 18, 1, 33, 3, 18, 2);
        AytEkle(ogrenciIds[1], "Alan Denemesi AYT-1", bugun.AddDays(-12), 31, 5, 34, 3, 0, 0, 0, 0);

        TytEkle(ogrenciIds[2], "Kurum Geneli TYT-3", bugun.AddDays(-7),  28, 6, 13, 4, 26, 6, 12, 4);
        TytEkle(ogrenciIds[3], "Kurum Geneli TYT-3", bugun.AddDays(-7),  35, 3, 18, 1, 22, 4, 9, 3);
        AytEkle(ogrenciIds[3], "Alan Denemesi AYT-1", bugun.AddDays(-12), 25, 4, 0, 0, 34, 3, 0, 0);
        TytEkle(ogrenciIds[5], "Kurum Geneli TYT-3", bugun.AddDays(-7),  34, 4, 16, 2, 36, 2, 17, 2);

        foreach (var s in sinavListesi)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO sinav_sonuclari
                  (ogrenci_id, sinav_adi, sinav_turu, sinav_tarihi,
                   bolum1_dogru, bolum1_yanlis, bolum2_dogru, bolum2_yanlis,
                   bolum3_dogru, bolum3_yanlis, bolum4_dogru, bolum4_yanlis,
                   toplam_net, hesaplanan_puan)
                  VALUES (@oid, @ad, @tur, @tar, @b1d, @b1y, @b2d, @b2y, @b3d, @b3y, @b4d, @b4y, @net, @puan);", conn);
            cmd.Parameters.AddWithValue("@oid", s.OgrenciId);
            cmd.Parameters.AddWithValue("@ad", s.SinavAdi);
            cmd.Parameters.AddWithValue("@tur", s.SinavTuru);
            cmd.Parameters.AddWithValue("@tar", s.SinavTarihi.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@b1d", s.Bolum1Dogru);
            cmd.Parameters.AddWithValue("@b1y", s.Bolum1Yanlis);
            cmd.Parameters.AddWithValue("@b2d", s.Bolum2Dogru);
            cmd.Parameters.AddWithValue("@b2y", s.Bolum2Yanlis);
            cmd.Parameters.AddWithValue("@b3d", s.Bolum3Dogru);
            cmd.Parameters.AddWithValue("@b3y", s.Bolum3Yanlis);
            cmd.Parameters.AddWithValue("@b4d", s.Bolum4Dogru);
            cmd.Parameters.AddWithValue("@b4y", s.Bolum4Yanlis);
            cmd.Parameters.AddWithValue("@net", s.NetHesapla());
            cmd.Parameters.AddWithValue("@puan", s.PuanHesapla());
            await cmd.ExecuteNonQueryAsync();
        }

        // 9. Ödemeler & Taksitler
        var odemeler = new[]
        {
            (ogrenciIds[0], "2026-2027 YKS Paketi", 9500m, 9500m, 1, 4, bugun.AddDays(-60), (DateTime?)bugun.AddDays(-62), "Odendi"),
            (ogrenciIds[0], "2026-2027 YKS Paketi", 9500m, 9500m, 2, 4, bugun.AddDays(-30), (DateTime?)bugun.AddDays(-31), "Odendi"),
            (ogrenciIds[0], "2026-2027 YKS Paketi", 9500m, 4500m, 3, 4, bugun.AddDays(5),   (DateTime?)bugun.AddDays(-2),  "KismiOdendi"),
            (ogrenciIds[0], "2026-2027 YKS Paketi", 9500m, 0m,    4, 4, bugun.AddDays(35),  (DateTime?)null,               "Bekliyor"),

            (ogrenciIds[1], "2026-2027 YKS Paketi", 9000m, 9000m, 1, 3, bugun.AddDays(-40), (DateTime?)bugun.AddDays(-41), "Odendi"),
            (ogrenciIds[1], "2026-2027 YKS Paketi", 9000m, 0m,    2, 3, bugun.AddDays(-5),  (DateTime?)null,               "Gecikti"),
            (ogrenciIds[1], "2026-2027 YKS Paketi", 9000m, 0m,    3, 3, bugun.AddDays(25),  (DateTime?)null,               "Bekliyor"),

            (ogrenciIds[2], "2026-2027 YKS Paketi", 10000m, 10000m, 1, 2, bugun.AddDays(-20), (DateTime?)bugun.AddDays(-22), "Odendi"),
            (ogrenciIds[2], "2026-2027 YKS Paketi", 10000m, 0m,     2, 2, bugun.AddDays(-2),  (DateTime?)null,               "Gecikti"),

            (ogrenciIds[3], "EA Hazırlık Paketi",   8500m, 8500m, 1, 2, bugun.AddDays(-15), (DateTime?)bugun.AddDays(-16), "Odendi"),
            (ogrenciIds[3], "EA Hazırlık Paketi",   8500m, 0m,    2, 2, bugun.AddDays(15),  (DateTime?)null,               "Bekliyor")
        };

        foreach (var od in odemeler)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO odemeler
                  (ogrenci_id, aciklama, toplam_tutar, odenen_tutar, taksit_no, toplam_taksit, son_odeme_tarihi, odeme_tarihi, durum)
                  VALUES (@oid, @acik, @top, @odn, @tno, @ttop, @son, @odtar, @durum);", conn);
            cmd.Parameters.AddWithValue("@oid", od.Item1);
            cmd.Parameters.AddWithValue("@acik", od.Item2);
            cmd.Parameters.AddWithValue("@top", od.Item3);
            cmd.Parameters.AddWithValue("@odn", od.Item4);
            cmd.Parameters.AddWithValue("@tno", od.Item5);
            cmd.Parameters.AddWithValue("@ttop", od.Item6);
            cmd.Parameters.AddWithValue("@son", od.Item7.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@odtar", od.Item8.HasValue ? od.Item8.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@durum", od.Item9);
            await cmd.ExecuteNonQueryAsync();
        }

        // 10. Kullanıcı Hesapları (3 Rol: Yönetici, Öğretmen, Öğrenci — Şifre: 123456)
        var varsayilanHash = _authService.SifreHashle("123456");
        var kullanicilar = new[]
        {
            ("admin",    varsayilanHash, "Yonetici", (int?)null,         "Ahmet Kaya (Kurum Müdürü)", "admin@dershane.edu.tr"),
            ("ogretmen", varsayilanHash, "Ogretmen", (int?)ogretmenIds[0], "Selin Aydın (Matematik)",  "selin.aydin@dershane.edu.tr"),
            ("ogrenci",  varsayilanHash, "Ogrenci",  (int?)ogrenciIds[0],  "Kerem Yılmaz (2026-101)",  "kerem.yilmaz@ogrenci.edu.tr")
        };

        foreach (var k in kullanicilar)
        {
            await using var cmd = new MySqlCommand(
                @"INSERT INTO kullanicilar (kullanici_adi, sifre_hash, rol, kisi_id, ad_soyad, email, aktif_mi)
                  VALUES (@kadi, @hash, @rol, @kid, @ad, @email, 1);", conn);
            cmd.Parameters.AddWithValue("@kadi", k.Item1);
            cmd.Parameters.AddWithValue("@hash", k.Item2);
            cmd.Parameters.AddWithValue("@rol", k.Item3);
            cmd.Parameters.AddWithValue("@kid", k.Item4.HasValue ? k.Item4.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@ad", k.Item5);
            cmd.Parameters.AddWithValue("@email", k.Item6);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
