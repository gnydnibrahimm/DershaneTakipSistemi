using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class KullaniciRepository : BaseRepository<Kullanici>
{
    public KullaniciRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    public override async Task<List<Kullanici>> GetAllAsync()
    {
        var list = new List<Kullanici>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM kullanicilar ORDER BY id", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Kullanici?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM kullanicilar WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public async Task<Kullanici?> GetByKullaniciAdiAsync(string kullaniciAdi)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("SELECT * FROM kullanicilar WHERE kullanici_adi=@kadi AND aktif_mi=1", conn);
        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi.Trim().ToLowerInvariant());
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Kullanici k)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO kullanicilar (kullanici_adi, sifre_hash, rol, kisi_id, ad_soyad, email, aktif_mi)
              VALUES (@kadi, @hash, @rol, @kid, @ad, @email, @aktif);
              SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@kadi", k.KullaniciAdi);
        cmd.Parameters.AddWithValue("@hash", k.SifreHash);
        cmd.Parameters.AddWithValue("@rol", k.RolMetni);
        cmd.Parameters.AddWithValue("@kid", k.KisiId.HasValue ? k.KisiId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@ad", k.AdSoyad);
        cmd.Parameters.AddWithValue("@email", k.Email);
        cmd.Parameters.AddWithValue("@aktif", k.AktifMi ? 1 : 0);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(Kullanici k)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE kullanicilar
              SET rol=@rol, kisi_id=@kid, ad_soyad=@ad, email=@email, aktif_mi=@aktif
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", k.Id);
        cmd.Parameters.AddWithValue("@rol", k.RolMetni);
        cmd.Parameters.AddWithValue("@kid", k.KisiId.HasValue ? k.KisiId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@ad", k.AdSoyad);
        cmd.Parameters.AddWithValue("@email", k.Email);
        cmd.Parameters.AddWithValue("@aktif", k.AktifMi ? 1 : 0);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM kullanicilar WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Kullanici Map(MySqlDataReader r)
    {
        var k = new Kullanici
        {
            Id = r.GetInt32("id"),
            KullaniciAdi = r.GetString("kullanici_adi"),
            Rol = Enum.TryParse<KullaniciRolu>(r.GetString("rol"), true, out var rol) ? rol : KullaniciRolu.Ogrenci,
            KisiId = r.IsDBNull(r.GetOrdinal("kisi_id")) ? null : r.GetInt32("kisi_id"),
            AdSoyad = r.GetString("ad_soyad"),
            Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
            AktifMi = r.GetBoolean("aktif_mi"),
            OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
        };
        k.SifreHashAyarla(r.GetString("sifre_hash"));
        return k;
    }
}
