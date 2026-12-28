# Bilirkişi Pro v333 — Yerel senkronizasyon kuyruğu

## Kaynakta eklenen
- Supabase PostgREST için doğrulanmış bearer token kullanan GET/POST/UPSERT/PATCH istemcisi.
- Yerel SQLite `sync_outbox` ve `sync_state` tabloları.
- Dosya, ödeme ve mesaj tablolarındaki INSERT/UPDATE/DELETE işlemlerini outbox'a kaydeden SQLite trigger'ları.
- Eski kayıtlar silinmez veya yeniden yazılmaz; şema `CREATE IF NOT EXISTS` ile genişletilir.
- Outbox şeması uygulama başlangıcında idempotent biçimde hazırlanır.

## Önemli sınır
Bu sürüm henüz outbox kayıtlarını buluta gönderen arka plan worker'ını veya uzaktan kayıtları SQLite'a indiren pull/merge motorunu çalıştırmaz. `BilirkisiSyncApi` HTTP taşıma katmanıdır; tam senkronizasyon tamamlanmış değildir. Bu bilinçli bir sınırdır: `payment` için remote case ID eşlemesi ve silme tombstone protokolü netleşmeden veri göndermek kayıt bütünlüğünü bozabilir.

## Test durumu
- Kaynak dosyası derleme kontrol listesine ve C# kaynak listesine eklendi.
- Başlangıçta outbox şema kurulum çağrısı eklendi.
- Windows .NET Framework derleyicisi bu ortamda bulunmadığından gerçek derleme yapılamadı.
- Canlı Supabase deploy veya API testi yapılmadı.
