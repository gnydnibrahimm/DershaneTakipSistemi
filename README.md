# AkademiTakip — Dershane Takip Sistemi (C# OOP + ASP.NET Core + MySQL)

Nesne Tabanlı Programlama (OOP) dersi için geliştirilmiş, **C# (.NET 10 / ASP.NET Core)** ve **ilişkisel MySQL 8.0** veritabanı kullanan tam kapsamlı dershane takip ve yönetim sistemidir.

---

## 1. Uygulanan 4 Temel OOP İlkesi

| OOP İlkesi | Projedeki Somut Uygulamaları |
|---|---|
| **Soyutlama (Abstraction)** | `BaseEntity`, `Kisi`, `SinavSonucu`, `BaseRepository<T>` soyut sınıfları ile `IRepository<T>`, `IOdemeHesaplayici`, `IKimlikDogrulamaServisi` arayüzleri |
| **Kalıtım (Inheritance)** | `BaseEntity` → `Kisi` → (`Ogrenci`, `Ogretmen`, `Veli`, `Yonetici`)<br>`BaseEntity` → `SinavSonucu` → (`TytSinavSonucu`, `AytSinavSonucu`)<br>`BaseRepository<T>` → 9 somut MySQL Repository sınıfı |
| **Kapsülleme (Encapsulation)** | `Kisi` içinde 11 haneli TC ve e-posta doğrulaması, `Sinif.Kontenjan` (1-100), `TytSinavSonucu`/`AytSinavSonucu` soru sınırları, `Odeme.OdemeAl()` fazla ödeme koruması, `Kullanici.SifreHash` (`private set`) |
| **Çok Biçimlilik (Polymorphism)** | `List<Kisi>` üzerinden `RolAdi`, `GetOzetBilgi()`, `YetkiAciklamasiGetir()`, `IletisimKartiGetir()` çağrıları; `SinavSonucu` üzerinden TYT ve AYT `NetHesapla()` & `PuanHesapla()` hesaplamaları; `IOdemeHesaplayici.TaksitPlaniOlustur()` metot aşırı yüklemesi (Overloading) |

### Sınıf Diyagramı (UML)

```mermaid
classDiagram
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
        +GetOzetBilgi()* string
    }

    class Kisi {
        <<abstract>>
        -string _tcKimlikNo
        -string _email
        +string Ad
        +string Soyad
        +string TamAd
        +RolAdi* string
        +YetkiAciklamasiGetir()* string
        +IletisimKartiGetir() string
    }

    class Ogrenci {
        +string OgrenciNo
        +string Alan
        +int? SinifId
        +int? VeliId
        +SinifDegistir(int?)
    }

    class Ogretmen {
        +string Brans
        +decimal Maas
        +MaasGuncelle(decimal)
    }

    class Veli {
        +string YakinlikDerecesi
        +string Meslek
    }

    class Yonetici {
        +string Unvan
        +string Departman
    }

    class SinavSonucu {
        <<abstract>>
        +string SinavAdi
        +SinavTuru* string
        +NetHesapla()* decimal
        +PuanHesapla()* decimal
    }

    class TytSinavSonucu {
        +SonuclariAyarla(...)
        +NetHesapla() decimal
        +PuanHesapla() decimal
    }

    class AytSinavSonucu {
        +SonuclariAyarla(...)
        +NetHesapla() decimal
        +PuanHesapla() decimal
    }

    BaseEntity <|-- Kisi
    Kisi <|-- Ogrenci
    Kisi <|-- Ogretmen
    Kisi <|-- Veli
    Kisi <|-- Yonetici
    BaseEntity <|-- SinavSonucu
    SinavSonucu <|-- TytSinavSonucu
    SinavSonucu <|-- AytSinavSonucu
```

---

## 2. İlişkisel MySQL Veritabanı (10 Tablo + Foreign Keys)

Şema dosyası: [`Database/schema.sql`](Database/schema.sql)

1. `veliler`
2. `ogretmenler`
3. `siniflar` (`danisman_ogretmen_id` → `ogretmenler.id`)
4. `ogrenciler` (`sinif_id` → `siniflar.id`, `veli_id` → `veliler.id`)
5. `dersler`
6. `ders_programi` (`sinif_id`, `ders_id`, `ogretmen_id`)
7. `yoklamalar` (`ogrenci_id`, `ders_programi_id`)
8. `sinav_sonuclari` (`ogrenci_id`)
9. `odemeler` (`ogrenci_id`)
10. `kullanicilar` (PBKDF2-SHA256 parola hash + rol bazlı erişim)

---

## 3. Çalıştırma Adımları

### Seçenek A: Yerel MySQL 8.0 ile
1. MySQL servisini başlatın ve `dershane_takip` veritabanını oluşturun (`appsettings.json` içindeki bağlantı dizesini kendi şifrenize göre güncelleyebilirsiniz).
2. Uygulamayı başlatın (ilk açılışta tablolar ve demo veriler otomatik oluşturulur):
```bash
dotnet run
```
3. Tarayıcıdan açın: `http://localhost:5050`

### Seçenek B: Docker ile MySQL başlatarak
```bash
docker compose up -d
dotnet run
```

---

## 4. Sunum İçin Hazır Demo Hesapları

| Rol | Kullanıcı Adı | Şifre | Yetki Kapsamı |
|---|---|---|---|
| **Yönetici** | `admin` | `123456` | Tüm modüllerde tam CRUD + Ödeme planı & tahsilat |
| **Öğretmen** | `ogretmen` | `123456` | Sınıf/ders programı görüntüleme, yoklama alma, TYT/AYT sınav girişi |
| **Öğrenci** | `ogrenci` | `123456` | Yalnızca kendi ders programı, devamsızlık, sınav sonuçları ve taksitleri |

> **Sunum İpucu:** Sol menüdeki **"OOP & Veritabanı Mimarisi"** sekmesine girerek hocanıza canlı `List<Kisi>` polimorfizm çıktısını, `TytSinavSonucu`/`AytSinavSonucu` karşılaştırmasını, kapsülleme hata koruma testlerini ve canlı MySQL Foreign Key tablosunu gösterebilirsiniz!
