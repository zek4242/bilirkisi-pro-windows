# Bilirkişi Pro — Merkezi altyapı paketi

Bu geliştirme, mevcut yerel WPF/SQLite uygulamasını bozmadan merkezi sisteme geçiş için gerçek backend dosyalarını ekler.

## Eklenenler
- `supabase/migrations/202612280001_bilirkisi_pro_core.sql`: `bp_` önekli kullanıcı-sicil, dosya, ödeme, mesaj, yönetici dosya erişimi ve senkronizasyon tabloları. Mevcut tablolara dokunmaz.
- `supabase/functions/sicil-login/index.ts`: Sicil + parola ile Supabase Auth oturumu açan Edge Function. `service_role` yalnızca sunucu ortamında kalır.

## Kurulum için gereken Supabase işlemleri
1. Migration SQL dosyasını Supabase SQL Editor'de çalıştırın.
2. Auth kullanıcılarını oluşturun (e-posta/parola). Her kullanıcı için Auth UUID'sini doğrulayın.
3. `bp_user_links` tablosuna `user_id`, `sicil`, `display_name`, `role`, `active` kaydı ekleyin. Bu tabloya istemciden yazma izni yoktur.
4. Edge Function'ı `sicil-login` adıyla deploy edin.
5. Function secrets: `SUPABASE_URL`, `SUPABASE_ANON_KEY`, `SUPABASE_SERVICE_ROLE_KEY`.
6. En az 3 test hesabıyla (user/admin/proadmin) RLS testleri yapın.

## Güvenlik / davranış
- Standart üye ve Pro Yönetici yalnızca kendi dosyalarını görebilir.
- Yönetici yalnızca `bp_case_access` ile kendisine atanmış dosyaları görebilir.
- Mesajlar yalnızca gönderen/alıcıya görünür.
- `service_role` masaüstü veya mobil uygulamaya konmaz.
- Sicil numarası parola yerine geçmez; parola Supabase Auth'ta doğrulanır.
- SQL mevcut `public.cases`, `public.messages`, `public.profiles` tablolarını değiştirmez.

## Dürüst test durumu
Bu ortamda canlı Supabase projesine deploy veya SQL uygulaması yapılmadı. Bu paket backend kodunu hazırlar; masaüstü WPF login ve tam çift yönlü senkronizasyon henüz bağlanmış değildir. Bunlar bir sonraki bütünleşik uygulama adımıdır.
