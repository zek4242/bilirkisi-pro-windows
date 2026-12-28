# Bilirkişi Pro v339 — Giden dosya/ödeme eşitleme motoru

## Eklenen
- `BilirkisiSyncWorker` SQLite outbox kayıtlarını sırayla işler.
- Dosyaları `owner_sicil + legacy_id` doğal anahtarıyla merkezi `bp_cases` tablosuna upsert eder.
- Ödemeleri önce merkezi dosya eşlemesini bulup `case_id + legacy_id` anahtarıyla upsert eder.
- Başarılı kayıtların outbox satırını kaldırır; hatalarda deneme sayısı/hata metni saklanır.
- Mesaj kayıtları desteklenmediği için kuyruktan silinmez; `Unsupported` sayılır.
- Silinmiş ödeme kayıtları remote mapping/tombstone protokolü netleşene kadar kuyruğunda tutulur.
- REST katmanına doğal anahtarlı upsert ve delete metodu eklendi.

## Bilinçli güvenlik sınırı
Bu worker henüz uygulama arka planına otomatik bağlanmadı; UI thread üzerinde çalıştırılmamalı. Pull/merge, ödeme silme ve mesaj UUID eşlemesi henüz tamamlanmadı. Sunucuda migration'ın tüm sürümleri uygulanmış ve kullanıcı `bp_user_links` ile eşleştirilmiş olmalı.

## Test
Statik kaynak kontrolleri ve ZIP bütünlüğü yapılabilir. Bu ortamda Windows .NET Framework derleyicisi ve canlı Supabase bağlantısı bulunmadığından derleme/canlı sync testi yapılmadı.
