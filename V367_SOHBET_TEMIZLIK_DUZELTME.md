# Bilirkişi PRO v367 — Yerel sohbet temizliği düzeltmesi

- v366 temiz başlangıç geçiş anahtarı v2 olarak yenilendi.
- Böylece v366 geçiş işareti daha önce yazılmış bilgisayarlarda da, sonraki başarılı bulut girişinde temizlik yeniden bir kez çalışır.
- Temizlik öncesinde mevcut SQLite veritabanının güvenlik yedeği alınır.
- Yerel `messages`, `broadcast_reads`, `notification_reads`, `cases`, `payments`, eşleme tabloları ve bekleyen `sync_outbox` kayıtları temizlenir.
- `users`, sicil/parola/rol bilgileri korunur.
- İşlem yalnızca başarılı bulut oturumunda çalışır; çevrimdışı girişte tetiklenmez.
- Eski yerel sohbetler ve iş kayıtları güvenlik yedeğinde kalır; uygulamanın aktif veritabanında görünmez.
- EXE bu ortamda derlenmedi. Windows'ta `DERLE.bat` çalıştırılmalıdır.
