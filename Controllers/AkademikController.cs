using System.Security.Claims;
using DershaneTakipSistemi.DTOs;
using DershaneTakipSistemi.Models;
using DershaneTakipSistemi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace DershaneTakipSistemi.Controllers;

[ApiController]
[Route("api/ogretmenler")]
[Authorize]
public class OgretmenlerController : ControllerBase
{
    private readonly OgretmenRepository _repo;
    public OgretmenlerController(OgretmenRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Create([FromBody] OgretmenIstegi istek)
    {
        try
        {
            var o = new Ogretmen
            {
                Ad = istek.Ad, Soyad = istek.Soyad, TcKimlikNo = istek.TcKimlikNo ?? "",
                Telefon = istek.Telefon, Email = istek.Email ?? "", Brans = istek.Brans,
                Maas = istek.Maas, IseBaslamaTarihi = istek.IseBaslamaTarihi ?? DateTime.Today
            };
            var id = await _repo.AddAsync(o);
            return Created($"/api/ogretmenler/{id}", await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Update(int id, [FromBody] OgretmenIstegi istek)
    {
        try
        {
            var o = await _repo.GetByIdAsync(id);
            if (o is null) return NotFound(new { hata = "Öğretmen bulunamadı." });
            o.Ad = istek.Ad; o.Soyad = istek.Soyad; o.TcKimlikNo = istek.TcKimlikNo ?? "";
            o.Telefon = istek.Telefon; o.Email = istek.Email ?? ""; o.Brans = istek.Brans;
            o.Maas = istek.Maas;
            if (istek.IseBaslamaTarihi.HasValue) o.IseBaslamaTarihi = istek.IseBaslamaTarihi.Value;
            await _repo.UpdateAsync(o);
            return Ok(await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Öğretmen silindi." }) : NotFound(new { hata = "Öğretmen bulunamadı." });
}

[ApiController]
[Route("api/siniflar")]
[Authorize]
public class SiniflarController : ControllerBase
{
    private readonly SinifRepository _repo;
    public SiniflarController(SinifRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Create([FromBody] SinifIstegi istek)
    {
        try
        {
            var s = new Sinif
            {
                SinifAdi = istek.SinifAdi, Seviye = istek.Seviye, Alan = istek.Alan,
                Kontenjan = istek.Kontenjan, DanismanOgretmenId = istek.DanismanOgretmenId
            };
            var id = await _repo.AddAsync(s);
            return Created($"/api/siniflar/{id}", await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
        catch (MySqlException ex) when (ex.Number == 1062) { return BadRequest(new { hata = "Bu sınıf adı zaten mevcut." }); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Update(int id, [FromBody] SinifIstegi istek)
    {
        try
        {
            var s = await _repo.GetByIdAsync(id);
            if (s is null) return NotFound(new { hata = "Sınıf bulunamadı." });
            s.SinifAdi = istek.SinifAdi; s.Seviye = istek.Seviye; s.Alan = istek.Alan;
            s.Kontenjan = istek.Kontenjan; s.DanismanOgretmenId = istek.DanismanOgretmenId;
            await _repo.UpdateAsync(s);
            return Ok(await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Sınıf silindi." }) : NotFound(new { hata = "Sınıf bulunamadı." });
}

[ApiController]
[Route("api/dersler")]
[Authorize]
public class DerslerController : ControllerBase
{
    private readonly DersRepository _repo;
    public DerslerController(DersRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Create([FromBody] DersIstegi istek)
    {
        try
        {
            var d = new Ders { DersAdi = istek.DersAdi, Alan = istek.Alan, HaftalikSaat = istek.HaftalikSaat };
            var id = await _repo.AddAsync(d);
            return Created($"/api/dersler/{id}", await _repo.GetByIdAsync(id));
        }
        catch (ArgumentException ex) { return BadRequest(new { hata = ex.Message }); }
        catch (MySqlException ex) when (ex.Number == 1062) { return BadRequest(new { hata = "Bu ders zaten kayıtlı." }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Ders silindi." }) : NotFound(new { hata = "Ders bulunamadı." });
}

[ApiController]
[Route("api/ders-programi")]
[Authorize]
public class DersProgramiController : ControllerBase
{
    private readonly DersProgramiRepository _repo;
    private readonly OgrenciRepository _ogrenciRepo;

    public DersProgramiController(DersProgramiRepository repo, OgrenciRepository ogrenciRepo)
    {
        _repo = repo;
        _ogrenciRepo = ogrenciRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? sinifId)
    {
        var rol = User.FindFirstValue(ClaimTypes.Role);
        if (rol == "Ogrenci")
        {
            if (int.TryParse(User.FindFirstValue("KisiId"), out var ogrId))
            {
                var ogr = await _ogrenciRepo.GetByIdAsync(ogrId);
                if (ogr?.SinifId.HasValue == true)
                    return Ok(await _repo.GetBySinifIdAsync(ogr.SinifId.Value));
            }
            return Ok(new List<DersProgramiKaydi>());
        }

        return Ok(sinifId.HasValue ? await _repo.GetBySinifIdAsync(sinifId.Value) : await _repo.GetAllAsync());
    }

    [HttpPost]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Create([FromBody] DersProgramiIstegi istek)
    {
        var kayit = new DersProgramiKaydi
        {
            SinifId = istek.SinifId, DersId = istek.DersId, OgretmenId = istek.OgretmenId,
            Gun = istek.Gun, BaslangicSaati = istek.BaslangicSaati, BitisSaati = istek.BitisSaati,
            Derslik = istek.Derslik
        };
        var id = await _repo.AddAsync(kayit);
        return Created($"/api/ders-programi/{id}", await _repo.GetByIdAsync(id));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Yonetici")]
    public async Task<IActionResult> Delete(int id)
        => await _repo.DeleteAsync(id) ? Ok(new { mesaj = "Ders programı kaydı silindi." }) : NotFound(new { hata = "Kayıt bulunamadı." });
}
