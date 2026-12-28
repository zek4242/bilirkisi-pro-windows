# Bilirkişi Pro v335 — Merkezi rol doğrulama

- Bulut oturumu başarılı olduktan sonra `bp_user_links` tablosundan kendi profilini okur.
- Kullanıcı UUID'si `auth.uid()` ile eşleştirilir; istemciden sicil veya rol göndererek yetki yükseltilemez.
- Sicil, aktiflik ve rol değerleri doğrulanır.
- Bulut profili geçerliyse rol, yerel SQLite rolünün önüne geçer.
- Bulut doğrulaması yoksa mevcut yerel/çevrimdışı rol davranışı korunur.

Bu geliştirme yalnızca istemci tarafı kaynak entegrasyonudur. Supabase migration ve Auth eşleştirmeleri canlı projeye uygulanmadıkça bulut rolü alınamaz. Yerel giriş halen ilk doğrulama kapısıdır.

Test: statik kaynak kontrolleri yapılabilir; bu ortamda Windows .NET Framework derleyicisi yoktur. Canlı RLS testi yapılmamıştır.
