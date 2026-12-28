# Bilirkişi Pro v352 — sync_outbox otomatik onarımı

## Kullanıcıdan gelen hata
`error in trigger bp_outbox_cases_insert: no such table: main.sync_outbox`

## Kök neden
SQLite veritabanında `cases` tablosu üzerinde senkronizasyon tetikleyicisi bulunuyor, ancak tetikleyicinin kayıt yazdığı `sync_outbox` tablosu eksik. Bu durum özellikle eski/yedekten açılan veritabanlarında görülebilir.

## Düzeltme
- `BilirkisiLocalOutbox.EnsureQueueTable()` eklendi.
- Normal uygulama başlangıcında kullanılan `Ensure()` aynı güvenli tablo hazırlama metodunu çağırır.
- Yedek veritabanı açılır açılmaz, kullanıcı doğrulama ve dosya sahipliği güncellemesinden önce `sync_outbox` tablosu oluşturulur.
- `CREATE TABLE IF NOT EXISTS` kullanıldığı için mevcut kuyruk satırları silinmez veya yeniden oluşturulmaz.
- Eski tetikleyiciler korunur; hedef tablo tekrar oluşturulduğu için geçerli hale gelir.

## Testler
- SQLite senaryosunda: tetikleyici korunurken `sync_outbox` tablosu kaldırıldı; uygulamanın onarım SQL'i tabloyu yeniden oluşturdu; `cases` INSERT tetikleyicisi kuyruğa kayıt yazdı.
- Mevcut sıra verilerinin korunduğu ayrıca kontrol edildi.
- Gerçek Windows WPF derlemesi bu ortamda çalıştırılamadı; Windows'ta DERLE.bat ile doğrulanmalı.
