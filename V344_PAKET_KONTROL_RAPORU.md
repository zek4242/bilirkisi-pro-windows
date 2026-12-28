# v344 Paket Kontrol Raporu

- DERLE.bat ön kontrolündeki tüm dosyalar bulundu.
- APP_SOURCES listesindeki tüm C# kaynakları bulundu.
- Supabase sicil-login Edge Function kaynak dosyası bulundu.
- SQL migration içinde bp_pull_changes RPC bulundu.
- SQL migration içinde client_message_id UUID alanı bulundu.
- SQL migration içinde bp_user_links kullanıcı eşleştirme tablosu bulundu.
- ZIP bütünlüğü ayrıca test edildi.

## Çalıştırılmayan testler
- Windows .NET Framework derlemesi: bu çalışma ortamında csc/msbuild/dotnet yok.
- Supabase migration deploy ve canlı Auth/RLS testi: bu çalışma ortamında proje yönetim yetkisi yok.
- İki cihazlı senkronizasyon testi: canlı test hesapları/cihazları yok.
- Android/iOS derleme ve mağaza paketleri: mobil proje/derleme ortamı bu pakette bulunmuyor.
