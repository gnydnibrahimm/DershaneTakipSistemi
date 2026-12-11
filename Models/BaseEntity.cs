namespace DershaneTakipSistemi.Models;

/// <summary>
/// SOYUTLAMA (Abstraction):
/// Sistemdeki tüm kalıcı varlıkların (Entity) ortak özelliklerini ve özet bilgisini barındıran soyut taban sınıf.
/// Doğrudan örneklenemez (new BaseEntity() yapılamaz); alt sınıflar tarafından kalıtılır.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime? GuncellemeTarihi { get; set; }

    /// <summary>
    /// Her varlık kendi özet açıklamasını çok biçimli (polymorphic) olarak döndürmek zorundadır.
    /// </summary>
    public abstract string GetOzetBilgi();

    protected void GuncellemeDamgasiVur()
    {
        GuncellemeTarihi = DateTime.Now;
    }
}
