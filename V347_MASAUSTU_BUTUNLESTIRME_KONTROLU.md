# Bilirkişi Pro v347 — Masaüstü bütünleştirme ve son ön kontrol

## Bu turda yapılan düzeltme
- Yerel senkronizasyon kuyruğunda eski sürümlerde kullanılan `UNIQUE(entity,local_id,operation,created_at)` kısıtı kaldırılacak şekilde otomatik SQLite şema yükseltmesi eklendi.
- Eski kuyruk satırları yeni tabloya ID'leri ve hata/deneme bilgileri korunarak taşınır.
- Böylece aynı dosya/ödeme/mesaj üzerinde aynı saniye içinde yapılan iki değişikliğin SQLite trigger'ını UNIQUE hatasıyla düşürmesi önlenir.
- Windows üzerinde kaynak dosya, .NET derleyici ve XAML ön kontrolünü raporlayan `TEST_MASAUSTU_ONKONTROL.ps1` eklendi.

## Otomatik kontroller (bu ortamda)
- DERLE.bat preflight listesi: eksik dosya yok.
- APP_SOURCES: eksik kaynak yok.
- App içindeki XAML dosyaları XML olarak parse edildi.
- Supabase SQL migration ve Edge Function kaynak dosyaları mevcut.
- Paket ZIP bütünlüğü kontrol edildi.

## Henüz çalıştırılamayan gerçek testler
- Windows C# derlemesi ve WPF uygulamasını açma: bu ortamda Windows/.NET Framework derleyicisi yok.
- Kurulum/yükseltme/Uninstall: Windows ortamı gerekli.
- Canlı Supabase migration, Auth ve RLS: proje yönetim erişimi gerekli.
- İki Windows cihazında uçtan uca eşitleme: gerçek cihaz ve test hesapları gerekli.

## Windows son doğrulama
1. Paketi Windows bilgisayara çıkarın.
2. `TEST_MASAUSTU_ONKONTROL.ps1` dosyasını PowerShell'de çalıştırın.
3. Ardından `DERLE.bat` çalıştırın.
4. `DERLEME.log` ve test raporunu paylaşın. Bu tek toplu doğrulama turunda çıkan derleme hataları giderilecektir.
