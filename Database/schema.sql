-- =====================================================================
-- DERSHANE TAKİP SİSTEMİ - İLİŞKİSEL MYSQL VERİTABANI ŞEMASI
-- Nesne Tabanlı Programlama (C# ASP.NET Core + MySQL 8.0)
-- =====================================================================

CREATE DATABASE IF NOT EXISTS dershane_takip
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE dershane_takip;

-- 1. VELİLER TABLOSU
CREATE TABLE IF NOT EXISTS veliler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(80) NOT NULL,
    soyad VARCHAR(80) NOT NULL,
    tc_kimlik_no VARCHAR(11) NULL,
    telefon VARCHAR(30) NOT NULL,
    email VARCHAR(120) NULL,
    yakinlik_derecesi VARCHAR(40) NOT NULL DEFAULT 'Veli',
    adres VARCHAR(255) NULL,
    meslek VARCHAR(80) NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 2. ÖĞRETMENLER TABLOSU
CREATE TABLE IF NOT EXISTS ogretmenler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ad VARCHAR(80) NOT NULL,
    soyad VARCHAR(80) NOT NULL,
    tc_kimlik_no VARCHAR(11) NULL,
    telefon VARCHAR(30) NOT NULL,
    email VARCHAR(120) NULL,
    brans VARCHAR(80) NOT NULL,
    maas DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
    ise_baslama_tarihi DATE NOT NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 3. SINIFLAR TABLOSU (FK -> ogretmenler)
CREATE TABLE IF NOT EXISTS siniflar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    sinif_adi VARCHAR(60) NOT NULL UNIQUE,
    seviye VARCHAR(40) NOT NULL,
    alan VARCHAR(20) NOT NULL DEFAULT 'SAY',
    kontenjan INT NOT NULL DEFAULT 20,
    danisman_ogretmen_id INT NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_sinif_danisman
        FOREIGN KEY (danisman_ogretmen_id) REFERENCES ogretmenler(id)
        ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 4. ÖĞRENCİLER TABLOSU (FK -> siniflar, veliler)
CREATE TABLE IF NOT EXISTS ogrenciler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ogrenci_no VARCHAR(30) NOT NULL UNIQUE,
    ad VARCHAR(80) NOT NULL,
    soyad VARCHAR(80) NOT NULL,
    tc_kimlik_no VARCHAR(11) NULL,
    telefon VARCHAR(30) NULL,
    email VARCHAR(120) NULL,
    alan VARCHAR(20) NOT NULL DEFAULT 'SAY',
    sinif_id INT NULL,
    veli_id INT NULL,
    kayit_tarihi DATE NOT NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_ogrenci_sinif
        FOREIGN KEY (sinif_id) REFERENCES siniflar(id)
        ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT fk_ogrenci_veli
        FOREIGN KEY (veli_id) REFERENCES veliler(id)
        ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 5. DERSLER TABLOSU
CREATE TABLE IF NOT EXISTS dersler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ders_adi VARCHAR(80) NOT NULL UNIQUE,
    alan VARCHAR(20) NOT NULL DEFAULT 'ORTAK',
    haftalik_saat INT NOT NULL DEFAULT 2,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 6. HAFTALIK DERS PROGRAMI TABLOSU (FK -> siniflar, dersler, ogretmenler)
CREATE TABLE IF NOT EXISTS ders_programi (
    id INT AUTO_INCREMENT PRIMARY KEY,
    sinif_id INT NOT NULL,
    ders_id INT NOT NULL,
    ogretmen_id INT NOT NULL,
    gun VARCHAR(20) NOT NULL,
    baslangic_saati VARCHAR(10) NOT NULL,
    bitis_saati VARCHAR(10) NOT NULL,
    derslik VARCHAR(30) NOT NULL DEFAULT 'D-101',
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_program_sinif
        FOREIGN KEY (sinif_id) REFERENCES siniflar(id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_program_ders
        FOREIGN KEY (ders_id) REFERENCES dersler(id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_program_ogretmen
        FOREIGN KEY (ogretmen_id) REFERENCES ogretmenler(id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 7. YOKLAMALAR TABLOSU (FK -> ogrenciler, ders_programi)
CREATE TABLE IF NOT EXISTS yoklamalar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ogrenci_id INT NOT NULL,
    ders_programi_id INT NOT NULL,
    tarih DATE NOT NULL,
    durum VARCHAR(20) NOT NULL DEFAULT 'Geldi',
    aciklama VARCHAR(255) NULL,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE KEY uq_yoklama_ogrenci_ders_tarih (ogrenci_id, ders_programi_id, tarih),
    CONSTRAINT fk_yoklama_ogrenci
        FOREIGN KEY (ogrenci_id) REFERENCES ogrenciler(id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_yoklama_program
        FOREIGN KEY (ders_programi_id) REFERENCES ders_programi(id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 8. DENEME SINAVI SONUÇLARI TABLOSU (FK -> ogrenciler)
CREATE TABLE IF NOT EXISTS sinav_sonuclari (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ogrenci_id INT NOT NULL,
    sinav_adi VARCHAR(120) NOT NULL,
    sinav_turu VARCHAR(10) NOT NULL,
    sinav_tarihi DATE NOT NULL,
    bolum1_dogru INT NOT NULL DEFAULT 0,
    bolum1_yanlis INT NOT NULL DEFAULT 0,
    bolum2_dogru INT NOT NULL DEFAULT 0,
    bolum2_yanlis INT NOT NULL DEFAULT 0,
    bolum3_dogru INT NOT NULL DEFAULT 0,
    bolum3_yanlis INT NOT NULL DEFAULT 0,
    bolum4_dogru INT NOT NULL DEFAULT 0,
    bolum4_yanlis INT NOT NULL DEFAULT 0,
    toplam_net DECIMAL(6, 2) NOT NULL DEFAULT 0.00,
    hesaplanan_puan DECIMAL(6, 2) NOT NULL DEFAULT 100.00,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_sinav_ogrenci
        FOREIGN KEY (ogrenci_id) REFERENCES ogrenciler(id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 9. ÖDEMELER VE TAKSİTLER TABLOSU (FK -> ogrenciler)
CREATE TABLE IF NOT EXISTS odemeler (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ogrenci_id INT NOT NULL,
    aciklama VARCHAR(150) NOT NULL,
    toplam_tutar DECIMAL(12, 2) NOT NULL,
    odenen_tutar DECIMAL(12, 2) NOT NULL DEFAULT 0.00,
    taksit_no INT NOT NULL DEFAULT 1,
    toplam_taksit INT NOT NULL DEFAULT 1,
    son_odeme_tarihi DATE NOT NULL,
    odeme_tarihi DATETIME NULL,
    durum VARCHAR(20) NOT NULL DEFAULT 'Bekliyor',
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_odeme_ogrenci
        FOREIGN KEY (ogrenci_id) REFERENCES ogrenciler(id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 10. KULLANICILAR VE YETKİLENDİRME TABLOSU
CREATE TABLE IF NOT EXISTS kullanicilar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kullanici_adi VARCHAR(60) NOT NULL UNIQUE,
    sifre_hash VARCHAR(255) NOT NULL,
    rol VARCHAR(20) NOT NULL DEFAULT 'Ogrenci',
    kisi_id INT NULL,
    ad_soyad VARCHAR(120) NOT NULL,
    email VARCHAR(120) NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;
