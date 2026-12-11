# Sürüm Notları (Changelog)

## [v1.3.0] - 2026-12-11
### Eklenenler
- Admin girişi yapıldığında **Admin Hoşgeldin!** modalı açılır ve 2.5 saniye sonra otomatik kapanır (isteğe bağlı Tamam butonuyla da kapatılabilir).
- Standart kullanıcı girişi yapıldığında hoşgeldin bildirim sesi çalar.

## [v1.2.0] - 2026-12-11
### Eklenenler
- Sol menü altına **Başlıklar** paneli (`LeftTopicsPanel`) eklendi; yeni açılan başlıklar hem sol hem sağ panelde anında listelenir.

### Güvenlik & Yetkilendirme
- **Yeni Başlık Aç** yetkisi yalnızca `ADMIN` rolüne sınırlandırıldı; standart yazarlar için buton gizlendi ve kod tarafında engellendi.

## [v1.1.0] - 2026-12-11
### Eklenenler
- Giriş (Login) ve Kayıt (Register) ekranları (`admin / 123`, `kullanıcı / 123`).
- SQLite `Users` tablosu, şifre değiştirme ve profil fotoğrafı yükleme.
- Profilim sayfası (toplam entry sayısı ve geçmiş entry listesi).

### Düzeltmeler
- Yeni başlık açıldığında başlık listesinin arama filtresi nedeniyle güncellenmemesi sorunu giderildi.

## [v1.0.0] - 2026-12-11
### Eklenenler
- Avalonia UI Dark Dashboard tasarım dilinde Ekşi Sözlük benzeri form uygulaması.
- Nesne tabanlı `User`, `Topic`, `Entry` modelleri ve `ADMIN` / `YAZAR` rozetleri.
- SQLite veritabanı entegrasyonu.
