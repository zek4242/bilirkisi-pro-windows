# Bilirkişi Pro — v331 merkezi eşitleme altyapısı

## Bu geliştirmede kaynak koda eklenenler
- Pro Yönetici için merkezi dosya görünürlüğü.
- Dosya, ödeme ve mesaj değişikliklerini otomatik kaydeden PostgreSQL trigger'ları.
- Mesaj değişikliklerinin hem gönderen hem alıcı sicilinin eşitleme akışına yazılması.
- Trigger fonksiyonları `SECURITY DEFINER` ve sabit `search_path=public` ile tanımlandı.
- Migration tekrar çalıştırılabilir olacak şekilde trigger'larda `drop/create` kullanır.

## Bu henüz ne değildir?
Bu migration tek başına masaüstü veya mobil uygulamada senkronizasyonu başlatmaz. WPF istemcisi henüz:
- Supabase Edge Function `sicil-login` çağırıp token almıyor,
- Token yenilemeyi ve güvenli oturum saklamayı yapmıyor,
- `bp_sync_changes` cursor'ını okuyup SQLite ile birleştirmiyor,
- Yerel değişiklikleri çevrimiçi kuyruğa alıp tekrar göndermiyor.

Bu nedenle canlı senkronizasyon tamamlandı diye sunulamaz.

## Canlıya alma sırası
1. Supabase SQL Editor'de migration dosyasının tamamını çalıştırın.
2. Auth kullanıcılarını ve `bp_user_links` eşleşmelerini yetkili kanaldan oluşturun.
3. `sicil-login` Edge Function'ı deploy edin ve yalnızca sunucu secret'larını tanımlayın.
4. RLS testlerini üç ayrı rol ve iki ayrı sicille çalıştırın.
5. Masaüstü ve mobil istemci token/sync protokolünü tamamlayıp test edin.

## Veri güvenliği
- `service_role` anahtarı masaüstü veya mobil istemciye eklenmez.
- Publishable key gizli anahtar değildir; erişim kontrolünü RLS yapar.
- Mevcut SQLite dosyası veya eski Supabase tabloları bu migration ile silinmez.
