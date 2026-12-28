# Bilirkişi PRO v3.6.10 — Kurulum arayüzü

Kurulum uygulaması Windows Forms üzerinde uygulamanın tasarım diliyle eşleştirilmiştir:
- Lacivert ana yüzey
- Altın başlık ve sürüm vurgusu
- Turkuaz ana işlem düğmesi
- Program/backup klasör seçimi
- İlerleme çubuğu ve Türkçe durum metinleri
- Kurulum tamamlanınca uygulamayı başlatma

Dağıtım hedefi tek dosyadır: `BilirkisiPro_Kurulum.exe`.
EXE; uygulama dosyalarını gömülü `payload.zip` kaynağından taşır, kullanıcıdan ZIP çıkarmasını istemez.

Kurulumun yerel veritabanı davranışı korunmuştur: mevcut veritabanı yedeklenir; temiz ilk kurulumda yeni veritabanı oluşturulur. Gerçek kullanıcı verisi kurulum öncesinde yedeklenmelidir.
