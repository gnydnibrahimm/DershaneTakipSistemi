using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using DershaneTakipSistemi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace DershaneTakipSistemi.Services;

/// <summary>
/// SOYUTLAMA & KAPSÜLLEME: HMAC-SHA256 imzalı oturum token üretimi ve doğrulaması.
/// </summary>
public class TokenServisi
{
    private readonly byte[] _secretKey;

    public TokenServisi(IConfiguration config)
    {
        var secret = config["Auth:TokenSecret"] ?? "DershaneTakipSistemi-OOP-2026-GizliAnahtar-9f3a8c1e7b2d";
        _secretKey = Encoding.UTF8.GetBytes(secret);
    }

    public string TokenUret(Kullanici kullanici)
    {
        var payload = new TokenPayload(
            kullanici.Id,
            kullanici.KullaniciAdi,
            kullanici.AdSoyad,
            kullanici.RolMetni,
            kullanici.KisiId,
            DateTimeOffset.UtcNow.AddHours(12).ToUnixTimeSeconds());

        var json = JsonSerializer.Serialize(payload);
        var payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(json));
        var sigB64 = Base64UrlEncode(Sign(payloadB64));
        return $"{payloadB64}.{sigB64}";
    }

    public ClaimsPrincipal? TokenDogrula(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 2) return null;

        var expectedSig = Sign(parts[0]);
        byte[] actualSig;
        try { actualSig = Base64UrlDecode(parts[1]); }
        catch { return null; }

        if (!CryptographicOperations.FixedTimeEquals(expectedSig, actualSig))
            return null;

        TokenPayload? payload;
        try
        {
            var json = Encoding.UTF8.GetString(Base64UrlDecode(parts[0]));
            payload = JsonSerializer.Deserialize<TokenPayload>(json);
        }
        catch { return null; }

        if (payload is null || payload.Exp < DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            return null;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, payload.Id.ToString()),
            new(ClaimTypes.Name, payload.KullaniciAdi),
            new(ClaimTypes.Role, payload.Rol),
            new("AdSoyad", payload.AdSoyad),
            new("KisiId", payload.KisiId?.ToString() ?? "")
        };

        var identity = new ClaimsIdentity(claims, TokenAuthenticationHandler.SchemeName);
        return new ClaimsPrincipal(identity);
    }

    private byte[] Sign(string data)
    {
        using var hmac = new HMACSHA256(_secretKey);
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    }

    private static string Base64UrlEncode(byte[] bytes)
        => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] Base64UrlDecode(string str)
    {
        var s = str.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }

    private record TokenPayload(int Id, string KullaniciAdi, string AdSoyad, string Rol, int? KisiId, long Exp);
}

/// <summary>
/// KALITIM (Inheritance): ASP.NET Core AuthenticationHandler sınıfından türeyen Bearer Token işleyici.
/// </summary>
public class TokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "DershaneToken";
    private readonly TokenServisi _tokenServisi;

    public TokenAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        TokenServisi tokenServisi)
        : base(options, logger, encoder)
    {
        _tokenServisi = tokenServisi;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());

        var token = authHeader["Bearer ".Length..].Trim();
        var principal = _tokenServisi.TokenDogrula(token);
        if (principal is null)
            return Task.FromResult(AuthenticateResult.Fail("Geçersiz veya süresi dolmuş oturum."));

        var ticket = new AuthenticationTicket(principal, SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }
}
