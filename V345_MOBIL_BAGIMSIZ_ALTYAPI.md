# Bilirkişi Pro v345 — Bağımsız mobil altyapı

## Mobil proje
`mobile/` klasörü Expo + React Native + TypeScript tabanlı Android/iOS proje iskeletidir.

### Ekranlar
- Yerel demo giriş ekranı (kimlik doğrulaması yok)
- Ana sayfa / gösterge paneli
- Dosya listesi, arama ve ayrıntı
- Ödeme özeti
- Mesajlar ve duyuru merkezi ön izlemesi
- Profil ve uygulama bilgisi

### Mimari
- Tip güvenli veri modelleri
- DemoRepository üzerinden veri erişimi
- Ekranların veri kaynağından ayrılması
- Android ve iOS için ortak React Native ekranları

### Bağlantı sınırı
Bu sürümde Supabase, REST, WebSocket, Windows veritabanı köprüsü veya gerçek hesap bağlantısı yoktur. Bütün içerikler sabit demo verileridir. Sicil/parola alanları gerçek kimlik doğrulama yapmaz; değerler ağa gönderilmez.

## Kontrol
- package.json ve app.json JSON parse edildi.
- Mobil proje dosya yapısı kontrol edildi.
- Kaynakta fetch/axios/Supabase/WebSocket bağlantısı bulunmadığı kontrol edildi.
- Android/iOS native build yapılmadı; ortamda Expo/React Native SDK ve Xcode/Android SDK yoktur.
