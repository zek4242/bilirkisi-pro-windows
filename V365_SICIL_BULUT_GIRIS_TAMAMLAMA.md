# Bilirkişi PRO v365 — Sicil/bulut giriş entegrasyonu

## Bu sürümde

- WPF giriş ekranı önce `sicil-login` Edge Function üzerinden merkezi sicil/parola doğrulaması yapar.
- Başarılı bulut girişinden sonra `bp_user_links` profili JWT/RLS ile okunur; rolün tek yetkili kaynağı bulut profilidir.
- İlk kez bu bilgisayardan giriş yapan, fakat bulut hesabı önceden tanımlanmış kullanıcı için yerel çevrimdışı kullanıcı kaydı oluşturulur.
- Bulutta parola değişmişse başarılı bulut girişi yerel çevrimdışı parola özetini günceller.
- Bulut doğrulaması 401/403 ile reddedilirse eski yerel parola ile bu ret atlanamaz.
- Ağ/servis erişilemezse yalnızca bu bilgisayarda daha önce hesabı bulunan kullanıcı yerel modda çalışabilir.
- Oturum belirteçleri mevcut DPAPI CurrentUser korumalı dosyada saklanır; parola diske yazılmaz.
- Eski SQLite dosyaları, dosyalar, mesajlar ve yedekler silinmez veya yeniden oluşturulmaz.

## Supabase tarafı

`SUPABASE_SICIL_GIRIS_YETKILERI_v365.sql` dosyası SQL Editor'de bir kez çalıştırılmalıdır. Kullanıcı kayıtları değiştirilmez. `bp_user_links` için authenticated rolüne yalnızca kendi satırını okuma izni verilir; INSERT/UPDATE/DELETE yetkileri istemciden kaldırılır.

Edge Function `sicil-login` mevcut dağıtımda HTTP 200 döndürmeli ve `access_token`, `refresh_token`, `user.id`, `user.sicil` alanlarını vermelidir. Function secrets içinde Supabase'in sistem secret'ları (özellikle `SUPABASE_URL`, `SUPABASE_ANON_KEY`, `SUPABASE_SERVICE_ROLE_KEY`) bulunmalıdır; service role anahtarı masaüstü uygulamasına eklenmemelidir.

## Windows derleme

Windows üzerinde .NET Framework 4.x C# derleyicisi ile proje klasöründe `DERLE.bat` çalıştırılır. Derleme tamamlanırsa `BilirkisiPro_Kurulum.exe` üretilir. Bu çalışma ortamı Windows/.NET Framework derleyicisi içermediğinden burada EXE derlemesi yapılmamıştır.

## Kabul testleri

1. Pro Yönetici siciliyle bulut girişi ve profil rolünün `proadmin` geldiğini doğrula.
2. Bulutta kayıtlı, bu bilgisayarda yerel hesabı olmayan bir sicille ilk giriş yap; yerel kullanıcı otomatik oluşturulmalı.
3. Hatalı parola ile giriş yap; HTTP 401/403 durumunda yerel oturuma düşmemeli.
4. İnternet kapalıyken yalnızca daha önce bu bilgisayarda giriş yapmış hesapla yerel modda açılmalı.
5. Farklı sicil ile giriş yapıldığında önceki sicilin token'ı kullanılmamalı.
6. `SYNC_BLOCKED_OWNER_SCHEMA` veya `SYNC_BLOCKED_UNASSIGNED_CASES` görülürse veri sahipliği doğrulanmadan eşitleme açılmamalı.
7. İki bilgisayarda farklı sicillerle giriş yaparak dosya sahipliği ve mesaj ayrımı doğrulanmalı.

## Güvenlik notu

Supabase `service_role` anahtarını, kullanıcı parolalarını veya access/refresh token değerlerini sohbet, kaynak kod veya istemci dağıtımına koymayın.
