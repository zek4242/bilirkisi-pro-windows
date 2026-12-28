# v3.6.10 — Giriş hata mesajları

- HTTP 401 / invalid_credentials: “Sicil numarası veya şifre hatalı.”
- HTTP 403: hesap erişim izni uyarısı.
- HTTP 5xx: sunucu geçici erişim uyarısı; mevcut yerel hesabı olan kullanıcı için çevrimdışı giriş davranışı korunur.
- Ağ/bağlantı hataları, iç WebException üzerinden doğru sınıflandırılır.
- Teknik HTTP yanıtı ve JSON gövdesi kullanıcı ekranında gösterilmez; yalnızca `%LOCALAPPDATA%\Bilirki PRO\Bulut-Giris.log` dosyasına yazılır.
- Başarısız giriş denemesinden sonra parola alanı temizlenir; sicil alanı korunur.
- Yerel kullanıcılar, dosyalar, mesajlar ve veritabanı silinmez veya sıfırlanmaz.
