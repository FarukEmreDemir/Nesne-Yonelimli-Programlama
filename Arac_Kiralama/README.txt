# C# WinForms — Kalıtım ve Veritabanı Entegrasyonlu Araç Kiralama Sistemi

Nesne yönelimli programlama (OOP) kalıtım yapısını (`Arac` → `Otomobil`), SQL Server ilişkisel veritabanı tasarımını ve ADO.NET işlemlerini birleştiren masaüstü araç kiralama otomasyonu.

## Veritabanı ve Sunucu Bilgileri

- **SQL Server Adı:** `localhost` (Örnek makine: `DESKTOP-K6TASUE`)
- **Veritabanı Adı:** `AracKiralamaDB`
- **Tablolar:** `Araclar` (1) — (N) `Kiralamalar`
- **Bağlantı Cümlesi:**
  ```text
  Server=localhost; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;