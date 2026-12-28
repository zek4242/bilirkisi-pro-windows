# Bilirkişi Pro — Nihai Masaüstü Kabul Durumu

## Kapsam
Yalnızca Windows masaüstü uygulaması. Android/iOS/mobil bağlantı bu teslim kapsamının dışındadır.

## Kaynak ve statik kontroller
- [x] SQLite backup uses native backup API
- [x] Backup restore runs integrity check
- [x] Per-sicil case ownership enforced in local queries
- [x] Cloud sync refuses unowned local cases
- [x] Cloud sync validates authenticated sicil
- [x] Message unread badge present
- [x] Message read-state monotonic guard present
- [x] Mobile build excluded from Windows build script

## XAML dosyaları
- Backup.xaml: PASS
- Delivery.xaml: PASS
- Main.xaml: PASS
- Notifications.xaml: PASS
- Panels.xaml: PASS
- Settings.xaml: PASS

## Gerçek ortamda henüz doğrulanamayanlar
- Bu çalışma ortamında Windows C# derleyicisi (`csc`, `msbuild`, `dotnet`, `mcs`) bulunmadığından Windows EXE derlemesi ve WPF başlatma testi yapılamadı.
- Supabase gerçek proje URL/anahtar ayarları, Auth kullanıcı-sicil bağlantıları, RLS politikaları ve iki ayrı Windows bilgisayardaki gerçek eşitleme oturumu bu ortamdan doğrulanamadı.
- Gerçek kullanıcı verisi üzerinde geri yükleme/çoklu pencere/çoklu sicil kabul testi yapılmadı.

## Kritik güvenlik notları
- Yerel dosya sahipliği doğrulanmadan bulut senkronizasyonu bilinçli olarak durdurulur.
- Eski dosyaların sahipliği tahmin edilerek farklı sicile aktarılmaz.
- Mevcut yerel kayıtları silen veya otomatik olarak başka sicile atayan bir işlem yapılmamalıdır.

## Sonuç
Kaynak seviyesinde kontroller temizdir; ancak Windows derlemesi ve gerçek Supabase/çoklu kullanıcı kabul testleri tamamlanmadan bu sürüm "nihai ve tamamen test edildi" olarak ilan edilemez. Son kabul için uygulamanın Windows bilgisayarda derlenmesi ve iki ayrı sicil/cihaz ile test edilmesi gerekir.
