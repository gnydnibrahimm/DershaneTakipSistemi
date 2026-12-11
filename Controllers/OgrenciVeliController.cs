using DershaneTakipSistemi.DTOs;
using DershaneTakipSistemi.Models;
using DershaneTakipSistemi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace DershaneTakipSistemi.Controllers;

[ApiController]
[Route("api/ogrenciler")]
[Authorize]
public class OgrencilerController : ControllerBase
{
    private readonly OgrenciRepository _repo;
    private readonly YoklamaRepository _yoklamaRepo;
    private readonly SinavRepository _sinavRepo;
    private readonly OdemeRepository _odemeRepo;

    public OgrencilerController(
        OgrenciRepository repo,
        YoklamaRepository yoklamaRepo,
        SinavRepository sinavRepo,
        OdemeRepository odemeRepo)
    {
        _repo = repo;
        _yoklamaRepo = yoklamaRepo;
        _sinavRepo = sinavRepo;
        _odemeRepo = odemeRepo;
    }

    [HttpGet]
    [Authorize(Roles = "Yonetici,Ogretmen")]
    public async Task<IActionResult> GetAll([FromQuery] int? sinifId)
    {
        var list = sinifId.HasValue
            ? await _repo.GetBySinifIdAsync(sinifId.Value)
            : await _repo.GetAllAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}/detay")]
    public async Task<IActionResult> GetDetay(int id)
    {
        var ogr = await _repo.GetByIdAsync(id);
        if (ogr is null) return NotFound(new { hata = "Öğrenci bulunamadı." });

        var yoklamalar = await _yoklamaRepo.GetByOgrenciIdAsync(id);
        var sinavlar = await _sinavRepo.GetByOgrenciIdAsync(id);
        var odemeler = await _odemeRepo.GetByOgrenciIdAsync(id);

        return Ok(new
        {
            ogrenci = ogr,
            ozetBilgi = ogr.GetOzetBilgi(),
            iletisimKarti = ogr.IletisimKartiGetir(),
            yoklamalar,
            sinavlar = sinavlar.Select(s => new
            {
                s.Id, s.SinavAdi, s.SinavTuru, s.SinavTarihi,
                net = s.NetHesapla(), puan = s.PuanHesapla(),
                bolumler = s.BolumDetaylariGetir()
            }),
            odemeler
        });
    }

    [HttpPost]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Create([FromBody] OgrenciIstegi istek)
    {
        try
        {
            var ogr = new Ogrenci
            {
                OgrenciNo = istek.OgrenciNo,
                Ad = istek.Ad,
                Soyad = istek.Soyad,
                TcKimlikNo = istek.TcKimlikNo ?? "",
                Telefon = istek.Telefon ?? "",
                Email = istek.Email ?? "",
                Alan = istek.Alan,
                SinifId = istek.SinifId,
                VeliId = istek.VeliId,
                KayitTarihi = istek.KayitTarihi ?? DateTime.Today,
                AktifMi = istek.AktifMi
            };
            var id = await _repo.AddAsync(ogr);
            var kayit = await _repo.GetByIdAsync(id);
            return Created($"/api/ogrenciler/{id}", kayit);
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
        catch (MySqlException ex) when (ex.Number == 1062) { return BadRequest(new { hata = "Bu öğrenci numarası zaten kayıtlı." }); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Update(int id, [FromBody] OgrenciIstegi istek)
    {
        try
        {
            var mevcut = await _repo.GetByIdAsync(id);
            if (mevcut is null) return NotFound(new { hata = "Öğrenci bulunamadı." });

            mevcut.OgrenciNo = istek.OgrenciNo;
            mevcut.Ad = istek.Ad;
            mevcut.Soyad = istek.Soyad;
            mevcut.TcKimlikNo = istek.TcKimlikNo ?? "";
            mevcut.Telefon = istek.Telefon ?? "";
            mevcut.Email = istek.Email ?? "";
            mevcut.Alan = istek.Alan;
            mevcut.SinifDegistir(istek.SinifId);
            mevcut.VeliId = istek.VeliId;
            if (istek.KayitTarihi.HasValue) mevcut.KayitTarihi = istek.KayitTarihi.Value;
            mevcut.DurumDegistir(istek.AktifMi);

            await _repo.UpdateAsync(mevcut);
            return Ok(await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
        catch (MySqlException ex) when (ex.Number == 1062) { return BadRequest(new { hata = "Bu öğrenci numarası başka bir öğrenciye ait." }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
    {
        var silindi = await _repo.DeleteAsync(id);
        return silindi ? Ok(new { mesaj = "Öğrenci silindi." }) : NotFound(new { hata = "Öğrenci bulunamadı." });
    }
}

[ApiController]
[Route("api/veliler")]
[Authorize(Roles = "Yonetici,Ogretmen")]
public class VelilerController : ControllerBase
{
    private readonly VeliRepository _repo;
    public VelilerController(VeliRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Create([FromBody] VeliIstegi istek)
    {
        try
        {
            var v = new Veli
            {
                Ad = istek.Ad,
                Soyad = istek.Soyad,
                TcKimlikNo = istek.TcKimlikNo ?? "",
                Telefon = istek.Telefon,
                Email = istek.Email ?? "",
                YakinlikDerecesi = istek.YakinlikDerecesi,
                Adres = istek.Adres ?? "",
                Meslek = istek.Meslek ?? ""
            };
            var id = await _repo.AddAsync(v);
            return Created($"/api/veliler/{id}", await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Update(int id, [FromBody] VeliIstegi istek)
    {
        try
        {
            var v = await _repo.GetByIdAsync(id);
            if (v is null) return NotFound(new { hata = "Veli bulunamadı." });
            v.Ad = istek.Ad; v.Soyad = istek.Soyad; v.TcKimlikNo = istek.TcKimlikNo ?? "";
            v.Telefon = istek.Telefon; v.Email = istek.Email ?? "";
            v.YakinlikDerecesi = istek.YakinlikDerecesi; v.Adres = istek.Adres ?? ""; v.Meslek = istek.Meslek ?? "";
            await _repo.UpdateAsync(v);
            return Ok(await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Veli silindi." }) : NotFound(new { hata = "Veli bulunamadı." });
}
