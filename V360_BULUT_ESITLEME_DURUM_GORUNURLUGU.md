# Bilirkişi Pro v360 — Bulut eşitleme durumunun görünür kılınması

## Değişiklik
Arka plan senkronizasyonunun mevcut durum özeti zenginleştirildi. Ana ekrandaki Hoş geldiniz alanının araç ipucunda zaten gösterilen durum/özet artık:
- Son senkronizasyon kontrol zamanı
- Gönderilen ve alınan kayıt sayısı
- Outbox'ta bekleyen kayıt sayısı
- Yeniden deneme/hata almış kuyruk kaydı sayısı
- Başarısız ve desteklenmeyen işlem sayıları

## Güvenlik
- Sahipliği belirlenmemiş dosyaları otomatik olarak bir sicile atama davranışı eklenmedi.
- Sahiplik şeması/ataması doğrulanmadığında bulut aktarımını durduran mevcut güvenlik kapısı korundu.
- Yerel kayıtlar veya kuyruk kayıtları silinmedi.

## Kontroller
- Tüm C# dosyalarında yorum/dize dışı ayraç taraması başarılı.
- Tüm WPF XAML dosyaları XML olarak parse edildi.
- Gerçek Supabase bağlantısı ve Windows derlemesi bu ortamda doğrulanmadı.
