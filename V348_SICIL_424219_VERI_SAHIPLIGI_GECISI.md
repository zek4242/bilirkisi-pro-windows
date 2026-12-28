# Bilirkişi Pro v348 — 424219 örnek sicil veri sahipliği

## Karar
Kullanıcının açıklamasına göre mevcut örnek veritabanındaki eski dosyalar 424219 örnek siciline aittir.

## Uygulanan kaynak değişiklikleri
- Yerel `cases` tablosuna geriye uyumlu `owner_sicil` alanı eklenir.
- İlk kez 424219 ile giriş yapıldığında eski sahipsiz dosyalar tek seferlik migration ile 424219'a atanır.
- Bu atama başka bir sicil giriş yaptığında çalışmaz.
- Yeni dosyalar giriş yapan sicilin `owner_sicil` değeriyle kaydedilir.
- Ana dosya listesi, Excel dışa aktarımı, süre bildirimleri, dosya arama/düzenleme/silme işlemleri sicil sahipliğiyle sınırlandırılır.
- Pro Yönetici özetindeki dosya ve ödeme sayıları da yalnızca kendi sicilinin kayıtlarını gösterir.
- Bulut senkronizasyon worker'ı yalnızca oturum siciline ait dosyaları dışarı gönderir.
- Bulut RLS politikaları Pro Yönetici rolüne başka kullanıcıların özel dosyalarını okuma ayrıcalığı vermez; değişiklik akışı da yalnızca oturum siciline döner.

## Koruma
Eski dosyalar otomatik olarak başka sicile taşınmaz. Atama yalnızca açıkça belirtilen örnek sicil 424219 için ve tek sefer yapılır. Dosyaların sahibi olmayan hesapla eşitleme, güvenlik kontrolünde durur.

## Kontroller
- Derleme betiği ön kontrol listesinde eksik dosya yok.
- C# derleme kaynak listesinde eksik dosya yok.
- XAML XML parse hatası yok.
- Sicil sahipliği statik kontrolleri başarılı.
- Bu ortamda Windows .NET Framework derlemesi, gerçek WPF açılışı ve canlı Supabase migration/oturum testi yapılamadı; bunlar gerçek Windows ortamında son doğrulamaya tabidir.
