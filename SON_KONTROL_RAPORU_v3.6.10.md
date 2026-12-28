# Bilirkişi PRO v3.6.10 — Son kontrol raporu

## Değişiklikler
- Yanlış sicil/parola için kullanıcıya `Sicil numarası veya şifre hatalı.` gösterilir.
- 403 ve 5xx yanıtları için sade Türkçe mesajlar kullanılır.
- HTTP durum kodu ve JSON yanıtı giriş ekranına taşınmaz; ayrıntılar yerel Bulut-Giris.log dosyasına yazılır.
- Sarılmış WebException üzerinden ağ/servis kesintisi doğru algılanır; önceden bu bilgisayarda doğrulanmış yerel hesapla çevrimdışı giriş korunur.
- Başarısız denemede parola kutusu temizlenir; sicil kutusu korunur.
- Sürüm `3.6.10` olarak güncellendi.

## Koruma
- Yerel SQLite veritabanını sıfırlayan veya kullanıcı/dosya/mesaj kayıtlarını silen SQL ya da kod eklenmedi.
- Sicil hesapları ve mevcut yerel veri dosyaları korunur.

## Test durumu
- Kaynak metin kontrolleri: geçti.
- Sürüm tutarlılığı (VERSION.txt, BuildVersion.cs, AssemblyInfo.cs): geçti.
- 401/403/5xx mesaj eşlemesi ve parola temizleme kontrolleri: geçti.
- Windows .NET Framework derlemesi: bu Linux çalışma ortamında çalıştırılamadı; Windows üzerinde `DERLE.bat` ile doğrulanmalıdır.
