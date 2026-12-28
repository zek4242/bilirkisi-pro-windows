# Bilirkişi Pro v334 — Giriş ekranı bulut oturum denemesi

- Yerel SQLite parola doğrulaması korunur.
- Başarılı yerel doğrulama sonrasında `sicil-login` Edge Function'a bulut giriş isteği yapılır.
- Bulut girişi başarılıysa token çifti DPAPI CurrentUser ile şifrelenerek saklanır.
- Ağ yoksa, Edge Function deploy edilmemişse veya sicil eşlemesi henüz yoksa yerel giriş devam eder.
- Ana pencere başlığı gerçek sonucu `Bulut oturumu` veya `Yerel oturum` olarak gösterir.

Bu aşama merkezi girişin zorunlu olduğu anlamına gelmez. Kullanıcı rolü halen yerel SQLite'tan alınır. Canlı merkezi giriş için Auth kullanıcıları, `bp_user_links` eşleştirmeleri ve Edge Function dağıtımı gereklidir.

Test: kaynak değişiklikleri statik olarak kontrol edildi. Bu ortamda Windows .NET Framework derleyicisi bulunmadığından EXE derlenmedi; canlı Supabase girişi yapılmadı.
