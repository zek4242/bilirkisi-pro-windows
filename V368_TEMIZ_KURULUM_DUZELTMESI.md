# Bilirkişi PRO v368 — Temiz Windows Kurulumu

- Kurulum, mevcut `Veritabani\pilot.db` dosyasını seçilen yedek klasörüne güvenlik kopyası olarak alır.
- Kurulum, eski `AppData\BilirkisiPRO73Pilot\pilot.db` veritabanını yeni kurulum klasörüne kopyalamaz.
- Yeni kurulumda yerel SQLite dosyası uygulama tarafından sıfırdan oluşturulur.
- İlk başarılı bulut girişinde, ilgili sicilin görebildiği son `bp_sync_changes.id` okunur ve yerel senkron imleci bu noktaya alınır. Böylece eski bulut günlük kayıtları yeni kurulumda yeniden indirilmez.
- İlk giriş yapan sicilin yerel kullanıcı profili bulut doğrulamasından sonra oluşturulur; Supabase `bp_user_links` ve Auth hesapları silinmez.
- Önceki yerel veritabanı otomatik olarak yedeklenir; uygulama/kurulum başarısız olursa geri dönüş için saklanır.

## Derleme
Windows üzerinde bu klasörde `DERLE.bat` çalıştırılır. Başarılı derleme `BilirkisiPro_Kurulum.exe` ve SHA256 dosyasını üretir. Bu ortam Windows/.NET Framework derleyicisi içermediğinden EXE derlemesi burada doğrulanmamıştır.
