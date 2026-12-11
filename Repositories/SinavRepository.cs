using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

/// <summary>
/// ÇOK BİÇİMLİLİK (Polymorphism) ile çalışan Sınav Repository'si:
/// Veritabanındaki 'sinav_turu' sütununa göre TytSinavSonucu veya AytSinavSonucu nesnesi üretip
/// soyut SinavSonucu referansı olarak döndürür.
/// </summary>
public class SinavRepository : BaseRepository<SinavSonucu>
{
    public SinavRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    private const string BaseSelect =
        @"SELECT ss.*, CONCAT(o.ad, ' ', o.soyad) AS ogrenci_adi, o.ogrenci_no, s.sinif_adi
          FROM sinav_sonuclari ss
          INNER JOIN ogrenciler o ON ss.ogrenci_id = o.id
          LEFT JOIN siniflar s ON o.sinif_id = s.id";

    public override async Task<List<SinavSonucu>> GetAllAsync()
    {
        var list = new List<SinavSonucu>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} ORDER BY ss.sinav_tarihi DESC, ss.id DESC", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(MapPolymorphic(r));
        return list;
    }

    public async Task<List<SinavSonucu>> GetByOgrenciIdAsync(int ogrenciId)
    {
        var list = new List<SinavSonucu>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE ss.ogrenci_id=@oid ORDER BY ss.sinav_tarihi ASC", conn);
        cmd.Parameters.AddWithValue("@oid", ogrenciId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(MapPolymorphic(r));
        return list;
    }

    public override async Task<SinavSonucu?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE ss.id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? MapPolymorphic(r) : null;
    }

    public override async Task<int> AddAsync(SinavSonucu s)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO sinav_sonuclari
              (ogrenci_id, sinav_adi, sinav_turu, sinav_tarihi,
               bolum1_dogru, bolum1_yanlis, bolum2_dogru, bolum2_yanlis,
               bolum3_dogru, bolum3_yanlis, bolum4_dogru, bolum4_yanlis,
               toplam_net, hesaplanan_puan)
              VALUES (@oid, @ad, @tur, @tar, @b1d, @b1y, @b2d, @b2y, @b3d, @b3y, @b4d, @b4y, @net, @puan);
              SELECT LAST_INSERT_ID();", conn);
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
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(SinavSonucu s)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE sinav_sonuclari
              SET sinav_adi=@ad, sinav_tarihi=@tar,
                  bolum1_dogru=@b1d, bolum1_yanlis=@b1y, bolum2_dogru=@b2d, bolum2_yanlis=@b2y,
                  bolum3_dogru=@b3d, bolum3_yanlis=@b3y, bolum4_dogru=@b4d, bolum4_yanlis=@b4y,
                  toplam_net=@net, hesaplanan_puan=@puan
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.Parameters.AddWithValue("@ad", s.SinavAdi);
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
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM sinav_sonuclari WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static SinavSonucu MapPolymorphic(MySqlDataReader r)
    {
        var tur = r.GetString("sinav_turu").ToUpperInvariant();
        SinavSonucu sinav;

        if (tur == "AYT")
        {
            var ayt = new AytSinavSonucu();
            ayt.SonuclariAyarla(
                r.GetInt32("bolum1_dogru"), r.GetInt32("bolum1_yanlis"),
                r.GetInt32("bolum2_dogru"), r.GetInt32("bolum2_yanlis"),
                r.GetInt32("bolum3_dogru"), r.GetInt32("bolum3_yanlis"),
                r.GetInt32("bolum4_dogru"), r.GetInt32("bolum4_yanlis"));
            sinav = ayt;
        }
        else
        {
            var tyt = new TytSinavSonucu();
            tyt.SonuclariAyarla(
                r.GetInt32("bolum1_dogru"), r.GetInt32("bolum1_yanlis"),
                r.GetInt32("bolum2_dogru"), r.GetInt32("bolum2_yanlis"),
                r.GetInt32("bolum3_dogru"), r.GetInt32("bolum3_yanlis"),
                r.GetInt32("bolum4_dogru"), r.GetInt32("bolum4_yanlis"));
            sinav = tyt;
        }

        sinav.Id = r.GetInt32("id");
        sinav.OgrenciId = r.GetInt32("ogrenci_id");
        sinav.OgrenciAdi = r.GetString("ogrenci_adi");
        sinav.OgrenciNo = r.GetString("ogrenci_no");
        sinav.SinifAdi = r.IsDBNull(r.GetOrdinal("sinif_adi")) ? "-" : r.GetString("sinif_adi");
        sinav.SinavAdi = r.GetString("sinav_adi");
        sinav.SinavTarihi = r.GetDateTime("sinav_tarihi");
        sinav.OlusturmaTarihi = r.GetDateTime("olusturma_tarihi");
        return sinav;
    }
}
