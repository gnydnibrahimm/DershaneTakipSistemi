using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class DersRepository : BaseRepository<Ders>
{
    public DersRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    public override async Task<List<Ders>> GetAllAsync()
    {
        var list = new List<Ders>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM dersler ORDER BY ders_adi", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Ders?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM dersler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Ders d)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO dersler (ders_adi, alan, haftalik_saat) VALUES (@adi, @alan, @saat); SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@adi", d.DersAdi);
        cmd.Parameters.AddWithValue("@alan", d.Alan);
        cmd.Parameters.AddWithValue("@saat", d.HaftalikSaat);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(Ders d)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            "UPDATE dersler SET ders_adi=@adi, alan=@alan, haftalik_saat=@saat WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", d.Id);
        cmd.Parameters.AddWithValue("@adi", d.DersAdi);
        cmd.Parameters.AddWithValue("@alan", d.Alan);
        cmd.Parameters.AddWithValue("@saat", d.HaftalikSaat);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM dersler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Ders Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        DersAdi = r.GetString("ders_adi"),
        Alan = r.GetString("alan"),
        HaftalikSaat = r.GetInt32("haftalik_saat"),
        OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
    };
}

public class DersProgramiRepository : BaseRepository<DersProgramiKaydi>
{
    public DersProgramiRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    private const string BaseSelect =
        @"SELECT dp.*, s.sinif_adi, d.ders_adi, CONCAT(o.ad, ' ', o.soyad) AS ogretmen_adi
          FROM ders_programi dp
          INNER JOIN siniflar s ON dp.sinif_id = s.id
          INNER JOIN dersler d ON dp.ders_id = d.id
          INNER JOIN ogretmenler o ON dp.ogretmen_id = o.id";

    public override async Task<List<DersProgramiKaydi>> GetAllAsync()
    {
        var list = new List<DersProgramiKaydi>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            $@"{BaseSelect}
               ORDER BY FIELD(dp.gun,'Pazartesi','Salı','Çarşamba','Perşembe','Cuma','Cumartesi','Pazar'), dp.baslangic_saati", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task<List<DersProgramiKaydi>> GetBySinifIdAsync(int sinifId)
    {
        var list = new List<DersProgramiKaydi>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            $@"{BaseSelect}
               WHERE dp.sinif_id = @sid
               ORDER BY FIELD(dp.gun,'Pazartesi','Salı','Çarşamba','Perşembe','Cuma','Cumartesi','Pazar'), dp.baslangic_saati", conn);
        cmd.Parameters.AddWithValue("@sid", sinifId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<DersProgramiKaydi?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE dp.id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(DersProgramiKaydi p)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO ders_programi (sinif_id, ders_id, ogretmen_id, gun, baslangic_saati, bitis_saati, derslik)
              VALUES (@sid, @did, @oid, @gun, @bas, @bit, @derslik); SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@sid", p.SinifId);
        cmd.Parameters.AddWithValue("@did", p.DersId);
        cmd.Parameters.AddWithValue("@oid", p.OgretmenId);
        cmd.Parameters.AddWithValue("@gun", p.Gun);
        cmd.Parameters.AddWithValue("@bas", p.BaslangicSaati);
        cmd.Parameters.AddWithValue("@bit", p.BitisSaati);
        cmd.Parameters.AddWithValue("@derslik", p.Derslik);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(DersProgramiKaydi p)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE ders_programi
              SET sinif_id=@sid, ders_id=@did, ogretmen_id=@oid, gun=@gun,
                  baslangic_saati=@bas, bitis_saati=@bit, derslik=@derslik
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", p.Id);
        cmd.Parameters.AddWithValue("@sid", p.SinifId);
        cmd.Parameters.AddWithValue("@did", p.DersId);
        cmd.Parameters.AddWithValue("@oid", p.OgretmenId);
        cmd.Parameters.AddWithValue("@gun", p.Gun);
        cmd.Parameters.AddWithValue("@bas", p.BaslangicSaati);
        cmd.Parameters.AddWithValue("@bit", p.BitisSaati);
        cmd.Parameters.AddWithValue("@derslik", p.Derslik);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM ders_programi WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static DersProgramiKaydi Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        SinifId = r.GetInt32("sinif_id"),
        SinifAdi = r.GetString("sinif_adi"),
        DersId = r.GetInt32("ders_id"),
        DersAdi = r.GetString("ders_adi"),
        OgretmenId = r.GetInt32("ogretmen_id"),
        OgretmenAdi = r.GetString("ogretmen_adi"),
        Gun = r.GetString("gun"),
        BaslangicSaati = r.GetString("baslangic_saati"),
        BitisSaati = r.GetString("bitis_saati"),
        Derslik = r.GetString("derslik"),
        OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
    };
}
