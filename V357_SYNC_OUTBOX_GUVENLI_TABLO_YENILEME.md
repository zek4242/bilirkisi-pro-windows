# Bilirkişi Pro v357 — sync_outbox çakışma hatasının kök neden düzeltmesi

## Kullanıcının gerçek veritabanı incelemesi
Kullanıcı ekran görüntülerinde `sync_outbox` tablosunun zaten var olduğu ve beklenen yedi sütunu içerdiği doğrulandı. `PRAGMA index_list('sync_outbox')` sonucu `ix_sync_outbox_pending` ve `sqlite_autoindex_sync_outbox_1` (unique, origin=u) gösterdi.

## Kaynakta bulunan gerçek riskli işlem
`BilirkisiLocalOutbox.Ensure()` benzersiz indeks gördüğünde tabloyu yeniden kuruyordu. Önceki yöntem `sync_outbox_v2` oluşturup verileri kopyalıyor, `sync_outbox` tablosunu siliyor ve ardından `ALTER TABLE sync_outbox_v2 RENAME TO sync_outbox` çalıştırıyordu. Kullanıcının gördüğü "there is already another table or index with this name: sync_outbox" hatası bu yeniden adlandırma yoluyla uyumludur.

## v357 düzeltmesi
- `ALTER TABLE ... RENAME TO sync_outbox` adımı tamamen kaldırıldı.
- Mevcut kuyruk kayıtları geçici bir SQLite TEMP tablosuna kopyalanıyor.
- Eski tablo kaldırılıyor ve yeni, benzersiz kısıt içermeyen tablo doğrudan `sync_outbox` adıyla oluşturuluyor.
- Kayıtlar aynı ID'lerle geri yükleniyor.
- TEMP yedek tablo kaldırılıyor.
- İşlem `BEGIN IMMEDIATE` / `COMMIT` ile atomik; hata halinde mevcut kod `ROLLBACK` yapıyor.
- Mevcut dosya tetikleyicileri korunuyor ve yeni tabloya yazmaya devam ediyor.

## SQLite yeniden üretim testi
Gerçek ekranda görülen unique autoindex koşulunu ve `cases` INSERT tetikleyicisini içeren bir test veritabanı oluşturuldu. Geçici tablo yöntemiyle yenileme yapıldı:
- Eski kuyruk satırı aynı ID ve içerikle korundu.
- Yeni `cases` kaydı tetikleyici üzerinden yeni kuyruğa eklendi.
- `PRAGMA integrity_check` sonucu `ok`.

## Kaynak kontrolleri
- C# kaynaklarında yorum/dize dışı ayraç taraması başarılı.
- WPF XAML XML parse başarılı.
- DERLE.bat kaynak dosyaları mevcut.
- ZIP bütünlüğü doğrulandı.

## Açık kalan
Bu ortamda Windows .NET Framework/WPF derleyicisi bulunmadığından gerçek Windows derlemesi ve kullanıcının bilgisayarındaki gerçek DB ile açılış testi yapılmadı. Bu paket kaynak düzeyinde düzeltmedir; Windows'ta DERLE.bat sonucu ayrıca doğrulanmalıdır.
