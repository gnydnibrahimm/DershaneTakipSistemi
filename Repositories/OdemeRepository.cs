using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class OdemeRepository : BaseRepository<Odeme>
{
    public OdemeRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    private const string BaseSelect =
        @"SELECT od.*, CONCAT(o.ad, ' ', o.soyad) AS ogrenci_adi, o.ogrenci_no
          FROM odemeler od
          INNER JOIN ogrenciler o ON od.ogrenci_id = o.id";

    public override async Task<List<Odeme>> GetAllAsync()
    {
        var list = new List<Odeme>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} ORDER BY od.son_odeme_tarihi ASC, od.taksit_no ASC", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task<List<Odeme>> GetByOgrenciIdAsync(int ogrenciId)
    {
        var list = new List<Odeme>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE od.ogrenci_id=@oid ORDER BY od.son_odeme_tarihi ASC", conn);
        cmd.Parameters.AddWithValue("@oid", ogrenciId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Odeme?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE od.id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Odeme od)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO odemeler
              (ogrenci_id, aciklama, toplam_tutar, odenen_tutar, taksit_no, toplam_taksit, son_odeme_tarihi, odeme_tarihi, durum)
              VALUES (@oid, @acik, @top, @odn, @tno, @ttop, @son, @odtar, @durum);
              SELECT LAST_INSERT_ID();", conn);
        BindParams(cmd, od);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task TopluEkleAsync(IEnumerable<Odeme> taksitler)
    {
        await using var conn = await BaglantiAcAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            foreach (var od in taksitler)
            {
                await using var cmd = new MySqlCommand(
                    @"INSERT INTO odemeler
                      (ogrenci_id, aciklama, toplam_tutar, odenen_tutar, taksit_no, toplam_taksit, son_odeme_tarihi, odeme_tarihi, durum)
                      VALUES (@oid, @acik, @top, @odn, @tno, @ttop, @son, @odtar, @durum);", conn, tx);
                BindParams(cmd, od);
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

    public override async Task<bool> UpdateAsync(Odeme od)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE odemeler
              SET aciklama=@acik, toplam_tutar=@top, odenen_tutar=@odn,
                  son_odeme_tarihi=@son, odeme_tarihi=@odtar, durum=@durum
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", od.Id);
        BindParams(cmd, od);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM odemeler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void BindParams(MySqlCommand cmd, Odeme od)
    {
        cmd.Parameters.AddWithValue("@oid", od.OgrenciId);
        cmd.Parameters.AddWithValue("@acik", od.Aciklama);
        cmd.Parameters.AddWithValue("@top", od.ToplamTutar);
        cmd.Parameters.AddWithValue("@odn", od.OdenenTutar);
        cmd.Parameters.AddWithValue("@tno", od.TaksitNo);
        cmd.Parameters.AddWithValue("@ttop", od.ToplamTaksit);
        cmd.Parameters.AddWithValue("@son", od.SonOdemeTarihi.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@odtar", od.OdemeTarihi.HasValue ? od.OdemeTarihi.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@durum", od.DurumMetni);
    }

    private static Odeme Map(MySqlDataReader r)
    {
        var od = new Odeme
        {
            Id = r.GetInt32("id"),
            OgrenciId = r.GetInt32("ogrenci_id"),
            OgrenciAdi = r.GetString("ogrenci_adi"),
            OgrenciNo = r.GetString("ogrenci_no"),
            Aciklama = r.GetString("aciklama"),
            ToplamTutar = r.GetDecimal("toplam_tutar"),
            TaksitNo = r.GetInt32("taksit_no"),
            ToplamTaksit = r.GetInt32("toplam_taksit"),
            SonOdemeTarihi = r.GetDateTime("son_odeme_tarihi"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
        var odemeTarihi = r.IsDBNull(r.GetOrdinal("odeme_tarihi")) ? (DateTime?)null : r.GetDateTime("odeme_tarihi");
        od.VeritabanindanYukle(r.GetDecimal("odenen_tutar"), odemeTarihi, r.GetString("durum"));
        return od;
    }
}
