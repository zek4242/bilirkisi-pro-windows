# Bilirkişi Pro v356 — sync_outbox isim çakışması düzeltmesi

## Kullanıcının son hata mesajı
`there is already another table or index with this name: sync_outbox`

## Kök neden
Önceki sürümler yalnızca `CREATE TABLE IF NOT EXISTS sync_outbox` çalıştırıyordu. Ancak SQLite aynı şema ad alanında tablo ve indeks adlarını paylaşır. Veritabanında eski/yanlış bir indeks veya görünüm `sync_outbox` adını kullanıyorsa tablo oluşturma başarısız olur. Önceki düzeltmeler bu çakışan nesne türünü incelemiyordu.

## v356 düzeltmesi
- `SetupDB.Open()` artık merkezi `EnsureOutboxSchema()` onarımını açılışta çağırır.
- Önce `sqlite_master` üzerinden `sync_outbox` adındaki nesnenin türü kontrol edilir.
- Aynı adı kullanan eski indeks varsa yalnızca o indeks; görünüm varsa yalnızca o görünüm kaldırılır.
- Gerçek `sync_outbox` tablosu varsa korunur ve içindeki kuyruk kayıtları silinmez.
- Ardından kuyruk tablosu ve bekleyen işler indeksi güvenli biçimde oluşturulur.
- Bulut senkronizasyon şeması da aynı merkezi onarım yolunu kullanır.

## Gerçekleştirilen test
SQLite üzerinde hata senaryosu birebir kuruldu: `sync_outbox` adlı indeks, `cases` tablosuna bağlı tetikleyici ve eksik kuyruk tablosu. Onarım sonrası indeks kaldırıldı, kuyruk tablosu oluşturuldu, `cases` içine örnek kayıt eklendi ve tetikleyici kuyruk kaydını başarıyla yazdı. `PRAGMA integrity_check` sonucu `ok`.

## Ek kontroller
- C# kaynak ayraç/dize/yorum taraması başarılı.
- XAML XML parse başarılı.
- DERLE.bat dosya ve kaynak listelerinde eksik yok.
- ZIP bütünlüğü doğrulandı.

## Açık doğrulama
Windows .NET Framework derlemesi ve gerçek kullanıcı veritabanında açılış testi henüz yapılmadı. Mevcut kullanıcı veritabanındaki çakışan nesne türü `index` veya `view` ise yeni onarım bunu hedef alır. Gerçek `sync_outbox` tablosu ve kayıtları korunur.
