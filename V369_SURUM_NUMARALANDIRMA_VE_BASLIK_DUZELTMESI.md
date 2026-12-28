# Bilirkişi PRO v3.6.9 — Sürüm etiketi ve kurulum sürüm bilgisi

- Ana pencere başlığındaki sabit `v2.8.9` etiketi kaldırıldı; ekranda `v3.6.9` gösterilir.
- Tek sürüm kaynağı `VERSION.txt` dosyasıdır.
- `DERLE.bat`, her derlemede VERSION.txt içeriğinden BuildVersion.cs ve AssemblyInfo.cs üretir.
- Uygulama başlığı, EXE AssemblyVersion/FileVersion/InformationalVersion ve Windows kurulum kayıt defteri DisplayVersion aynı sürümü kullanır.
- Sonraki güncellemede yalnızca VERSION.txt yeni x.y.z değerine çekilir; kod ve kurulum etiketi otomatik aynı değeri alır.

## Doğrulama
Kaynak metin kontrolleri ve ZIP bütünlük kontrolü yapılmıştır. Bu çalışma ortamında Windows/.NET Framework derleyicisi bulunmadığından Windows EXE derlemesi çalıştırılmamıştır.
