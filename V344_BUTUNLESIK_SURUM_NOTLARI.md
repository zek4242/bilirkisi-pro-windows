# Bilirkişi Pro v344 — Bütünleşik kaynak paketi ve veri güvenliği düzeltmeleri

## v344'te düzeltilen kritik davranış
- Giden senkronizasyonda yerel kayıt bulunamadığında outbox satırı artık başarılı sayılıp silinmez.
- Henüz desteklenmeyen ödeme silme ve mesaj silme işlemleri hata olarak kuyrukta tutulur; sessiz veri kaybı engellenir.
- Alıcı hesabın mesaj değişikliği yalnızca `read_at` alanını günceller; mesaj gövdesini/konusunu upsert ile ezmez.
- Gönderen mesaj upsert'inde `read_at` alanı gönderilmez; okundu bilgisinin sahibi alıcıdır.

## Pakette birleştirilen kaynak
Bu paket, mevcut çalışma alanındaki v327_2 kaynak ağacını ve devamında eklenen v332-v343 değişikliklerini içerir:
- Supabase istemci ayarları ve sicil oturum katmanı
- DPAPI ile korunan oturum
- merkezi rol sorgusu
- SQLite outbox ve değişiklik tetikleyicileri
- PostgREST senkronizasyon API'si
- dosya/ödeme/mesaj worker'ı
- cursor tabanlı pull RPC migration'ı
- 45 saniyelik arka plan eşitleme
- eşitleme durumu ve kapanış temizliği

## Canlıya alma sırası
1. Supabase SQL migration dosyasını Dashboard > SQL Editor üzerinden tek seferde uygulayın.
2. `bp_user_links` tablosuna her Auth kullanıcısı için doğru `user_id`, sicil, rol ve active kaydı ekleyin.
3. `sicil-login` Edge Function'ı sunucu tarafında gerekli secret'larla deploy edin.
4. İlk testte üretim verisi yerine iki test sicili ve test dosyaları kullanın.
5. Standart üye, yönetici ve Pro Yönetici için RLS senaryolarını ayrı ayrı test edin.
6. İki Windows cihazında dosya/ödeme/mesaj gönder-al, okundu bilgisi, internet kesintisi ve tekrar bağlanma testlerini tamamlayın.
7. Windows derleme makinesinde `DERLE.bat` çalıştırıp `DERLEME.log` dosyasını kontrol edin.

## Açıkça tamamlanmamış işler
- Bu ortamda Windows .NET Framework derleyicisi yok; EXE derlenmedi.
- Supabase projesine migration deploy edilmedi; canlı API/RLS testi yapılmadı.
- `sicil-login` Edge Function kaynak/deploy durumu bu pakette doğrulanmadı.
- Çakışma çözümü henüz alan bazlı değil; eşzamanlı değişikliklerde otomatik merge güvenli kabul edilmemeli.
- Ödeme silme ve mesaj silme merkezi tombstone protokolü uygulanana kadar kuyrukta tutulur.
- Android/iOS istemcileri ve mağaza yayınları bu kaynak paketinde yer almaz.
- Arka plan senkronizasyonu kaynağa bağlanmıştır; gerçek ortamda çalıştığı kanıtlanmış değildir.

## Güvenlik
- Publishable key istemcide bulunabilir; service_role anahtarı istemciye konulmamalıdır.
- Parola veya service_role anahtarı kaynak pakete yazılmamalıdır.
- Üretim öncesi RLS testleri zorunludur.
