# Bilirkişi Pro v341 — Mesaj kimliği ve eşitleme

- Mesajlara cihazlar arası sabit UUID kimliği eklendi (SQLite `client_guid`, Supabase `client_message_id`).
- Mevcut yerel mesajlar için GUID backfill yapılır; mevcut içerik silinmez.
- Gönderici kendi mesajını UUID doğal anahtarıyla upsert eder.
- Alıcı/gönderici mesajları cursor akışından indirilebilir.
- Okundu bilgisi yalnızca alıcı tarafında güncellenir.
- Broadcast okuma aktif kullanıcılara, broadcast gönderme yönetici rollerine sınırlandı.
- Uzak/yerel mesaj ID eşleme tablosu kullanılır.

Bu sürüm otomatik zamanlayıcıya bağlanmadı. `bp_messages` RLS update politikası mevcut alıcıya özel kalır; gönderici silme/soft-delete işlemi ayrıca politika gerektirir ve bu nedenle delete outbox'ı canlı RLS testinden geçmeden otomatik temizlenmemelidir. Mesaj gövdesi uzak yankıda mevcut yerel içerik üzerine yazılmaz.

Windows derleme, canlı RLS ve gerçek iki hesap testi yapılmadı.
