# BİLİRKİŞİ PRO — Tek Seferlik Masaüstü Sonlandırma Paketi

Bu paket yalnızca Windows masaüstü uygulamasıdır. Android/iOS ve mobil bağlantı kapsam dışıdır.

## Bu pakette
- Mevcut WPF/C# masaüstü kaynak projesi
- Windows x64 derleme ve kurulum betikleri
- Supabase masaüstü istemci yapılandırması (mevcut proje URL'si ve publishable key kaynakta varsayılan)
- Merkezi veri katmanı SQL migration dosyaları
- Sicil gizliliği migration dosyası
- Nihai masaüstü kabul kontrol raporu

## Supabase için mevcut yapılandırma
- Proje URL: `https://dghbtucsyygbhyronnzj.supabase.co`
- İstemci anahtarı: publishable key (uygulama istemcisi için tasarlanmıştır)
- Service-role / secret key masaüstü uygulamaya eklenmez.

## Gerçek bulut bağlantısının tamamlanması için zorunlu tek seferlik dış işlemler
Bu işlemler Supabase projesinde yetkili proje sahibi tarafından yapılmalıdır. Bu çalışma ortamından Supabase Dashboard'a yönetici olarak giriş yapılmadığı için uzaktan uygulanmış gibi gösterilemez.

1. Supabase SQL Editor'de sırayla çalıştırın:
   - `supabase/migrations/202612280001_bilirkisi_pro_core.sql`
   - `supabase/migrations/202612280002_bilirkisi_pro_sicil_gizliligi.sql`
   - `SUPABASE_V329_SICIL_KIMLIK_MIGRASYONU.sql` (uygulamanın kullandığı ek bağlantı tablosu gerekiyorsa mevcut proje şemasına göre)
2. Supabase Authentication > Users bölümünde her gerçek sicil sahibi için kullanıcı oluşturun. Her kullanıcıya ait e-posta ve parola, kurumun belirlediği güvenli yöntemle tanımlanmalıdır.
3. Auth kullanıcı UUID'lerini `public.bp_user_links` tablosundaki doğru sicil ile yetkili yönetici olarak eşleştirin. Rol değerleri `user`, `admin`, `proadmin` olmalıdır. Bir sicil birden fazla Auth hesabına bağlanmamalıdır.
4. SQL Editor'de şu doğrulamaları çalıştırın:
   - `select sicil, role, active from public.bp_user_links order by sicil;`
   - `select count(*) from public.bp_cases;`
   - `select count(*) from public.bp_messages;`
5. Yerel bilgisayarda `DERLE.bat` çalıştırın. Başarılı derlemede kurulum EXE'si ve SHA-256 dosyası oluşur.
6. Önce yedek alın; sonra iki ayrı Windows bilgisayarında iki farklı sicille giriş yaparak mesaj, dosya, ödeme ve yeniden bağlantı eşitlemesini test edin.

## Veri güvenliği
- Eski yerel dosyaların sahibi otomatik tahmin edilmez.
- `owner_sicil` boş olan dosyalar buluta yüklenmez.
- Sicil sahipliği doğrulanmadan güvenlik kapısı kaldırılmaz.
- Mevcut pilot.db ve yedekler silinmez.
- Publishable key gizli anahtar değildir; RLS ve Auth politikaları gerçek güvenlik sınırıdır.

## Doğrulama sınırı
Kaynakta statik XAML ve kod kontrolleri yapılmıştır. Bu ortamda Windows .NET Framework derleyicisi yoktur; dolayısıyla Windows EXE derlemesi, WPF açılışı ve canlı Supabase oturumu burada doğrulanamamıştır. Bu nedenle pakete "derlenmiş ve canlı sistemde test edilmiş final EXE" dahil olduğu iddia edilmez.
