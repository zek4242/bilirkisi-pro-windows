# BİLİRKİŞİ PRO — Teknik Mimari Kararları ve Geçiş Planı

## Ürün hedefi
Mevcut WPF masaüstü uygulaması korunarak merkezi bulut veri katmanı, çevrimdışı çalışma ve ileride Android/iOS istemcileri eklenir. Masaüstü ve mobil aynı kimlik, yetki ve API sözleşmelerini kullanır.

## Güvenlik kararları
- İstemciye yalnızca Supabase publishable/anon anahtarı konabilir; service_role/secret anahtar hiçbir istemci paketine konmaz.
- İstemcinin gönderdiği sicil, owner_id veya rol tek başına yetki kanıtı değildir.
- RLS, kullanıcıya ait satırları sunucu tarafında sınırlar. Pro Yönetici rolü dosya içeriğine otomatik erişim sağlamaz.
- Parola ve tokenlar loglanmaz; tokenlar Windows'ta DPAPI/Credential Manager, mobilde platform güvenli deposunda tutulur.
- TLS zorunludur.

## Mevcut durumun dürüst özeti
- Yerel veri katmanı SQLite ve winsqlite3.dll P/Invoke kullanıyor.
- SupabaseClient yalnızca REST erişilebilirlik testi yapıyor.
- SupabaseAuthClient e-posta/parola ile token alabilen bağımsız bir sınıf; mevcut sicil giriş ekranına bağlı değil.
- SupabaseBackgroundService yalnızca periyodik erişilebilirlik kontrolü yapıyor; Auth veya veri senkronizasyonu yapmıyor.
- Supabase yapılandırması %AppData%\BİLİRKİŞİ PRO\supabase.ini dosyasından okunuyor. Kurulumda bu dosya sağlanmadıkça servis NOT_CONFIGURED kalır.
- Bu nedenle mevcut v328.x bulut özellikleri üretime hazır senkronizasyon değildir.

## Sicil ve kimlik eşleştirme
1. Auth hesabı oluşturma/eşleştirme yalnızca güvenilir yönetim aracı veya sunucu tarafı Edge Function üzerinden yapılır.
2. Auth kullanıcısına profiles kaydı bağlanır: user_id=auth.uid(), sicil benzersiz, role sunucu tarafından atanır.
3. Sicil->Auth kimliği çözümlemesi hesap varlığını ifşa etmeyen, hız sınırlı sunucu fonksiyonuyla yapılır.
4. Eski SQLite parola hashleri Supabase Auth'a doğrudan taşınmaz. Kontrollü parola sıfırlama/ilk giriş aktivasyonu gerekir.
5. 74835 gibi sabit Pro Yönetici kuralları istemci koduyla sınırlı kalmaz; sunucu tarafında da uygulanır.

## Senkronizasyon
- Her istemci değişikliği SQLite transaction içinde hem yerel kayda hem sync_outbox kuyruğuna yazılır.
- Her işlem benzersiz operation_id, kullanıcı, kayıt, beklenen sürüm ve zaman bilgisi taşır.
- Sunucu işlemi idempotent uygular; onay gelmeden kuyruk kaydı silinmez.
- Sunucu değişiklikleri cursor/sequence ile istemciye indirilir.
- Çakışmada row_version/ETag kontrolü yapılır; sessiz üzerine yazma yoktur.
- Dosya ekleri checksum, boyut sınırı ve sahiplik metadata'sıyla aktarılır.

## Uygulama sırası
A. Derleme/başlangıç kararlılığı.
B. SQLite tablo/kolon, foreign key, sahiplik ve rol envanteri.
C. Supabase şema + RLS ve negatif yetki testleri.
D. Sicil hesap provizyonu ve parola aktivasyonu.
E. Önce salt okunur profil eşitlemesi.
F. Outbox tabanlı çift yönlü senkronizasyon ve çakışma yönetimi.
G. Dosya depolama, yedekleme ve geri yükleme.
H. Android/iOS istemcileri.

## Yayın kapıları
- Windows derlemesi başarıyla tamamlanmadan sürüm çalışıyor sayılmaz.
- SQLite yedeği ve hash'i olmadan migration çalıştırılmaz.
- Başka sicilin verisini okuma/değiştirme/silme testleri RLS tarafından reddedilmelidir.
- Çevrimdışı kuyruk, tekrar deneme, çift gönderim, çakışma, disk doluluğu ve geri yükleme testleri geçmelidir.
- Üretim geçişinden önce geri dönüş planı hazırlanmalıdır.

## Bu pakette
DERLE.bat uygulama kaynaklarını tek APP_SOURCES değişkeninde tutar. Aynı liste hem dosya varlık kontrolünde hem csc.exe çağrısında kullanılır; böylece listede var olup derlemeye eklenmeyen dosya hatası önlenir.

## Test sınırı
Bu ortamda Windows .NET Framework csc.exe bulunmadığından gerçek Windows derlemesi yapılmadı. Kaynak listesi, dosya varlığı ve ZIP bütünlüğü statik olarak kontrol edilecektir.
