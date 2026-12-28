# Bilirkişi Pro v362 — Mesaj okundu bilgisinde geriye dönüşü engelleme

## Bulunan risk
Uzak cihazdan gelen mesaj yankısı `read_at` alanını boş gönderirse, daha önce yerelde okunmuş mesaj tekrar okunmamış hale gelebiliyordu. Bu da Mesajlarım kırmızı rozetinin yanlış artmasına neden olabilirdi.

## Düzeltme
- Uzak `read_at` boşsa yerel okundu alanına dokunulmaz.
- Uzakta gerçek bir okundu zamanı varsa yalnızca yerel kayıt hâlâ okunmamış durumdaysa uygulanır.
- Yerel okundu bilgisi geriye alınmaz; okundu durumu tek yönlü/monoton ilerler.
- Mesaj gövdesi, gönderen/alıcı bilgisi ve mesaj geçmişi değiştirilmez.

## Testler
- C# kaynak ayraç kontrolü: başarılı.
- WPF XAML XML parse: başarılı.
- SQLite regresyon testi: boş uzak yankı yerel okundu zamanını korudu; gerçek uzak okundu zamanı okunmamış kayda işlendi.
- Windows .NET Framework derlemesi ve iki cihazlı canlı Supabase testi bu ortamda yapılmadı.
