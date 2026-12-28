# Bilirkişi Pro v337 — Çakışma güvenli sürümleme altyapısı

Bu sürüm merkezi veritabanındaki dosya, ödeme ve mesaj kayıtlarına bağımsız artan `version` ve `updated_at` alanları ekler.

- Her insert/update işleminde sunucu tarafında updated_at güncellenir.
- Update sırasında version otomatik bir artırılır.
- Ödeme değişiklik günlüğü artık üst dosyanın sürümünü değil kendi ödeme sürümünü kullanır.
- Mesaj değişiklik günlüğü kendi sürümünü hem gönderen hem alıcı sicilinin akışına yazar.
- `ALTER TABLE ... ADD COLUMN IF NOT EXISTS` kullanıldığı için mevcut veriler silinmez.

Bu, çakışma çözümü için gerekli sunucu altyapısıdır; masaüstü/mobil istemci tarafında henüz otomatik pull/push ve kullanıcıya sunulan çakışma ekranı değildir. Migration canlı Supabase'e uygulanmadı. Windows derlemesi yapılmadı.
