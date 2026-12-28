# Bilirkişi Pro v346 — Masaüstü derleme ve veri güvenliği kontrolü

## Yapılan masaüstü düzenlemeleri
- SQLite paylaşılan bağlantısının `Q`, `Open`, `Close`, yedek alma, geri yükleme ve eski yedek okuma işlemleri tek bir kilit altında seri hale getirildi.
- Uygulama kapanırken arka plan zamanlayıcısı durduruluyor ve devam eden timer callback'i bitmeden SQLite bağlantısı kapatılmıyor.
- Windows derleme betiği geçici staging klasörüne derleme yapacak şekilde düzenlendi.
- Kurulum EXE'si ancak uygulama derlemesi, payload paketlemesi ve SHA-256 üretimi başarılı olduktan sonra yayımlanıyor.
- Derleme başarısız olursa önceki `BilirkisiPro_Kurulum.exe` dosyası silinmiyor.
- `Pack.cs` artık kaynak klasörünü ve çıktı ZIP yolunu argüman olarak alıyor; staging EXE'sini payload içine ekliyor.

## Statik kontroller
- preflight files missing: []
- compile sources missing: []
- xaml parse errors: []
- build is staged: True
- existing release is not deleted on failure: True
- new app exe is compiled to staging: True
- pack reads staged app: True
- pack includes app exe: True
- timer waits for callback: True
- database handle operations serialized: True
- cleanup stops sync before db close: True

## Çalıştırılmayan doğrulamalar
- Bu çalışma ortamında `csc`, `msbuild`, `dotnet`, `mono` veya `mcs` bulunmadığından gerçek Windows/.NET Framework derlemesi yapılamadı.
- Windows üzerinde kurulum, açılış, yükseltme, yedekleme ve iki cihazlı senkronizasyon testi yapılmadı.
- Canlı Supabase migration ve RLS doğrulaması yapılmadı.

## Windows'ta sonraki adım
Kaynak klasörünü Windows makinesine çıkarın ve `DERLE.bat` dosyasını çalıştırın. Hata olursa `DERLEME.log` dosyasını paylaşın; önceki kurulum EXE'si başarısız derlemede korunur.
