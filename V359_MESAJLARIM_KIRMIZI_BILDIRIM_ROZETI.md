# Bilirkişi Pro v359 — Mesajlarım okunmamış mesaj rozeti

## Değişiklik
Sol menüdeki Mesajlarım öğesine kırmızı, yuvarlatılmış okunmamış mesaj sayacı eklendi.

## Davranış
- Yalnızca gelen özel mesajlar (`is_broadcast=0`) sayılır; Duyurular sayacından ayrı tutulur.
- Okunmamış özel mesaj varsa kırmızı rozet görünür.
- 99 üzerindeki sayılar `99+` olarak gösterilir.
- Okunmamış mesaj kalmadığında rozet gizlenir.
- Mevcut ana ekran güncelleme döngüsü üzerinden sayaç arka planda yenilenir.
- Mesajlaşma ekranındaki mevcut `UpdateBell()` çağrıları okuma/güncelleme sonrasında sayacı da yeniler.

## Kontroller
- Main.xaml XML parse başarılı.
- Değiştirilen Pilot.cs ve Messaging.cs için kaynak ayraç kontrolü başarılı.
- Kaynakta özel mesaj filtresi ve rozet görünürlük kontrolü doğrulandı.
- Windows üzerinde gerçek derleme/çalıştırma bu ortamda doğrulanmadı.
