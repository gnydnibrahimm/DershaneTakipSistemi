using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Models;

namespace DershaneTakipSistemi.Services;

/// <summary>
/// IOdemeHesaplayici arayüzünü uygulayan servis.
/// Derleme zamanı çok biçimliliği (Method Overloading) örneği barındırır.
/// </summary>
public class OdemeHesaplamaServisi : IOdemeHesaplayici
{
    public List<Odeme> TaksitPlaniOlustur(
        int ogrenciId,
        string aciklama,
        decimal toplamTutar,
        int taksitSayisi,
        DateTime baslangicTarihi)
    {
        return TaksitPlaniOlustur(ogrenciId, aciklama, toplamTutar, taksitSayisi, baslangicTarihi, pesinat: 0m, indirimOrani: 0m);
    }

    public List<Odeme> TaksitPlaniOlustur(
        int ogrenciId,
        string aciklama,
        decimal toplamTutar,
        int taksitSayisi,
        DateTime baslangicTarihi,
        decimal pesinat,
        decimal indirimOrani)
    {
        if (toplamTutar <= 0)
            throw new ArgumentException("Toplam tutar sıfırdan büyük olmalıdır.");
        if (taksitSayisi < 1 || taksitSayisi > 24)
            throw new ArgumentException("Taksit sayısı 1 ile 24 arasında olmalıdır.");
        if (indirimOrani < 0 || indirimOrani > 80)
            throw new ArgumentException("İndirim oranı %0 ile %80 arasında olmalıdır.");

        var indirimliTutar = Math.Round(toplamTutar * (1m - indirimOrani / 100m), 2);
        if (pesinat < 0 || pesinat > indirimliTutar)
            throw new ArgumentException("Peşinat tutarı indirimli toplam tutarı aşamaz.");

        var liste = new List<Odeme>();
        var toplamParca = pesinat > 0 ? taksitSayisi + 1 : taksitSayisi;
        var mevcutNo = 1;

        if (pesinat > 0)
        {
            var pesinatKaydi = new Odeme
            {
                OgrenciId = ogrenciId,
                Aciklama = $"{aciklama} (Peşinat)",
                ToplamTutar = pesinat,
                TaksitNo = mevcutNo++,
                ToplamTaksit = toplamParca,
                SonOdemeTarihi = baslangicTarihi
            };
            pesinatKaydi.OdemeAl(pesinat);
            liste.Add(pesinatKaydi);
        }

        var taksitlenecek = Math.Round(indirimliTutar - pesinat, 2);
        if (taksitlenecek <= 0) return liste;

        var tabanTaksit = Math.Floor((taksitlenecek / taksitSayisi) * 100m) / 100m;
        var kalanKurusu = Math.Round(taksitlenecek - (tabanTaksit * taksitSayisi), 2);

        for (var i = 0; i < taksitSayisi; i++)
        {
            var tutar = i == taksitSayisi - 1 ? tabanTaksit + kalanKurusu : tabanTaksit;
            var od = new Odeme
            {
                OgrenciId = ogrenciId,
                Aciklama = indirimOrani > 0 ? $"{aciklama} (%{indirimOrani:0.#} İndirimli)" : aciklama,
                ToplamTutar = tutar,
                TaksitNo = mevcutNo++,
                ToplamTaksit = toplamParca,
                SonOdemeTarihi = baslangicTarihi.AddMonths(pesinat > 0 ? i + 1 : i)
            };
            od.GecikmeKontrolEt();
            liste.Add(od);
        }

        return liste;
    }

    public decimal KalanBorcHesapla(IEnumerable<Odeme> odemeler)
        => Math.Round(odemeler.Sum(o => o.KalanTutar), 2);

    public decimal ToplamTahsilatHesapla(IEnumerable<Odeme> odemeler)
        => Math.Round(odemeler.Sum(o => o.OdenenTutar), 2);
}
