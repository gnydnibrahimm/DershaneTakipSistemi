using System.Text.Json.Serialization;
using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Interfaces;
using DershaneTakipSistemi.Repositories;
using DershaneTakipSistemi.Services;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// API Controllers & JSON ayarları
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Rol Tabanlı İmzalı Bearer Token Kimlik Doğrulama
builder.Services.AddSingleton<TokenServisi>();
builder.Services.AddAuthentication(TokenAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, TokenAuthenticationHandler>(
        TokenAuthenticationHandler.SchemeName, _ => { });

builder.Services.AddAuthorization();

// Bağımlılık Enjeksiyonu (Dependency Injection — Soyutlamalar üzerinden)
builder.Services.AddSingleton<DatabaseConnectionFactory>();
builder.Services.AddScoped<DatabaseInitializer>();

builder.Services.AddScoped<VeliRepository>();
builder.Services.AddScoped<OgretmenRepository>();
builder.Services.AddScoped<SinifRepository>();
builder.Services.AddScoped<OgrenciRepository>();
builder.Services.AddScoped<DersRepository>();
builder.Services.AddScoped<DersProgramiRepository>();
builder.Services.AddScoped<YoklamaRepository>();
builder.Services.AddScoped<SinavRepository>();
builder.Services.AddScoped<OdemeRepository>();
builder.Services.AddScoped<KullaniciRepository>();

builder.Services.AddScoped<IKimlikDogrulamaServisi, KimlikDogrulamaServisi>();
builder.Services.AddScoped<IOdemeHesaplayici, OdemeHesaplamaServisi>();
builder.Services.AddScoped<OopDemoServisi>();

var app = builder.Build();

// Başlangıçta MySQL şemasını ve demo verilerini doğrula
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
