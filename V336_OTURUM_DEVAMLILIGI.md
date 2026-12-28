# Bilirkişi Pro v336 — Güvenli oturum devamlılığı

- Önce normal sicil/parola ile bulut oturumu açılır.
- Ağ veya geçici Auth hatasında, aynı Windows kullanıcısına DPAPI ile bağlanmış kayıtlı oturum denenir.
- Access token süresi dolmuşsa refresh token ile yenilenir.
- Oturum geri yüklenince `bp_user_links` üzerinden sicil/aktiflik/rol tekrar doğrulanır.
- Yerel SQLite parola doğrulaması kaldırılmadı; mevcut hesaplar kilitlenmez.
- Başka sicile ait saklı oturum kabul edilmez.

Canlı çalışma için Edge Function, Auth kullanıcı eşleştirmeleri ve migration hâlâ gereklidir. Bu özellik tek başına çevrimdışı REST senkronizasyonu sağlamaz. Windows derleyicisi bu ortamda olmadığı için EXE derlenmedi; canlı token yenileme testi yapılmadı.
