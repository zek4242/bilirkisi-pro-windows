# Sicil ve mevcut parola ile ilk bulut girişi

## Hazırlanan bileşenler
1. `Bilirkişi_Pro_Sicil_Gecis_Kullanici_Verileri.sql`: Yüklenen pilot.db içindeki 10 kullanıcının PBKDF2-SHA256 parola doğrulayıcılarını (parolanın kendisi değil), rollerini ve görünen adlarını service-role dışında okunamayan `bp_legacy_credentials` tablosuna aktarır.
2. `supabase/functions/sicil-login/index.ts`: İlk girişte sicil ve kullanıcının mevcut parolasını PBKDF2-SHA256 / 210.000 iterasyonla sunucu tarafında doğrular; başarılıysa Supabase Auth hesabını ve `bp_user_links` bağlantısını oluşturur. Sonraki girişlerde normal Supabase Auth doğrulaması yapılır.
3. Kullanıcı arayüzünde giriş yine sicil + şifre olarak kalır; e-posta kullanıcıdan istenmez.

## Uygulama sırası
1. Supabase SQL Editor'de `Bilirkişi_Pro_Sicil_Gecis_Kullanici_Verileri.sql` dosyasını çalıştırın. Bu dosya parola doğrulayıcıları içerir; yalnızca doğru Supabase projesinin yetkili SQL Editor'ünde kullanın, herkese açık paylaşmayın.
2. Supabase Dashboard > Edge Functions bölümünde `sicil-login` adlı function oluşturun ve `supabase/functions/sicil-login/index.ts` içeriğini yayınlayın.
3. Function secrets içinde `SUPABASE_URL`, `SUPABASE_ANON_KEY`, `SUPABASE_SERVICE_ROLE_KEY` tanımlı olmalı. Service-role key asla masaüstü uygulamaya veya istemciye konulmaz.
4. Bir test siciliyle ilk giriş yapın. Başarılı olunca `bp_user_links` tablosunda yalnızca o sicilin bağlantısı oluşur.
5. Test başarılı olmadan tüm kullanıcıların geçişini tamamlanmış saymayın.

## Önemli sınırlar
- Kullanıcıların parolaları düz metin olarak dışarı çıkarılmadı.
- Eski yerel `pilot.db` değiştirilmedi.
- Kullanıcı sicilleri ve rollerinin eşleştirmesi yerel kayıttan alındı.
- Canlı Supabase'e bu dosyalar bu çalışma ortamından yüklenmedi ve Edge Function deploy edilmedi.
- `.invalid` uzantılı sentetik Auth e-posta adresleri yalnızca dahili kimlik içindir; e-posta ile iletişim gönderilmez.
- Uygulama ilk girişte doğru eski parolayı sunucu tarafında doğrular. Yanlış parola Auth hesabı oluşturmaz.
