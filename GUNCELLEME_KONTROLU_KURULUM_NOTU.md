# Bilirkişi PRO v3.6.11 — Sürüm kontrolü yaması

## İçerik
- `App/Settings.xaml`: Ayarlar ekranına yüklü sürüm etiketi ve **Sürümü kontrol et** düğmesi.
- `App/Settings.cs`: Supabase Storage içindeki `app-updates/latest.json` dosyasını HTTPS üzerinden okur, sürümleri karşılaştırır ve yeni sürüm varsa indirme bağlantısını açar.
- `VERSION.txt`: Uygulama sürümü 3.6.11.
- `SUPABASE_GUNCELLEME_BUCKET.sql`: Public `app-updates` bucket oluşturur.
- `app-updates/latest.json.example`: Sunucuya yüklenecek manifest örneği.

## GitHub deposuna uygulama
1. ZIP'i açın.
2. İçindeki `bilirkisi-pro-windows` klasörünün dosyalarını mevcut yerel repository klasörüne kopyalayın; sorulduğunda `App/Settings.xaml` ve `App/Settings.cs` dosyalarının üzerine yazın.
3. `VERSION.txt` dosyasını 3.6.11 yapın (pakette bu sürümle verilir).
4. GitHub Desktop üzerinden commit ve push edin.
5. GitHub Actions derlemesi tamamlanınca EXE artifact'ini indirin.

## Supabase'de bir defalık hazırlık
1. Supabase SQL Editor'de `SUPABASE_GUNCELLEME_BUCKET.sql` dosyasını çalıştırın.
2. Storage > app-updates içine derlenmiş `BilirkisiPro_Kurulum_v3.6.11.exe` dosyasını yükleyin.
3. `latest.json.example` dosyasını `latest.json` adıyla düzenleyin. `sha256` alanına gerçek EXE SHA256 değerini yazın.
4. `latest.json` dosyasını aynı bucket'a yükleyin. Bucket public olmalıdır.

## Önemli güvenlik/veri notu
Bu sürüm kontrol düğmesi yalnızca güncellemeyi kontrol eder ve güvenli HTTPS indirme bağlantısını açar. Uygulamayı otomatik olarak sessizce kurmaz. Mevcut kurulum kodunun güncelleme sırasında yerel veritabanını nasıl ele aldığı ayrıca güvenli güncelleme testiyle doğrulanmadan sessiz/otomatik kurulum etkinleştirilmemelidir.
