using System.Security.Claims;
using DershaneTakipSistemi.DTOs;
using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Models;
using DershaneTakipSistemi.Repositories;
using DershaneTakipSistemi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DershaneTakipSistemi.Controllers;

[ApiController]
[Route("api/yoklama")]
[Authorize]
public class YoklamaController : ControllerBase
{
    private readonly YoklamaRepository _repo;
    private readonly OgrenciRepository _ogrenciRepo;
    private readonly DersProgramiRepository _programRepo;

    public YoklamaController(YoklamaRepository repo, OgrenciRepository ogrenciRepo, DersProgramiRepository programRepo)
    {
        _repo = repo;
        _ogrenciRepo = ogrenciRepo;
        _programRepo = programRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? ogrenciId)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        if (rol == "Ogrenci" && int.TryParse(User.FindFirstValue("KisiId"), out var kisiId))
            return Ok(await _repo.GetByOgrenciIdAsync(kisiId));

        return Ok(ogrenciId.HasValue ? await _repo.GetByOgrenciIdAsync(ogrenciId.Value) : await _repo.GetAllAsync());
    }

    [HttpGet("liste")]
    [Authorize(Roles = "Yonetici,Ogretmen")]
    public async Task<IActionResult> GetYoklamaListesi([FromQuery] int dersProgramiId, [FromQuery] DateTime? tarih)
    {
        var seciliTarih = tarih?.Date ?? DateTime.Today;
        var program = await _programRepo.GetByIdAsync(dersProgramiId);
        if (program is null) return NotFound(new { hata = "Ders programı kaydı bulunamadı." });

        var ogrenciler = await _ogrenciRepo.GetBySinifIdAsync(program.SinifId);
        var mevcutlar = await _repo.GetByProgramVeTarihAsync(dersProgramiId, seciliTarih);
        var sozluk = mevcutlar.ToDictionary(y => y.OgrenciId);

        var satirlar = ogrenciler.Select(o =>
        {
            sozluk.TryGetValue(o.Id, out var mevcut);
            return new
            {
                ogrenciId = o.Id,
                ogrenciNo = o.OgrenciNo,
                ogrenciAdi = o.TamAd,
                durum = mevcut?.DurumMetni ?? "Geldi",
                aciklama = mevcut?.Aciklama ?? "",
                kayitVarMi = mevcut is not null
            };
        });

        return Ok(new { program, tarih = seciliTarih.ToString("yyyy-MM-dd"), satirlar });
    }

    [HttpPost("toplu")]
    [Authorize(Roles = "Yonetici,Ogretmen")]
    public async Task<IActionResult> TopluKaydet([FromBody] TopluYoklamaIstegi istek)
    {
        try
        {
            var kayitlar = new List<YoklamaKaydi>();
            foreach (var satir in istek.Kayitlar)
            {
                var y = new YoklamaKaydi
                {
                    OgrenciId = satir.OgrenciId,
                    DersProgramiId = istek.DersProgramiId,
                    Tarih = istek.Tarih.Date,
                    Aciklama = satir.Aciklama ?? ""
                };
                y.DurumAyarla(satir.Durum);
                kayitlar.Add(y);
            }

            await _repo.TopluKaydetAsync(kayitlar);
            return Ok(new { mesaj = $"{kayitlar.Count} öğrenci için yoklama kaydedildi." });
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici,Ogretmen")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Yoklama kaydı silindi." }) : NotFound(new { hata = "Kayıt bulunamadı." });
}

[ApiController]
[Route("api/sinavlar")]
[Authorize]
public class SinavlarController : ControllerBase
{
    private readonly SinavRepository _repo;
    public SinavlarController(SinavRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? ogrenciId)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        List<SinavSonucu> list;
        if (rol == "Ogrenci" && int.TryParse(User.FindFirstValue("KisiId"), out var kisiId))
            list = await _repo.GetByOgrenciIdAsync(kisiId);
        else
            list = ogrenciId.HasValue ? await _repo.GetByOgrenciIdAsync(ogrenciId.Value) : await _repo.GetAllAsync();

        return Ok(list.Select(s => new
        {
            s.Id,
            s.OgrenciId,
            s.OgrenciAdi,
            s.OgrenciNo,
            s.SinifAdi,
            s.SinavAdi,
            sinavTuru = s.SinavTuru,
            sinifTuru = s.GetType().Name,
            sinavTarihi = s.SinavTarihi.ToString("yyyy-MM-dd"),
            toplamNet = s.NetHesapla(),
            hesaplananPuan = s.PuanHesapla(),
            ozetBilgi = s.GetOzetBilgi(),
            bolumler = s.BolumDetaylariGetir()
        }));
    }

    [HttpPost]
    [Authorize(Roles = "Yonetici,Ogretmen")]
    public async Task<IActionResult> Create([FromBody] SinavIstegi istek)
    {
        try
        {
            SinavSonucu sinav;
            if (istek.SinavTuru.Equals("AYT", StringComparison.OrdinalIgnoreCase))
            {
                var ayt = new AytSinavSonucu
                {
                    OgrenciId = istek.OgrenciId,
                    SinavAdi = istek.SinavAdi,
                    SinavTarihi = istek.SinavTarihi
                };
                ayt.SonuclariAyarla(
                    istek.Bolum1Dogru, istek.Bolum1Yanlis,
                    istek.Bolum2Dogru, istek.Bolum2Yanlis,
                    istek.Bolum3Dogru, istek.Bolum3Yanlis,
                    istek.Bolum4Dogru, istek.Bolum4Yanlis);
                sinav = ayt;
            }
            else
            {
                var tyt = new TytSinavSonucu
                {
                    OgrenciId = istek.OgrenciId,
                    SinavAdi = istek.SinavAdi,
                    SinavTarihi = istek.SinavTarihi
                };
                tyt.SonuclariAyarla(
                    istek.Bolum1Dogru, istek.Bolum1Yanlis,
                    istek.Bolum2Dogru, istek.Bolum2Yanlis,
                    istek.Bolum3Dogru, istek.Bolum3Yanlis,
                    istek.Bolum4Dogru, istek.Bolum4Yanlis);
                sinav = tyt;
            }

            var id = await _repo.AddAsync(sinav);
            return Created($"/api/sinavlar/{id}", new
            {
                id,
                sinavTuru = sinav.SinavTuru,
                toplamNet = sinav.NetHesapla(),
                hesaplananPuan = sinav.PuanHesapla(),
                mesaj = $"{sinav.SinavTuru} sonucu kaydedildi ({sinav.NetHesapla():F2} Net / {sinav.PuanHesapla():F2} Puan)."
            });
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici,Ogretmen")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Sınav sonucu silindi." }) : NotFound(new { hata = "Sınav kaydı bulunamadı." });
}

[ApiController]
[Route("api/odemeler")]
[Authorize]
public class OdemelerController : ControllerBase
{
    private readonly OdemeRepository _repo;
    private readonly IOdemeHesaplayici _hesaplayici;

    public OdemelerController(OdemeRepository repo, IOdemeHesaplayici hesaplayici)
    {
        _repo = repo;
        _hesaplayici = hesaplayici;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? ogrenciId)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        List<Odeme> list;
        if (rol == "Ogrenci" && int.TryParse(User.FindFirstValue("KisiId"), out var kisiId))
            list = await _repo.GetByOgrenciIdAsync(kisiId);
        else
            list = ogrenciId.HasValue ? await _repo.GetByOgrenciIdAsync(ogrenciId.Value) : await _repo.GetAllAsync();

        return Ok(new
        {
            ozet = new
            {
                toplamTutar = list.Sum(o => o.ToplamTutar),
                toplamTahsilat = _hesaplayici.ToplamTahsilatHesapla(list),
                kalanBorc = _hesaplayici.KalanBorcHesapla(list),
                gecikmisSayisi = list.Count(o => o.Durum == OdemeDurumu.Gecikti)
            },
            kayitlar = list
        });
    }

    [HttpPost("taksit-plani")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> TaksitPlaniOlustur([FromBody] TaksitPlaniIstegi istek)
    {
        try
        {
            var plan = istek.Pesinat > 0 || istek.IndirimOrani > 0
                ? _hesaplayici.TaksitPlaniOlustur(istek.OgrenciId, istek.Aciklama, istek.ToplamTutar, istek.TaksitSayisi, istek.BaslangicTarihi, istek.Pesinat, istek.IndirimOrani)
                : _hesaplayici.TaksitPlaniOlustur(istek.OgrenciId, istek.Aciklama, istek.ToplamTutar, istek.TaksitSayisi, istek.BaslangicTarihi);

            await _repo.TopluEkleAsync(plan);
            return Ok(new { mesaj = $"{plan.Count} taksitlik ödeme planı oluşturuldu." });
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpPost("{id:int}/tahsilat")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> TahsilatAl(int id, [FromBody] OdemeTahsilatIstegi istek)
    {
        try
        {
            var odeme = await _repo.GetByIdAsync(id);
            if (odeme is null) return NotFound(new { hata = "Ödeme kaydı bulunamadı." });

            // KAPSÜLLEME: Ödeme iş kuralları Odeme.OdemeAl() metodu içinde uygulanır
            odeme.OdemeAl(istek.Tutar);
            await _repo.UpdateAsync(odeme);
            return Ok(new { mesaj = $"{istek.Tutar:N2} TL tahsilat alındı.", odeme });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { hata = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Ödeme kaydı silindi." }) : NotFound(new { hata = "Ödeme kaydı bulunamadı." });
}

[ApiController]
[Route("api/oop-demo")]
[Authorize]
public class OopDemoController : ControllerBase
{
    private readonly OopDemoServisi _servis;
    public OopDemoController(OopDemoServisi servis) => _servis = servis;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _servis.GetCanliOopSunumVerisiAsync());
}
