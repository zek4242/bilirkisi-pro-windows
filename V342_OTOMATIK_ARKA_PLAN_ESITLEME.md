# Bilirkişi Pro v342 — Otomatik arka plan eşitlemesi

## Kaynakta yapılanlar
- Önceki yalnızca bağlantı denetimi yapan timer, gerçek authenticated push/pull worker'a dönüştürüldü.
- Başarılı ve doğrulanmış bulut oturumundan sonra 45 saniyelik periyodik senkronizasyon başlatılır.
- Access token süresi dolmuşsa refresh token ile yenilenir; profil/sicil tekrar doğrulanır.
- Her turda en fazla 50 giden, 100 gelen değişiklik işlenir.
- Senkronizasyon WPF UI thread dışında çalışır.
- SQLite `SetupDB.Q` çağrıları ortak kilitle seri hale getirildi.
- Son senkronizasyon özeti ve durum bilgisi servis üzerinde tutulur.
- Bulut oturumu olmayan yerel kullanıcılar için arka plan senkronizasyonu başlatılmaz.

## Bilinçli sınırlar
- Bu timer yalnızca kaynak koddaki worker'ı çağırır; canlı Supabase RLS/şema ve API uyumluluğu doğrulanmadan üretim çalışması garanti edilemez.
- Push/pull sırasında alan bazlı çakışma çözümü henüz yoktur.
- `SetupDB.Close/Open/Snapshot` gibi Q dışındaki DB işlemleri henüz aynı kilit protokolüne taşınmamıştır.
- Uygulama kapanışında timer'ın durdurulması ayrıca bağlanmalıdır.
- Gerçek Windows derlemesi ve iki cihazlı canlı test yapılmadı.
