using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Models;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

public class OgrenciRepository : BaseRepository<Ogrenci>
{
    public OgrenciRepository(DatabaseConnectionFactory connectionFactory) : base(connectionFactory) { }

    private const string BaseSelect =
        @"SELECT o.*, s.sinif_adi, CONCAT(v.ad, ' ', v.soyad) AS veli_ad_soyad, v.telefon AS veli_telefon
          FROM ogrenciler o
          LEFT JOIN siniflar s ON o.sinif_id = s.id
          LEFT JOIN veliler v ON o.veli_id = v.id";

    public override async Task<List<Ogrenci>> GetAllAsync()
    {
        var list = new List<Ogrenci>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} ORDER BY o.id DESC", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public async Task<List<Ogrenci>> GetBySinifIdAsync(int sinifId)
    {
        var list = new List<Ogrenci>();
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE o.sinif_id=@sid AND o.aktif_mi=1 ORDER BY o.ad, o.soyad", conn);
        cmd.Parameters.AddWithValue("@sid", sinifId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(Map(r));
        return list;
    }

    public override async Task<Ogrenci?> GetByIdAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand($"{BaseSelect} WHERE o.id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public override async Task<int> AddAsync(Ogrenci o)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"INSERT INTO ogrenciler
              (ogrenci_no, ad, soyad, tc_kimlik_no, telefon, email, alan, sinif_id, veli_id, kayit_tarihi, aktif_mi)
              VALUES (@no, @ad, @soyad, @tc, @tel, @email, @alan, @sid, @vid, @kt, @aktif);
              SELECT LAST_INSERT_ID();", conn);
        BindParams(cmd, o);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public override async Task<bool> UpdateAsync(Ogrenci o)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand(
            @"UPDATE ogrenciler
              SET ogrenci_no=@no, ad=@ad, soyad=@soyad, tc_kimlik_no=@tc, telefon=@tel, email=@email,
                  alan=@alan, sinif_id=@sid, veli_id=@vid, kayit_tarihi=@kt, aktif_mi=@aktif
              WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", o.Id);
        BindParams(cmd, o);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await BaglantiAcAsync();
        await using var cmd = new MySqlCommand("DELETE FROM ogrenciler WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void BindParams(MySqlCommand cmd, Ogrenci o)
    {
        cmd.Parameters.AddWithValue("@no", o.OgrenciNo);
        cmd.Parameters.AddWithValue("@ad", o.Ad);
        cmd.Parameters.AddWithValue("@soyad", o.Soyad);
        cmd.Parameters.AddWithValue("@tc", string.IsNullOrEmpty(o.TcKimlikNo) ? DBNull.Value : o.TcKimlikNo);
        cmd.Parameters.AddWithValue("@tel", o.Telefon);
        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(o.Email) ? DBNull.Value : o.Email);
        cmd.Parameters.AddWithValue("@alan", o.Alan);
        cmd.Parameters.AddWithValue("@sid", o.SinifId.HasValue ? o.SinifId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@vid", o.VeliId.HasValue ? o.VeliId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@kt", o.KayitTarihi.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@aktif", o.AktifMi ? 1 : 0);
    }

    private static Ogrenci Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        OgrenciNo = r.GetString("ogrenci_no"),
        Ad = r.GetString("ad"),
        Soyad = r.GetString("soyad"),
        TcKimlikNo = r.IsDBNull(r.GetOrdinal("tc_kimlik_no")) ? "" : r.GetString("tc_kimlik_no"),
        Telefon = r.IsDBNull(r.GetOrdinal("telefon")) ? "" : r.GetString("telefon"),
        Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
        Alan = r.GetString("alan"),
        SinifId = r.IsDBNull(r.GetOrdinal("sinif_id")) ? null : r.GetInt32("sinif_id"),
        SinifAdi = r.IsDBNull(r.GetOrdinal("sinif_adi")) ? null : r.GetString("sinif_adi"),
        VeliId = r.IsDBNull(r.GetOrdinal("veli_id")) ? null : r.GetInt32("veli_id"),
        VeliAdSoyad = r.IsDBNull(r.GetOrdinal("veli_ad_soyad")) ? null : r.GetString("veli_ad_soyad"),
        VeliTelefon = r.IsDBNull(r.GetOrdinal("veli_telefon")) ? null : r.GetString("veli_telefon"),
        KayitTarihi = r.GetDateTime("kayit_tarihi"),
        AktifMi = r.GetBoolean("aktif_mi"),
        OlusturmaTarihi = r.GetDateTime("olusturma_tarihi")
    };
}
