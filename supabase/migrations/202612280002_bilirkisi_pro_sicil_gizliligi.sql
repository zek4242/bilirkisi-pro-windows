-- Bilirkişi Pro v349: private case isolation by authenticated sicil.
-- Pro Admin can manage accounts but cannot read other users' private case/payment records.
drop policy if exists bp_cases_read on public.bp_cases;
create policy bp_cases_read on public.bp_cases for select to authenticated
using(owner_sicil=public.bp_current_sicil());

drop policy if exists bp_payments_access on public.bp_payments;
create policy bp_payments_access on public.bp_payments for all to authenticated
using(exists(
  select 1 from public.bp_cases c
  where c.id=bp_payments.case_id and c.owner_sicil=public.bp_current_sicil()
))
with check(exists(
  select 1 from public.bp_cases c
  where c.id=bp_payments.case_id and c.owner_sicil=public.bp_current_sicil()
));

create or replace function public.bp_pull_changes(p_after bigint default 0, p_limit integer default 200)
returns table(change_id bigint, entity text, entity_id text, operation text, version bigint, changed_at timestamptz)
language sql stable security definer set search_path=public
as $$
 select sc.id,sc.entity,sc.entity_id,sc.operation,sc.version,sc.changed_at
 from public.bp_sync_changes sc
 where sc.id>greatest(coalesce(p_after,0),0)
   and sc.owner_sicil=public.bp_current_sicil()
 order by sc.id
 limit least(greatest(coalesce(p_limit,200),1),500);
$$;
revoke all on function public.bp_pull_changes(bigint,integer) from public,anon;
grant execute on function public.bp_pull_changes(bigint,integer) to authenticated;
