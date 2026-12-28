# Bilirkişi Pro v343 — Eşitleme durumu ve güvenli kapanış

- Ana pencere kapanırken arka plan senkronizasyon zamanlayıcısı durdurulur.
- SQLite bağlantısı kapatılmadan önce worker'ın yeni turları durdurulur.
- Karşılama alanının araç ipucunda gerçek servis durumu ve son senkronizasyon özeti gösterilir.
- Bulut oturumu yoksa yerel çalışma modu belirtilir.

Canlı senkronizasyon başarısı ancak Supabase migration, Auth kullanıcı eşleştirmeleri ve RLS politikaları gerçek projede uygulanıp iki ayrı cihazla test edilince doğrulanabilir. Windows derlemesi bu ortamda yapılamadı.
