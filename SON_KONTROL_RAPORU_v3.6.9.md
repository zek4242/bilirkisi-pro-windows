# Son kaynak kontrol raporu — v3.6.9

## Kontrol edilenler
- `VERSION.txt` değeri `3.6.9`.
- Ana ekran başlık sürümü `BuildVersion.Version` üzerinden dinamik atanıyor.
- EXE AssemblyVersion, AssemblyFileVersion ve InformationalVersion alanları `GenerateVersion.ps1` ile üretiliyor.
- Windows kurulum kaydı DisplayVersion alanı `BuildVersion.Version` kullanıyor.
- Kurulum öncesi veritabanı güvenlik kopyası akışı kaynakta mevcut.
- Çevrimdışı yerel oturum ve Supabase bulut giriş/senkron kaynakları pakette mevcut.
- Gerekli XAML dosyaları XML olarak ayrıştırıldı.
- Supabase migration ve `sicil-login` Edge Function dosyaları pakette mevcut.
- Mobil uygulama bu dağıtım kapsamına alınmadı.

## Ortam sınırı
Bu çalışma ortamında Windows/.NET Framework 4.x C# derleyicisi bulunmadığından Windows EXE/kurulum derlemesi ve gerçek Windows kabul testi yapılamadı. Bu nedenle kurulum EXE'si derlenmiş veya Windows'ta test edilmiş olarak sunulmuyor.

## Windows üzerinde tamamlanması gereken son işlem
`DERLE.bat` çalıştırılmalı. Başarılı sonuçta `BilirkisiPro_Kurulum.exe` ve `BilirkisiPro_Kurulum.exe.sha256` oluşur. Ardından `TEST.txt` içindeki Windows kabul testleri yapılmalıdır.
