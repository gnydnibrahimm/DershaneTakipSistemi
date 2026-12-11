using System.Security.Claims;
using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Models;
using DershaneTakipSistemi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DershaneTakipSistemi.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly OgrenciRepository _ogrenciRepo;
    private readonly OgretmenRepository _ogretmenRepo;
    private readonly SinifRepository _sinifRepo;
    private readonly DersProgramiRepository _programRepo;
    private readonly YoklamaRepository _yoklamaRepo;
    private readonly SinavRepository _sinavRepo;
    private readonly OdemeRepository _odemeRepo;
    private readonly IOdemeHesaplayici _odemeHesaplayici;

    public DashboardController(
        OgrenciRepository ogrenciRepo,
        OgretmenRepository ogretmenRepo,
        SinifRepository sinifRepo,
        DersProgramiRepository programRepo,
        YoklamaRepository yoklamaRepo,
        SinavRepository sinavRepo,
        OdemeRepository odemeRepo,
        IOdemeHesaplayici odemeHesaplayici)
    {
        _ogrenciRepo = ogrenciRepo;
        _ogretmenRepo = ogretmenRepo;
        _sinifRepo = sinifRepo;
        _programRepo = programRepo;
        _yoklamaRepo = yoklamaRepo;
        _sinavRepo = sinavRepo;
        _odemeRepo = odemeRepo;
        _odemeHesaplayici = odemeHesaplayici;
    }

    [HttpGet]
    public async Task<IActionResult> GetOzet()
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        var kisiIdStr = User.FindFirstValue("KisiId");
        int? kisiId = int.TryParse(kisiIdStr, out var p) ? p : null;

        if (rol == "Ogrenci" && kisiId.HasValue)
        {
            var ogr = await _ogrenciRepo.GetByIdAsync(kisiId.Value);
            var yoklamalar = await _yoklamaRepo.GetByOgrenciIdAsync(kisiId.Value);
            var sinavlar = await _sinavRepo.GetByOgrenciIdAsync(kisiId.Value);
            var odemeler = await _odemeRepo.GetByOgrenciIdAsync(kisiId.Value);
            var program = ogr?.SinifId.HasValue == true
                ? await _programRepo.GetBySinifIdAsync(ogr.SinifId.Value)
                : new List<DersProgramiKaydi>();

            var toplamYoklama = yoklamalar.Count;
            var katilimOrani = toplamYoklama == 0
                ? 100
                : Math.Round((double)yoklamalar.Count(y => y.Durum is YoklamaDurumu.Geldi or YoklamaDurumu.GecKaldi) / toplamYoklama * 100, 1);

            return Ok(new
            {
                rol,
                ogrenci = ogr,
                kartlar = new
                {
                    katilimOrani,
                    devamsizlikSayisi = yoklamalar.Count(y => y.Durum == YoklamaDurumu.Gelmedi),
                    sonSinavNeti = sinavlar.LastOrDefault()?.NetHesapla() ?? 0m,
                    kalanBorc = _odemeHesaplayici.KalanBorcHesapla(odemeler),
                    toplamSinav = sinavlar.Count
                },
                sinavTrendi = sinavlar.Select(s => new
                {
                    sinavAdi = s.SinavAdi,
                    sinavTuru = s.SinavTuru,
                    tarih = s.SinavTarihi.ToString("dd.MM"),
                    net = s.NetHesapla(),
                    puan = s.PuanHesapla()
                }),
                dersProgrami = program.Take(6),
                yaklasanOdemeler = odemeler.Where(o => o.Durum != OdemeDurumu.Odendi).Take(5)
            });
        }

        var ogrenciler = await _ogrenciRepo.GetAllAsync();
        var ogretmenler = await _ogretmenRepo.GetAllAsync();
        var siniflar = await _sinifRepo.GetAllAsync();
        var tumYoklamalar = await _yoklamaRepo.GetAllAsync();
        var tumSinavlar = await _sinavRepo.GetAllAsync();
        var tumOdemeler = await _odemeRepo.GetAllAsync();
        var tumProgram = await _programRepo.GetAllAsync();

        var devamOrani = tumYoklamalar.Count == 0
            ? 100
            : Math.Round((double)tumYoklamalar.Count(y => y.Durum is YoklamaDurumu.Geldi or YoklamaDurumu.GecKaldi) / tumYoklamalar.Count * 100, 1);

        var toplamTahsilat = _odemeHesaplayici.ToplamTahsilatHesapla(tumOdemeler);
        var kalanBorc = _odemeHesaplayici.KalanBorcHesapla(tumOdemeler);
        var toplamTutar = toplamTahsilat + kalanBorc;
        var tahsilatOrani = toplamTutar == 0 ? 100 : Math.Round((double)(toplamTahsilat / toplamTutar) * 100, 1);

        var sinavGruplari = tumSinavlar
            .GroupBy(s => new { s.SinavAdi, s.SinavTuru, s.SinavTarihi })
            .OrderBy(g => g.Key.SinavTarihi)
            .Select(g => new
            {
                sinavAdi = g.Key.SinavAdi,
                sinavTuru = g.Key.SinavTuru,
                tarih = g.Key.SinavTarihi.ToString("dd.MM"),
                ortalamaNet = Math.Round(g.Average(x => x.NetHesapla()), 2),
                ortalamaPuan = Math.Round(g.Average(x => x.PuanHesapla()), 2),
                katilimci = g.Count()
            }).ToList();

        return Ok(new
        {
            rol,
            kartlar = new
            {
                aktifOgrenci = ogrenciler.Count(o => o.AktifMi),
                toplamOgrenci = ogrenciler.Count,
                ogretmenSayisi = ogretmenler.Count,
                sinifSayisi = siniflar.Count,
                devamOrani,
                toplamTahsilat,
                kalanBorc,
                tahsilatOrani,
                gecikmisTaksitSayisi = tumOdemeler.Count(o => o.Durum == OdemeDurumu.Gecikti)
            },
            sinavGruplari,
            yoklamaDagilimi = new
            {
                geldi = tumYoklamalar.Count(y => y.Durum == YoklamaDurumu.Geldi),
                gelmedi = tumYoklamalar.Count(y => y.Durum == YoklamaDurumu.Gelmedi),
                gecKaldi = tumYoklamalar.Count(y => y.Durum == YoklamaDurumu.GecKaldi),
                izinli = tumYoklamalar.Count(y => y.Durum == YoklamaDurumu.Izinli)
            },
            gecikmisOdemeler = tumOdemeler
                .Where(o => o.Durum == OdemeDurumu.Gecikti || o.Durum == OdemeDurumu.KismiOdendi)
                .Take(6)
                .Select(o => new
                {
                    o.Id, o.OgrenciAdi, o.OgrenciNo, o.Aciklama, o.TaksitNo, o.ToplamTaksit,
                    o.ToplamTutar, o.OdenenTutar, o.KalanTutar,
                    sonOdemeTarihi = o.SonOdemeTarihi.ToString("dd.MM.yyyy"),
                    durum = o.DurumMetni
                }),
            sonSinavlar = tumSinavlar.Take(6).Select(s => new
            {
                s.Id, s.OgrenciAdi, s.SinifAdi, s.SinavAdi, s.SinavTuru,
                tarih = s.SinavTarihi.ToString("dd.MM.yyyy"),
                net = s.NetHesapla(),
                puan = s.PuanHesapla()
            }),
            dersProgramiOzeti = tumProgram.Take(6)
        });
    }
}
