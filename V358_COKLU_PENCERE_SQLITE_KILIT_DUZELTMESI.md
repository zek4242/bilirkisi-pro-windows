# Bilirkişi Pro v358 — Çoklu pencere SQLite kilitlenmesi

## Kullanıcıda görülen hata
İkinci Bilirkişi Pro penceresi açılırken `System.Exception: database is locked`. Stack trace, bir saniyelik DispatcherTimer üzerinden `UpdateBell()` içindeki okunmamış mesaj sayısı sorgusuna ulaşıyor.

## Düzeltmeler
- `winsqlite3.dll` için `sqlite3_busy_timeout` bağlandı; her bağlantı kilitli yazma işlemi için 15 saniyeye kadar bekler.
- Veritabanı bağlantısında WAL günlükleme modu ve `synchronous=NORMAL` ayarlanır. WAL, okuyucuların yazma işlemleriyle daha iyi eşzamanlı çalışmasını sağlar; SQLite yine tek yazarı sıraya alır.
- Ana ekrandaki bildirim/karşılama veritabanı yoklaması saniyede bir yerine beş saniyede bir yapılır.
- Mevcut kayıtlar veya tablolar silinmez.

## Kontroller
- C# kaynaklarında yorum/dize dışı ayraç kontrolü başarılı.
- XAML XML parse başarılı.
- Gerçek Windows derlemesi bu ortamda yapılamadı; ikinci örnekle gerçek çoklu-pencere testi kullanıcı bilgisayarında doğrulanmalı.
