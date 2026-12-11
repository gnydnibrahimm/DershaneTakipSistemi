using System.Security.Claims;
using DershaneTakipSistemi.DTOs;
using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DershaneTakipSistemi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IKimlikDogrulamaServisi _authService;
    private readonly TokenServisi _tokenServisi;

    public AuthController(IKimlikDogrulamaServisi authService, TokenServisi tokenServisi)
    {
        _authService = authService;
        _tokenServisi = tokenServisi;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] GirisIstegi istek)
    {
        var kullanici = await _authService.GirisYapAsync(istek.KullaniciAdi, istek.Sifre);
        if (kullanici is null)
            return Unauthorized(new { hata = "Kullanıcı adı veya şifre hatalı." });

        var token = _tokenServisi.TokenUret(kullanici);
        return Ok(new
        {
            token,
            id = kullanici.Id,
            kullaniciAdi = kullanici.KullaniciAdi,
            adSoyad = kullanici.AdSoyad,
            rol = kullanici.RolMetni,
            kisiId = kullanici.KisiId,
            email = kullanici.Email
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { mesaj = "Oturum kapatıldı." });
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        if (User.Identity?.IsAuthenticated != true)
            return Ok(new { authenticated = false });

        var kisiIdStr = User.FindFirstValue("KisiId");
        int? kisiId = int.TryParse(kisiIdStr, out var parsed) ? parsed : null;

        return Ok(new
        {
            authenticated = true,
            id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0"),
            kullaniciAdi = User.Identity?.Name ?? "",
            adSoyad = User.FindFirstValue("AdSoyad") ?? "",
            rol = User.FindFirstValue(ClaimTypes.Role) ?? "",
            kisiId
        });
    }
}
