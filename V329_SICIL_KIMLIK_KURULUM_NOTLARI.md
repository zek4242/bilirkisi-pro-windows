# BİLİRKİŞİ PRO — v329 Sicil kimlik altyapısı

## Bu pakette
- `SUPABASE_V329_SICIL_KIMLIK_MIGRASYONU.sql`: Supabase Auth UUID ile sicil numarasını eşleştiren ayrı tabloyu oluşturur.
- Mevcut `public.profiles`, `auth.users`, yerel SQLite kullanıcıları, mesajlar ve dosyalar silinmez veya yeniden yazılmaz.
- RLS etkinleştirilir. Oturum açmış kullanıcı yalnızca kendi sicil bağlantısını okuyabilir.
- İstemciden bağlantı kaydı ekleme/değiştirme/silme izni verilmez.

## Uygulama notu
Bu migration mevcut uygulamanın giriş yöntemini henüz değiştirmez. Güvenli hesap eşleştirmesi için önce Auth kullanıcılarının hangi sicile ait olduğu yönetici tarafından doğrulanmalı; sonra bağlantı kayıtları güvenilir SQL Editor veya sunucu tarafı yönetici işleviyle eklenmelidir.

## Güvenlik kararı
`service_role` anahtarı masaüstü veya mobil uygulamaya kesinlikle gömülmez. Sicil numarası tek başına kimlik doğrulama sırrı değildir. Kullanıcı, Supabase Auth ile doğrulandıktan sonra `auth.uid()` üzerinden kendi sicil bağlantısına erişir.

## Uygulama sırası
1. Önce SQL migration Supabase SQL Editor'de çalıştırılır.
2. Auth kullanıcıları ile sicil sahipliği idari kayıtlar üzerinden doğrulanır.
3. Bağlantı satırları güvenilir yönetici kanalıyla eklenir.
4. Sonraki sürümde masaüstü girişine Auth doğrulaması eklenir.
5. En son RLS kontrollü senkronizasyon devreye alınır.

## Test sınırı
Bu çalışma ortamında canlı Supabase projesine bağlanıp SQL çalıştırılmadı. Migration kaynak dosyası hazırlandı; canlı veritabanında uygulanmış gibi değerlendirilmemelidir.
