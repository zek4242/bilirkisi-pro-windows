# Bilirkişi Pro v349 — Sicil izolasyonu ve yedek görüntüleme kontrolü

## Ek düzeltmeler
- Yedek veritabanı açma ekranı da doğrulanan sicile göre dosya filtreler.
- Yedek dosyasında `owner_sicil` alanı yoksa geriye uyumlu alan eklenir.
- Yedek dosyasında sahipsiz eski kayıtlar yalnızca açıkça belirlenen 424219 örnek hesabı ile görüntülendiğinde bu sicile atanır; diğer hesaplar kayıtları sahiplenmez.
- Gelen bulut dosya kaydı sorgusu aktif sicil filtresiyle yapılır.
- Gelen silme işlemi yalnızca aktif sicilin yerel dosyasını etkiler.
- Buluttan gelen yerel kayıt numarası başka sicile aitse üzerine yazmak yerine işlem güvenli biçimde hata verir.
- Pro Yönetici özet açıklaması Bilirkişi Pro adına güncellendi.
- Supabase için ayrı, tekrar uygulanabilir sicil gizliliği migration dosyası eklendi.

## Otomatik kontroller
- Örnek SQLite senaryosu: başka sicil eski kayıtları göremez; 424219 girişinde iki örnek kayıt 424219'a atanır; farklı sicil yine sıfır kayıt görür.
- SQLite `PRAGMA integrity_check`: `ok`.
- Kaynak dosya ve XAML statik kontrolleri önceki sürümde başarılıydı; bu turdaki değişiklikler de dosya bazında kontrol edildi.
- ZIP bütünlüğü ayrıca doğrulandı.

## Henüz yapılamayanlar
Bu çalışma ortamı Linux ve Windows masaüstü derleme araçları (.NET Framework MSBuild / WPF compiler) kurulu değil. Bu nedenle gerçek Windows EXE derlemesi, WPF açılışı ve canlı Supabase migration testi yapılmış değildir. Bunları başarılı diye göstermiyorum.
