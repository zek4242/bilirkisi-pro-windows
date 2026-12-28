# Bilirkişi Pro v354 — İşlem öncesi sync_outbox garantisi

## Kullanıcının tekrar aldığı hata
`error in trigger bp_outbox_cases_insert: no such table: main.sync_outbox`

Önceki açılış onarımları tabloyu yalnızca `Open()`/`Ensure()` aşamasında oluşturmaya çalışıyordu. Buna rağmen çalışma anında tetikleyicinin hedef tablosu eksik kalabildiği için yalnızca başlangıç onarımına güvenmek yeterli değildi.

## Bu sürümdeki kök-seviye koruma
- `SetupDB.Q()` içine, `cases`, `payments` veya `messages` üzerinde INSERT/UPDATE/DELETE/REPLACE çalıştırılmadan hemen önce bir güvenlik kontrolü eklendi.
- Hedef kuyruk tablosu yoksa, aynı SQLite bağlantısı üzerinde ve iş sorgusu hazırlanmadan önce `CREATE TABLE IF NOT EXISTS sync_outbox` çalıştırılır.
- Böylece mevcut tetikleyici çalıştığı anda `main.sync_outbox` kesin olarak bulunur.
- Kontrol yalnızca tetikleyici çalıştırabilecek iş yazımlarında devreye girer; outbox tablosunun kendi DROP/ALTER geçişine müdahale etmez.
- Mevcut kuyruk satırları ve tetikleyiciler silinmez veya yeniden adlandırılmaz.

## Yeniden üretim testi
- `cases` tetikleyicileri mevcutken `sync_outbox` tablosu bilerek silindi.
- Case INSERT, UPDATE, DELETE işlemleri uygulandı.
- Payment ve message INSERT işlemleri uygulandı.
- Güvenlik kontrolü tabloyu tetikleyiciden önce yeniden oluşturdu.
- Beş tetikleyici kaydı kuyruğa başarıyla yazıldı.
- SQLite `PRAGMA integrity_check`: `ok`.

## Statik kontroller
- C# kaynaklarında yorum/string ayrıştırmalı ayraç kontrolü: başarılı.
- XAML XML parse: başarılı.
- ZIP bütünlüğü: oluşturma sonrası test edilecek.

## Dürüst test sınırı
Bu ortamda Windows .NET Framework derleyicisi ve WPF çalışma zamanı yok. Dolayısıyla gerçek Windows EXE derlemesi ve program açılış testi burada yapılmadı. Bu paket kaynak düzeltmesini içerir; Windows'ta DERLE.bat ile yeniden derlenmesi gerekir.
