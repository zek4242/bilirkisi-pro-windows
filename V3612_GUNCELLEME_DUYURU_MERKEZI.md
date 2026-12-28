# v3.6.12 – Güncelleme Duyuru Merkezi

## Yönetim paneli
Pro Yönetici > Yönetim Paneli > Güncelleme Duyuruları alanı, duyuru başlığı ve metni alır.
Tüm üyelere gönderim mevcut `messages` / `is_broadcast` mekanizmasını kullanır; tek sicile özel mesaj seçeneği korunur.

## Kullanıcı deneyimi
Başarılı girişten sonra okunmamış yönetici duyurusu varsa açılır pencere gösterilir. Kullanıcı “Okudum, Kapat” dediğinde ilgili duyuru `read_at` alanıyla okundu işaretlenir. Duyurular mevcut Mesajlarım > Duyurular geçmişinde de kalır; mevcut 7 günlük duyuru saklama kuralı korunur.

## Eşitleme
Duyurular mevcut mesaj senkronizasyon kuyruğundan geçer. Bulut oturumunda girişten sonra eşitlemeye kısa süre tanınır; çevrimdışı oturumda yalnızca yerel bekleyen duyuru varsa gösterilir.

## Test durumu
Kaynak değişiklikleri uygulandı. Bu çalışma ortamında Windows .NET Framework WPF derleyicisi bulunmadığından EXE derlemesi ve çok kullanıcılı Supabase uçtan uca testi yapılmadı. GitHub Actions Windows derlemesiyle doğrulanmalıdır.
