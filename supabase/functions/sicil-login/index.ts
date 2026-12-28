// Bilirkişi Pro: sicil + mevcut yerel parola ile ilk bulut girişi.
// Legacy verifier: Base64(salt):Base64(PBKDF2-HMAC-SHA256, 210000, 32 bytes).
import { createClient } from "https://esm.sh/@supabase/supabase-js@2";

const cors = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type",
  "Access-Control-Allow-Methods": "POST, OPTIONS",
};

function reply(data: unknown, status = 200) {
  return new Response(JSON.stringify(data), {
    status, headers: { ...cors, "Content-Type": "application/json" },
  });
}
function b64bytes(value: string): Uint8Array {
  const raw = atob(value);
  return Uint8Array.from(raw, c => c.charCodeAt(0));
}
async function verifyLegacyPassword(password: string, verifier: string): Promise<boolean> {
  const parts = verifier.split(":");
  if (parts.length !== 2) return false;
  try {
    const salt = b64bytes(parts[0]);
    const expected = b64bytes(parts[1]);
    const material = await crypto.subtle.importKey(
      "raw", new TextEncoder().encode(password), "PBKDF2", false, ["deriveBits"],
    );
    const bits = await crypto.subtle.deriveBits(
      { name: "PBKDF2", hash: "SHA-256", salt, iterations: 210000 },
      material, 256,
    );
    const actual = new Uint8Array(bits);
    if (actual.length !== expected.length) return false;
    let diff = 0;
    for (let i = 0; i < actual.length; i++) diff |= actual[i] ^ expected[i];
    return diff === 0;
  } catch { return false; }
}

Deno.serve(async (req: Request) => {
  if (req.method === "OPTIONS") return new Response("ok", { headers: cors });
  if (req.method !== "POST") return reply({ error: "method_not_allowed" }, 405);
  try {
    const body = await req.json();
    const sicil = String(body.sicil ?? "").trim();
    const password = String(body.password ?? "");
    if (!/^[0-9]{3,12}$/.test(sicil) || password.length < 1 || password.length > 256)
      return reply({ error: "invalid_credentials" }, 401);

    const url = Deno.env.get("SUPABASE_URL")!;
    const anon = Deno.env.get("SUPABASE_ANON_KEY")!;
    const service = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!;
    const admin = createClient(url, service, { auth: { persistSession: false } });

    let { data: link } = await admin.from("bp_user_links")
      .select("user_id,active").eq("sicil", sicil).maybeSingle();

    if (!link) {
      const { data: legacy } = await admin.from("bp_legacy_credentials")
        .select("password_verifier,role,display_name,migrated_at")
        .eq("sicil", sicil).maybeSingle();
      if (!legacy || legacy.migrated_at || !await verifyLegacyPassword(password, legacy.password_verifier))
        return reply({ error: "invalid_credentials" }, 401);

      // Synthetic, non-deliverable address: users continue to sign in with sicil.
      const email = `sicil-${sicil}@login.bilirkisi-pro.invalid`;
      const { data: created, error: createError } = await admin.auth.admin.createUser({
        email, password, email_confirm: true,
        user_metadata: { product: "bilirkisi-pro", sicil },
      });
      if (createError || !created.user) return reply({ error: "account_provisioning_failed" }, 503);

      const { error: linkError } = await admin.from("bp_user_links").insert({
        user_id: created.user.id, sicil, role: legacy.role,
        display_name: legacy.display_name ?? "", active: true,
      });
      if (linkError) {
        await admin.auth.admin.deleteUser(created.user.id);
        return reply({ error: "account_link_failed" }, 503);
      }
      await admin.from("bp_legacy_credentials")
        .update({ migrated_at: new Date().toISOString() }).eq("sicil", sicil);
      link = { user_id: created.user.id, active: true };
    }

    if (!link.active) return reply({ error: "invalid_credentials" }, 401);
    const { data: userData, error: userError } = await admin.auth.admin.getUserById(link.user_id);
    const email = userData?.user?.email;
    if (userError || !email) return reply({ error: "invalid_credentials" }, 401);

    const authResponse = await fetch(`${url}/auth/v1/token?grant_type=password`, {
      method: "POST",
      headers: { "Content-Type": "application/json", "apikey": anon },
      body: JSON.stringify({ email, password }),
    });
    const session = await authResponse.json();
    if (!authResponse.ok) return reply({ error: "invalid_credentials" }, 401);
    return reply({
      access_token: session.access_token, refresh_token: session.refresh_token,
      expires_in: session.expires_in, token_type: session.token_type,
      user: { id: session.user?.id, sicil },
    });
  } catch {
    return reply({ error: "request_failed" }, 400);
  }
});
