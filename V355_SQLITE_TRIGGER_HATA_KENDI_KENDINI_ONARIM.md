# Bilirkişi Pro v355 — SQLite trigger hatası için işlem-anı kurtarma

## Önceki onarımların neden yeterli olmadığı
Yalnızca uygulama açılışında `sync_outbox` tablosunu oluşturmak, eski/yedekten açılmış veritabanında tetikleyici derlenirken veya işlem sırasında aynı eksik tablo hatası görülmesini kesin olarak yakalamıyordu.

## Bu sürümde değişiklik
`SetupDB.Q()` artık SQLite sorgusunu hazırlarken veya çalıştırırken tam olarak `no such table: main.sync_outbox` hatasını yakalar. Aynı veritabanı bağlantısında kuyruğu `CREATE TABLE IF NOT EXISTS` ile onarır ve orijinal sorguyu bir kez daha çalıştırır. Başka SQLite hataları maskelenmez; tekrar deneme yalnızca bu belirli hata için ve bir kez yapılır.

Bu yaklaşım:
- Başlangıçta tablo oluşturma kontrolüne ek bir son güvenlik katmanıdır.
- Eski tetikleyiciyi silmez veya iş mantığını değiştirmez.
- Mevcut kuyruk kayıtlarını korur.
- Başarısız bir işlemde kayıtları veya veritabanını sıfırlamaz.

## Kontroller
- C# kaynaklarında yorum/dize dışı ayraç kontrolü başarılı.
- WPF XAML XML parse kontrolü başarılı.
- DERLE.bat zorunlu dosya ve kaynak listesinde eksik dosya yok.
- Windows .NET Framework derleyicisi bu ortamda bulunmadığından gerçek Windows derlemesi ve uygulama açılışı doğrulanmadı.

## Windows'ta doğru doğrulama
1. v355 ZIP'i tamamen yeni bir klasöre çıkarın.
2. O klasördeki `DERLE.bat` dosyasını çalıştırın.
3. Konsolda `BASARILI: BilirkisiPro_Kurulum.exe olusturuldu.` satırını ve `DERLEME.log` içinde `BUILD_RESULT=SUCCESS` değerini görün.
4. Aynı klasörde oluşturulan `BilirkisiPro_Kurulum.exe` dosyasını çalıştırıp kurulumu tamamlayın.
5. Kurulumdan sonra uygulamayı Başlat menüsündeki yeni Bilirkişi Pro kısayolundan açın. Eski masaüstü kısayolunu veya eski kurulum EXE'sini açmayın.

Derleme başarısız olursa mevcut dağıtım EXE'si korunur; bu nedenle eski programın açılması yeni kaynakların kurulduğu anlamına gelmez.
