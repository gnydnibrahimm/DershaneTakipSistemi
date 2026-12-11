using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class VeliRepository : BaseRepository<Veli>
{
    public VeliRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    public override async Task<List<Veli>> GetAllAsync()
    {
        var list = new List<Veli>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM veliler ORDER BY id DESC", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Veli?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM veliler WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Veli v)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO veliler (ad, soyad, tc_kimlik_no, telefon, email, yakinlik_derecesi, adres, meslek)
              VALUES (@ad, @soyad, @tc, @tel, @email, @yak, @adres, @meslek);
              SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@ad", v.Ad);
        cmd.Parameters.AddWithValue("@soyad", v.Soyad);
        cmd.Parameters.AddWithValue("@tc", string.IsNullOrEmpty(v.TcKimlikNo) ? DBNull.Value : v.TcKimlikNo);
        cmd.Parameters.AddWithValue("@tel", v.Telefon);
        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(v.Email) ? DBNull.Value : v.Email);
        cmd.Parameters.AddWithValue("@yak", v.YakinlikDerecesi);
        cmd.Parameters.AddWithValue("@adres", v.Adres);
        cmd.Parameters.AddWithValue("@meslek", v.Meslek);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(Veli v)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE veliler
              SET ad=@ad, soyad=@soyad, tc_kimlik_no=@tc, telefon=@tel, email=@email,
                  yakinlik_derecesi=@yak, adres=@adres, meslek=@meslek
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", v.Id);
        cmd.Parameters.AddWithValue("@ad", v.Ad);
        cmd.Parameters.AddWithValue("@soyad", v.Soyad);
        cmd.Parameters.AddWithValue("@tc", string.IsNullOrEmpty(v.TcKimlikNo) ? DBNull.Value : v.TcKimlikNo);
        cmd.Parameters.AddWithValue("@tel", v.Telefon);
        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(v.Email) ? DBNull.Value : v.Email);
        cmd.Parameters.AddWithValue("@yak", v.YakinlikDerecesi);
        cmd.Parameters.AddWithValue("@adres", v.Adres);
        cmd.Parameters.AddWithValue("@meslek", v.Meslek);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM veliler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Veli Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        Ad = r.GetString("ad"),
        Soyad = r.GetString("soyad"),
        TcKimlikNo = r.IsDBNull(r.GetOrdinal("tc_kimlik_no")) ? "" : r.GetString("tc_kimlik_no"),
        Telefon = r.IsDBNull(r.GetOrdinal("telefon")) ? "" : r.GetString("telefon"),
        Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
        YakinlikDerecesi = r.GetString("yakinlik_derecesi"),
        Adres = r.IsDBNull(r.GetOrdinal("adres")) ? "" : r.GetString("adres"),
        Meslek = r.IsDBNull(r.GetOrdinal("meslek")) ? "" : r.GetString("meslek"),
        OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
    };
}
