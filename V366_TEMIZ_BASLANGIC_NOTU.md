# Bilirkişi PRO v366 — Temiz başlangıç yerel uygulaması

- Supabase üzerinde kullanıcı/sicil/parola tabloları korunarak eski dosya, ödeme ve mesaj kayıtları temizlendi (kullanıcının SQL Editor ekranında doğruladığı sonuç).
- Bu sürümde ilk başarılı bulut girişinde her Windows kurulumunda yerel eski iş verileri bir kez temizlenir.
- Temizlik öncesinde `Veritabani/GuvenlikYedekleri/BulutTemizBaslangicOncesi-*.db` adıyla tam SQLite güvenlik yedeği alınır.
- `users`, sicil, yerel parola özeti ve rol tabloları korunur.
- `cases`, `payments`, `messages`, `notification_reads`, varsa `broadcast_reads`, uzaktaki kayıt eşleme tabloları ve bekleyen `sync_outbox` temizlenir.
- Eski outbox kayıtları temizlendiği için eski verilerin tekrar buluta gönderilmesi engellenir.
- Temizlik yalnızca başarılı bulut girişinde yapılır; internet yokken yerel giriş bu işlemi başlatmaz.
- Her yerel veritabanında `local_migrations` tablosuna tek seferlik işaret yazılır.

## Derleme / doğrulama

Windows `.NET Framework 4.x` C# derleyicisi bu çalışma ortamında bulunmadığından EXE derlemesi ve Windows çalışma testi yapılmadı. `DERLE.bat` Windows üzerinde çalıştırılmalıdır.
