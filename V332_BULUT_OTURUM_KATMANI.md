# Bilirkişi Pro v332 — Bulut oturum katmanı

## Kaynakta tamamlanan
- Sicil + parola ile `sicil-login` Edge Function çağrısı.
- Supabase access/refresh token yanıtlarının ayrıştırılması.
- Refresh token ile oturum yenileme metodu.
- Authenticated REST GET çağrısı.
- Oturumun Windows DPAPI `CurrentUser` ile şifrelenerek saklanması.
- Parola diske yazılmaz; service_role istemciye eklenmez.
- Derleme listesine yeni C# dosyası eklendi.

## Henüz uygulamaya bağlanmayan
Mevcut `Pilot.Login()` hâlâ yerel SQLite hash doğrulaması yapıyor. Canlı bulut hesabı eşleştirmeleri ve Edge Function deploy edilmeden bu girişi zorunlu bulut girişine çevirmek kullanıcıları kilitleyebilir. Bu nedenle güvenli şekilde mevcut giriş akışı değiştirilmedi.

## Canlıya geçiş ön koşulları
- Supabase migration ve Edge Function deploy edilmeli.
- Auth users ile `bp_user_links` sicil eşleştirmeleri yapılmalı.
- Üç rol ve iki farklı sicil için RLS testleri tamamlanmalı.
- Sonraki entegrasyonda istemci oturum yenileme ve sync kuyruğu UI iş parçacığını bloke etmeyecek şekilde bağlanmalı.

## Test sınırı
Bu çalışma ortamında Windows .NET Framework derleyicisi yok; gerçek derleme yapılmadı. Kaynak listesi ve dosya varlığı statik olarak kontrol edildi.
