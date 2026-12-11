using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class OgretmenRepository : BaseRepository<Ogretmen>
{
    public OgretmenRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    public override async Task<List<Ogretmen>> GetAllAsync()
    {
        var list = new List<Ogretmen>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM ogretmenler ORDER BY id DESC", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Ogretmen?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM ogretmenler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Ogretmen o)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO ogretmenler (ad, soyad, tc_kimlik_no, telefon, email, brans, maas, ise_baslama_tarihi)
              VALUES (@ad, @soyad, @tc, @tel, @email, @brans, @maas, @tarih);
              SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@ad", o.Ad);
        cmd.Parameters.AddWithValue("@soyad", o.Soyad);
        cmd.Parameters.AddWithValue("@tc", string.IsNullOrEmpty(o.TcKimlikNo) ? DBNull.Value : o.TcKimlikNo);
        cmd.Parameters.AddWithValue("@tel", o.Telefon);
        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(o.Email) ? DBNull.Value : o.Email);
        cmd.Parameters.AddWithValue("@brans", o.Brans);
        cmd.Parameters.AddWithValue("@maas", o.Maas);
        cmd.Parameters.AddWithValue("@tarih", o.IseBaslamaTarihi.ToString("yyyy-MM-dd"));
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(Ogretmen o)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE ogretmenler
              SET ad=@ad, soyad=@soyad, tc_kimlik_no=@tc, telefon=@tel, email=@email,
                  brans=@brans, maas=@maas, ise_baslama_tarihi=@tarih
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", o.Id);
        cmd.Parameters.AddWithValue("@ad", o.Ad);
        cmd.Parameters.AddWithValue("@soyad", o.Soyad);
        cmd.Parameters.AddWithValue("@tc", string.IsNullOrEmpty(o.TcKimlikNo) ? DBNull.Value : o.TcKimlikNo);
        cmd.Parameters.AddWithValue("@tel", o.Telefon);
        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(o.Email) ? DBNull.Value : o.Email);
        cmd.Parameters.AddWithValue("@brans", o.Brans);
        cmd.Parameters.AddWithValue("@maas", o.Maas);
        cmd.Parameters.AddWithValue("@tarih", o.IseBaslamaTarihi.ToString("yyyy-MM-dd"));
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM ogretmenler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Ogretmen Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        Ad = r.GetString("ad"),
        Soyad = r.GetString("soyad"),
        TcKimlikNo = r.IsDBNull(r.GetOrdinal("tc_kimlik_no")) ? "" : r.GetString("tc_kimlik_no"),
        Telefon = r.IsDBNull(r.GetOrdinal("telefon")) ? "" : r.GetString("telefon"),
        Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
        Brans = r.GetString("brans"),
        Maas = r.GetDecimal("maas"),
        IseBaslamaTarihi = r.GetDateTime("ise_baslama_tarihi"),
        OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
    };
}
