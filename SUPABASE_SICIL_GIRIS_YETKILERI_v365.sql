-- Bilirkişi PRO v365: sicil-login Edge Function ve masaüstü profil okuma izinleri.
-- Idempotent; mevcut kullanıcı, parola, dosya ve mesaj kayıtlarını değiştirmez.

GRANT USAGE ON SCHEMA public TO service_role, authenticated;

-- Edge Function service_role ile eski sicil doğrulama kaydını okur,
-- Auth bağlantısını oluşturur ve migration zamanını günceller.
GRANT SELECT, INSERT, UPDATE, DELETE
ON TABLE public.bp_user_links
TO service_role;

GRANT SELECT, INSERT, UPDATE, DELETE
ON TABLE public.bp_legacy_credentials
TO service_role;

-- WPF istemcisi kendi profilini JWT auth.uid() ile okuyarak rolü doğrular.
GRANT SELECT ON TABLE public.bp_user_links TO authenticated;
ALTER TABLE public.bp_user_links ENABLE ROW LEVEL SECURITY;

DROP POLICY IF EXISTS bp_profile_self ON public.bp_user_links;
CREATE POLICY bp_profile_self
ON public.bp_user_links
FOR SELECT
TO authenticated
USING (user_id = auth.uid());

REVOKE ALL ON TABLE public.bp_user_links FROM anon;
REVOKE INSERT, UPDATE, DELETE ON TABLE public.bp_user_links FROM authenticated, anon;
