# Bilirkişi Pro v338 — Cursor tabanlı değişiklik akışı

- Supabase tarafına `bp_pull_changes(after,limit)` RPC eklendi.
- İstemci sicil numarası göndererek başka kullanıcının akışını seçemez; kimlik `auth.uid()` profilinden alınır.
- Standart üye kendi değişikliklerini alır.
- Yönetici kendisine atanmış dosya/ödeme değişikliklerini alır.
- Pro Yönetici merkezi dosya ve ödeme değişikliklerini alır.
- Mesaj değişiklikleri gönderen/alıcı sicilinin akışına düşer.
- İstemci REST katmanına `PullChanges` RPC çağrısı eklendi.
- Limit 1..500 aralığında sınırlandırılır.
- Pro Yönetici için ödeme RLS görünürlüğü dosya görünürlüğüyle tutarlı hale getirildi.

Bu sürüm değişiklik kimliklerini ve cursor akışını sunar; her değişiklik için ilgili kaydı indirip SQLite'a yazan mapper/merge motoru ve outbox push worker henüz yoktur. Migration canlıya uygulanmadı, Windows derlemesi ve gerçek RLS testi yapılmadı.
