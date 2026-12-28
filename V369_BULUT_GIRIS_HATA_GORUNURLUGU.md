# v369 — Bulut giriş hatası görünürlüğü

- Windows/.NET Framework istemcisinde TLS 1.2 açıkça etkinleştirildi.
- `sicil-login` Edge Function ve `bp_user_links` profil okumasındaki HTTP hatalarının durum kodu ve güvenli sunucu yanıtı yakalanır.
- Tanılama kaydı `%LOCALAPPDATA%\Bilirki PRO\Bulut-Giris.log` dosyasına yazılır. Parola, access token veya refresh token kaydedilmez.
- Yeni bilgisayarda yerel hesap bulunmadığında ağ/servis hatası artık yanıltıcı biçimde yalnızca “internet bağlantısı gereklidir” diye gösterilmez; gerçek aşama ve hata ayrıntısı gösterilir.

Derleme bu çalışma ortamında Windows .NET Framework derleyicisi bulunmadığından çalıştırılmamıştır. Windows üzerinde `DERLE.bat` ile derlenmelidir.
