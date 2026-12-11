using DershaneTakipSistemi.Models;

namespace DershaneTakipSistemi.Interfaces;

/// <summary>
/// SOYUTLAMA (Abstraction) & ÇOK BİÇİMLİLİK (Method Overloading):
/// Taksit planı oluşturma ve ödeme hesaplama kurallarını soyutlar.
/// </summary>
public interface IOdemeHesaplayici
{
    /// <summary>Standart eşit taksit planı oluşturur.</summary>
    List<Odeme> TaksitPlaniOlustur(int ogrenciId, string aciklama, decimal toplamTutar, int taksitSayisi, DateTime baslangicTarihi);

    /// <summary>Peşinat ve indirim oranıyla aşırı yüklenmiş (overloaded) taksit planı oluşturur.</summary>
    List<Odeme> TaksitPlaniOlustur(int ogrenciId, string aciklama, decimal toplamTutar, int taksitSayisi, DateTime baslangicTarihi, decimal pesinat, decimal indirimOrani);

    decimal KalanBorcHesapla(IEnumerable<Odeme> odemeler);
    decimal ToplamTahsilatHesapla(IEnumerable<Odeme> odemeler);
}
