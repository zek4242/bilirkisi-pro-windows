# Bilirkişi Pro v364 — Yedekleme ve geri yükleme dayanıklılığı

## Değişiklikler
- SQLite online backup sırasında kaynak ve hedef bağlantılara 30 saniyelik busy timeout eklendi.
- Snapshot backup işleminin kilit/yoğunluk durumlarında yeniden deneme süresi yaklaşık 10 saniyeden 30 saniyeye çıkarıldı.
- Canlı veritabanına geri yüklemede de busy timeout ve 30 saniyeye kadar backup-step retry eklendi.
- Geri yükleme sonrası `sync_outbox` şeması açılışta kullanılan çakışma güvenli merkezi yöntemle normalize edilir.
- Geri yükleme sonrası `PRAGMA integrity_check` ve `PRAGMA foreign_key_check` çalıştırılır; kontrol başarısızsa başarı raporlanmaz.

## Koruma
- Yedek dosyası veya mevcut kullanıcı verileri otomatik silinmez.
- Mevcut kullanıcı/sicil sahipliği kontrolleri değiştirilmedi.
- Mobil uygulama veya canlı Supabase hesabı bağlanmadı.

## Kontroller
- Tüm WPF XAML dosyaları XML parse kontrolünden geçti.
- Tüm C# dosyalarında yorum/dize dışı ayraç kontrolü geçti.
- Kaynakta backup timeout/retry ve geri yükleme sonrası bütünlük kontrolleri doğrulandı.
- Gerçek Windows .NET Framework derlemesi ve gerçek veritabanı geri yükleme testi bu ortamda yapılmadı.
