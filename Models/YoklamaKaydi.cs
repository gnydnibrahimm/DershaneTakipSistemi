namespace DershaneTakipSistemi.Models;

public enum YoklamaDurumu
{
    Geldi,
    Gelmedi,
    GecKaldi,
    Izinli
}

/// <summary>
/// KAPSÜLLEME (Encapsulation): Yoklama kaydı ve durum geçiş kontrolü.
/// </summary>
public class YoklamaKaydi : BaseEntity
{
    public int OgrenciId { get; set; }
    public string? OgrenciAdi { get; set; }
    public string? OgrenciNo { get; set; }
    public string? SinifAdi { get; set; }
    public int DersProgramiId { get; set; }
    public string? DersAdi { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Today;
    public YoklamaDurumu Durum { get; private set; } = YoklamaDurumu.Geldi;
    public string Aciklama { get; set; } = string.Empty;

    public string DurumMetni => Durum.ToString();

    public void DurumGuncelle(YoklamaDurumu yeniDurum, string? aciklama = null)
    {
        Durum = yeniDurum;
        if (aciklama is not null)
            Aciklama = aciklama.Trim();
        GuncellemeDamgasiVur();
    }

    public void DurumAyarla(string durumStr)
    {
        if (Enum.TryParse<YoklamaDurumu>(durumStr, ignoreCase: true, out var parsed))
            Durum = parsed;
        else
            throw new ArgumentException($"Geçersiz yoklama durumu: {durumStr}");
    }

    public override string GetOzetBilgi()
        => $"{Tarih:dd.MM.yyyy} | {OgrenciAdi} — {DersAdi}: {Durum}";
}
