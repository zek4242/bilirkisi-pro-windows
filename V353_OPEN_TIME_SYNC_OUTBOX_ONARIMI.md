# Bilirkişi Pro v353 — Açılışta senkronizasyon kuyruğu onarımı

## Tekrarlanan hatanın kök nedeni
Önceki v352 düzeltmesi `EnsureQueueTable()` çağrısını uygulama akışında daha sonraki bir noktada yapıyordu. Ancak bazı eski veritabanlarında `cases` tablosuna bağlı `bp_outbox_cases_insert` tetikleyicisi zaten mevcut, `sync_outbox` tablosu ise eksik olabiliyor. Bu durumda herhangi bir dosya ekleme işlemi tetikleyiciyi çalıştırdığında SQLite `main.sync_outbox` bulunamadığı için hata veriyordu.

## v353 düzeltmesi
- `SetupDB.Open()` artık veritabanı açılır açılmaz, uygulama şeması veya kullanıcı işlemleri başlamadan önce `sync_outbox` tablosunu oluşturur.
- Kuyruk bekleme indeksi de aynı aşamada oluşturulur.
- İşlem idempotenttir: var olan tabloyu ve kuyruk kayıtlarını silmez/değiştirmez.
- Hata olursa veritabanı bağlantısı kapatılır; yarım açık bağlantı bırakılmaz.
- `RestoreLive()` sonrasında da eski yedek `sync_outbox` olmadan yüklenmişse kuyruk tablosu yeniden kurulur.

## Bu ortamda doğrulanan test
- `cases` tablosu ve `bp_outbox_cases_insert` tetikleyicisi oluşturuldu.
- `sync_outbox` tablosu özellikle eksik bırakıldı.
- v353 açılış onarımı uygulandı.
- `cases` içine kayıt eklendi; tetikleyici `sync_outbox` içine beklenen `case/upsert` satırını yazdı.
- SQLite `PRAGMA integrity_check`: `ok`.
- DERLE.bat ön kontrol dosyaları ve C# kaynak listesi eksiksiz.
- XAML XML kontrolleri başarılı.
- C# kaynaklarında ayraç/dize/yorum statik taraması başarılı.
- ZIP bütünlüğü doğrulandı.

## Henüz doğrulanmayan
Bu ortam Windows/.NET Framework WPF derleyicisi çalıştırmadığından gerçek Windows EXE derlemesi ve GUI açılış testi yapılmış değildir. Kullanıcının Windows bilgisayarındaki yeni DERLEME.log sonucu son doğrulama olacaktır.
