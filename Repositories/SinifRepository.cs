using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class SinifRepository : BaseRepository<Sinif>
{
    public SinifRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    public override async Task<List<Sinif>> GetAllAsync()
    {
        var list = new List<Sinif>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"SELECT s.*, CONCAT(o.ad, ' ', o.soyad) AS danisman_adi,
                     (SELECT COUNT(*) FROM ogrenciler ogr WHERE ogr.sinif_id = s.id AND ogr.aktif_mi = 1) AS mevcut_sayi
              FROM siniflar s
              LEFT JOIN ogretmenler o ON s.danisman_ogretmen_id = o.id
              ORDER BY s.sinif_adi", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Sinif?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"SELECT s.*, CONCAT(o.ad, ' ', o.soyad) AS danisman_adi,
                     (SELECT COUNT(*) FROM ogrenciler ogr WHERE ogr.sinif_id = s.id AND ogr.aktif_mi = 1) AS mevcut_sayi
              FROM siniflar s
              LEFT JOIN ogretmenler o ON s.danisman_ogretmen_id = o.id
              WHERE s.id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Sinif s)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO siniflar (sinif_adi, seviye, alan, kontenjan, danisman_ogretmen_id)
              VALUES (@adi, @sev, @alan, @kont, @dan);
              SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@adi", s.SinifAdi);
        cmd.Parameters.AddWithValue("@sev", s.Seviye);
        cmd.Parameters.AddWithValue("@alan", s.Alan);
        cmd.Parameters.AddWithValue("@kont", s.Kontenjan);
        cmd.Parameters.AddWithValue("@dan", s.DanismanOgretmenId.HasValue ? s.DanismanOgretmenId.Value : DBNull.Value);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(Sinif s)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE siniflar
              SET sinif_adi=@adi, seviye=@sev, alan=@alan, kontenjan=@kont, danisman_ogretmen_id=@dan
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.Parameters.AddWithValue("@adi", s.SinifAdi);
        cmd.Parameters.AddWithValue("@sev", s.Seviye);
        cmd.Parameters.AddWithValue("@alan", s.Alan);
        cmd.Parameters.AddWithValue("@kont", s.Kontenjan);
        cmd.Parameters.AddWithValue("@dan", s.DanismanOgretmenId.HasValue ? s.DanismanOgretmenId.Value : DBNull.Value);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM siniflar WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Sinif Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        SinifAdi = r.GetString("sinif_adi"),
        Seviye = r.GetString("seviye"),
        Alan = r.GetString("alan"),
        Kontenjan = r.GetInt32("kontenjan"),
        DanismanOgretmenId = r.IsDBNull(r.GetOrdinal("danisman_ogretmen_id")) ? null : r.GetInt32("danisman_ogretmen_id"),
        DanismanOgretmenAdi = r.IsDBNull(r.GetOrdinal("danisman_adi")) ? null : r.GetString("danisman_adi"),
        MevcutOgrenciSayisi = Convert.ToInt32(r["mevcut_sayi"]),
        OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
    };
}
