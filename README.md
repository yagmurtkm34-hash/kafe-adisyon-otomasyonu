# ☕ Kafe Adisyon Sistemi (`KafeAdisyonDB`)

SQL Server ve C# Windows Forms kullanılarak geliştirilmiş masa, adisyon ve raporlama otomasyonu.

## Özellikler
- **İlişkili Veritabanı Yapısı:** `Masalar`, `Urunler` ve `Adisyonlar` tabloları üzerinde yabancı anahtar (FK) ilişkileri ve veritabanı diyagramı.
- **Stored Procedure Tabanlı CRUD:** Masa ve ürün yönetimi ile adisyon işlemlerinin saklı yordamlar üzerinden yürütülmesi.
- **Otomatik Tetikleyiciler ve İndeksler:** Sipariş eklendiğinde ve hesap kapatıldığında masa durumunu güncelleyen trigger'lar (`trg_MasaDoldur`, `trg_MasaBosalt`) ile arama/filtreleme indeksleri (`IX_UrunAdi`, `IX_Kategori`).
- **Adisyon ve Raporlama Ekranı:** Açık adisyonların (`OdendiMi = 0`) listelenmesi, sipariş ekleme (`sp_SiparisEkle`), hesap kapatma (`sp_HesapKapat`), gün sonu cirosu (`OdendiMi = 1`) ve en çok satan ürün bilgisi.

## Kullanılan Teknolojiler
- C# Windows Forms (`System.Data.SqlClient`)
- Microsoft SQL Server & SSMS (`KafeAdisyonDB`)

## Ekran Görüntüleri

### Veritabanı ve SQL Yapısı
- **Veritabanı Diyagramı:** ![Veritabanı Diyagramı](diyagram.png)
- **CRUD Saklı Yordamları:** ![CRUD Saklı Yordamları](crud-islemleri.png)
- **Trigger ve İndeksler:** ![Trigger ve İndeksler](trigger-index.png)
- **Stored Procedure Çalıştırma:** ![SP Çalıştırma](sp-calistirma.png)
- **Özel Sorgular ve Raporlar:** ![Özel Sorgular](ozel-sorgular.png)

### Windows Forms Uygulaması
- **Ana Form ve Adisyon Ekranı:** ![Ana Form Ekranı](form-ekrani.png)
- **Sipariş Ekleme:** ![Sipariş Ekleme](siparis-ekleme.png)
- **Hesap Kapatma:** ![Hesap Kapatma](hesap-kapatma.png)

## Kurulum ve Çalıştırma
1. `kafe_adisyon.sql` betiğini SSMS üzerinde çalıştırarak `KafeAdisyonDB` veritabanını oluşturun.
2. `Baglanti.cs` (veya bağlantı dizesinin bulunduğu sınıf) içindeki bağlantı bilgisini yerel SQL Server örneğinize göre düzenleyin.
3. Projeyi Visual Studio'da açıp `F5` ile çalıştırın.
