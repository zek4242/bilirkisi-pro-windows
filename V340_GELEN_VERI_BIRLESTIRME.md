# Bilirkişi Pro v340 — Gelen dosya/ödeme birleştirme motoru

- `bp_pull_changes` cursor akışını okur ve `sync_state.remote_cursor` değerini saklar.
- Merkezi dosya değişikliklerini SQLite `cases` tablosuna ekler/günceller.
- Merkezi ödeme değişikliklerini doğru yerel dosyaya bağlayarak `payments` tablosuna ekler/günceller.
- Remote/local ID eşleştirme tabloları oluşturur.
- Gelen kayıtların SQLite trigger'larıyla yeniden buluta gönderilmesini önlemek için ilgili outbox satırlarını temizler.
- Başarısız satırda cursor ilerlemez; sonraki turda tekrar denenir.
- Mesaj olayında cursor bilerek ilerletilmez; mesaj eşleme protokolü henüz uygulanmadı.

Dikkat: Bu ilk merge sürümünde yerel ve uzak eşzamanlı düzenleme çakışmaları için alan bazlı birleştirme yoktur; gelen uzak sürüm yerel dosya/ödeme alanlarını günceller. Otomatik zamanlayıcıya henüz bağlanmadı. Canlı Supabase ve Windows derleme testleri yapılmadı.
