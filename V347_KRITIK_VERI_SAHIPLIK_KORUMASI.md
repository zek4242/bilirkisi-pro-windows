# Bilirkişi Pro v347 — Kritik veri sahipliği koruması

## Tespit
Masaüstü SQLite veritabanında `cases` tablosu mevcut kaynakta sicil sahipliği alanı taşımıyor. Kurulum klasöründeki tek `pilot.db` birden fazla yerel kullanıcı hesabı tarafından kullanılıyor. Mevcut bulut worker'ı dosya sahibini aktif oturum sicilinden türetirse bir kullanıcının dosyaları başka bir sicil adına buluta aktarılabilir.

## Bu sürümde alınan güvenlik önlemi
- Arka plan eşitlemesi, `cases.owner_sicil` alanı yoksa durdurulur.
- Bu alan varsa ama sahibi atanmamış eski kayıtlar bulunuyorsa eşitleme durdurulur.
- Kullanıcıya durum/özet alanında neden durduğu bildirilir.
- Eski dosyalar otomatik olarak mevcut kullanıcıya atanmaz; veri sahipliği tahmin edilmez.

## Sonraki zorunlu veri kararı
Eski yerel dosyaların hangi sicile ait olduğunun güvenilir kaynağı belirlenmelidir. Bu belirlenmeden güvenli bir otomatik bulut geçişi yapılamaz. Doğru yaklaşım: owner_sicil alanını eklemek, yeni dosyalarda oturum sicilini yazmak, bütün liste/arama/ödeme/süre/rapor sorgularını sahipliğe göre filtrelemek ve eski kayıtları doğrulanmış sicillere eşlemek.

## Test durumu
Kaynak statik kontrolü ve ZIP bütünlüğü yapılmıştır. Windows derlemesi ve canlı bulut testi yapılmamıştır.
