using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class YoklamaRepository : BaseRepository<YoklamaKaydi>
{
    public YoklamaRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    private const string BaseSelect =
        @"SELECT y.*, CONCAT(o.ad, ' ', o.soyad) AS ogrenci_adi, o.ogrenci_no,
                 s.sinif_adi, d.ders_adi
          FROM yoklamalar y
          INNER JOIN ogrenciler o ON y.ogrenci_id = o.id
          INNER JOIN ders_programi dp ON y.ders_programi_id = dp.id
          INNER JOIN siniflar s ON dp.sinif_id = s.id
          INNER JOIN dersler d ON dp.ders_id = d.id";

    public override async Task<List<YoklamaKaydi>> GetAllAsync()
    {
        var list = new List<YoklamaKaydi>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} ORDER BY y.tarih DESC, y.id DESC LIMIT 200", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task<List<YoklamaKaydi>> GetByOgrenciIdAsync(int ogrenciId)
    {
        var list = new List<YoklamaKaydi>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE y.ogrenci_id=@oid ORDER BY y.tarih DESC", conn);
        cmd.Parameters.AddWithValue("@oid", ogrenciId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task<List<YoklamaKaydi>> GetByProgramVeTarihAsync(int dersProgramiId, DateTime tarih)
    {
        var list = new List<YoklamaKaydi>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE y.ders_programi_id=@pid AND y.tarih=@tarih", conn);
        cmd.Parameters.AddWithValue("@pid", dersProgramiId);
        cmd.Parameters.AddWithValue("@tarih", tarih.ToString("yyyy-MM-dd"));
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<YoklamaKaydi?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE y.id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(YoklamaKaydi y)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO yoklamalar (ogrenci_id, ders_programi_id, tarih, durum, aciklama)
              VALUES (@oid, @pid, @tarih, @durum, @acik)
              ON DUPLICATE KEY UPDATE durum=@durum, aciklama=@acik;
              SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@oid", y.OgrenciId);
        cmd.Parameters.AddWithValue("@pid", y.DersProgramiId);
        cmd.Parameters.AddWithValue("@tarih", y.Tarih.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@durum", y.DurumMetni);
        cmd.Parameters.AddWithValue("@acik", y.Aciklama);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task TopluKaydetAsync(IEnumerable<YoklamaKaydi> kayitlar)
    {
        await using var conn = await BaglantiAcAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            foreach (var y in kayitlar)
            {
                await using var cmd = new MySqlCommand(
                    @"INSERT INTO yoklamalar (ogrenci_id, ders_programi_id, tarih, durum, aciklama)
                      VALUES (@oid, @pid, @tarih, @durum, @acik)
                      ON DUPLICATE KEY UPDATE durum=@durum, aciklama=@acik;", conn, tx);
                cmd.Parameters.AddWithValue("@oid", y.OgrenciId);
                cmd.Parameters.AddWithValue("@pid", y.DersProgramiId);
                cmd.Parameters.AddWithValue("@tarih", y.Tarih.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@durum", y.DurumMetni);
                cmd.Parameters.AddWithValue("@acik", y.Aciklama);
                await cmd.ExecuteNonQueryAsync();
            }
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public override async Task<bool> UpdateAsync(YoklamaKaydi y)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            "UPDATE yoklamalar SET durum=@durum, aciklama=@acik WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", y.Id);
        cmd.Parameters.AddWithValue("@durum", y.DurumMetni);
        cmd.Parameters.AddWithValue("@acik", y.Aciklama);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM yoklamalar WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static YoklamaKaydi Map(MySqlDataReader r)
    {
        var y = new YoklamaKaydi
        {
            Id = r.GetInt32("id"),
            OgrenciId = r.GetInt32("ogrenci_id"),
            OgrenciAdi = r.GetString("ogrenci_adi"),
            OgrenciNo = r.GetString("ogrenci_no"),
            SinifAdi = r.GetString("sinif_adi"),
            DersProgramiId = r.GetInt32("ders_programi_id"),
            DersAdi = r.GetString("ders_adi"),
            Tarih = r.GetDateTime("tarih"),
            Aciklama = r.IsDBNull(r.GetOrdinal("aciklama")) ? "" : r.GetString("aciklama"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
        y.DurumAyarla(r.GetString("durum"));
        return y;
    }
}
