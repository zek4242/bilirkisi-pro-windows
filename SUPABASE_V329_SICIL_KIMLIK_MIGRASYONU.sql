-- BILIRKISI PRO 124 / v329
-- Sicil <-> Supabase Auth kimlik baglantisi
-- Mevcut public.profiles tablosunu veya kullanici verilerini degistirmez.
-- Bu migration yalnizca yeni bir baglanti tablosu olusturur.

begin;

create table if not exists public.user_sicil_links (
    user_id uuid primary key references auth.users(id) on delete cascade,
    sicil text not null unique,
    created_at timestamptz not null default now(),
    constraint user_sicil_links_sicil_format
        check (sicil ~ '^[0-9]{3,12}$')
);

comment on table public.user_sicil_links is
    'BİLİRKİŞİ PRO: Supabase Auth kullanicisi ile sicil numarasi arasindaki guvenli bag';

alter table public.user_sicil_links enable row level security;

-- Oturum acmis kullanici yalnizca kendi sicil baglantisini okuyabilir.
drop policy if exists user_sicil_links_select_own on public.user_sicil_links;
create policy user_sicil_links_select_own
    on public.user_sicil_links
    for select
    to authenticated
    using (user_id = auth.uid());

-- Bilerek INSERT/UPDATE/DELETE istemci politikasi yoktur.
-- Ilk hesap eslestirmesi yalnizca guvenilir yonetici/backend tarafindan
-- service_role veya kontrollu SQL Editor islemiyle yapilmalidir.
-- service_role anahtari masaustu/mobil uygulamaya konulmamali.

grant select on public.user_sicil_links to authenticated;
revoke insert, update, delete on public.user_sicil_links from anon, authenticated;

commit;

-- KONTROL:
-- select user_id, sicil, created_at from public.user_sicil_links;
-- Bu sorguyu SQL Editor'de yetkili yonetici olarak calistirin.
