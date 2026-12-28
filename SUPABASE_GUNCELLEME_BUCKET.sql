-- Bilirkişi PRO public update manifest bucket.
-- Bucket public: clients can download latest.json and published installer files.
insert into storage.buckets (id, name, public, file_size_limit)
values ('app-updates', 'app-updates', true, 524288000)
on conflict (id) do update set public = true, file_size_limit = excluded.file_size_limit;
