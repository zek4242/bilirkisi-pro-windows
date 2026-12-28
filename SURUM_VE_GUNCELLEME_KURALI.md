# Bilirkişi PRO — Sürüm ve güncelleme kuralı

## Sabit kural
- Sürümün tek kaynağı kök dizindeki `VERSION.txt` dosyasıdır.
- Format: `MAJOR.MINOR.PATCH` (ör. `3.6.9`).
- Ana pencere etiketi `Pilot.cs` içinden `BuildVersion.Version` ile çalışma anında atanır.
- `GenerateVersion.ps1`, her derlemeden önce `App/BuildVersion.cs` ve `App/AssemblyInfo.cs` dosyalarını VERSION.txt üzerinden yeniden üretir.
- Kurulumun Windows "Yüklü uygulamalar" sürümü de aynı `BuildVersion.Version` değerini kullanır.
- Bir sonraki güncellemede yalnızca `VERSION.txt` değiştirilir; kaynak kodda sürüm numarası aranıp elle değiştirilmez.

## Sürüm artırma örnekleri
- Hata düzeltmesi: `3.6.9` → `3.6.10`
- Yeni özellik: `3.6.9` → `3.7.0`
- Büyük sürüm: `3.9.9` → `4.0.0`

## Masaüstü kapsamı
Bu dağıtım Windows masaüstü uygulamasıdır. Mobil uygulama veya mobil paket bu sürümün kapsamına dahil değildir.

## Dağıtım
1. Windows x64 bilgisayarda bu klasörde `DERLE.bat` çalıştırılır.
2. Derleme başarılı olursa `BilirkisiPro_Kurulum.exe` ve `.sha256` dosyası oluşur.
3. `TEST.txt` içindeki kabul testleri yapılır.
4. Gerçek kullanıcı verileri ve veritabanları yedeklenmeden güncelleme yapılmaz.
