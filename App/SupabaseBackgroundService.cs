using System;
using System.Threading;

/// <summary>
/// Runs authenticated push/pull synchronization off the WPF UI thread.
/// SQLite queries are serialized by SetupDB.Q.
/// </summary>
public static class SupabaseBackgroundService
{
    private static Timer timer;
    private static int running;
    private static volatile string state = "NOT_CHECKED";
    private static volatile string lastSummary = "";
    public static string State { get { return state; } }
    public static string LastSummary { get { return lastSummary; } }

    public static void Start()
    {
        // Legacy connectivity-only entry point; actual sync starts after successful login.
        if (timer != null) return;
        timer = new Timer(Check, null, 1500, 60000);
    }

    public static void StartSync()
    {
        Stop();
        timer = new Timer(Sync, null, 3000, 45000);
        state = "SYNC_SCHEDULED";
    }

    public static void Stop()
    {
        Timer old = Interlocked.Exchange(ref timer, null);
        if (old == null) return;
        // Wait until an already-running callback has finished before SQLite is closed.
        using (var completed = new ManualResetEvent(false))
        {
            old.Dispose(completed);
            completed.WaitOne();
        }
    }

    private static void Check(object ignored)
    {
        if (Interlocked.Exchange(ref running, 1) != 0) return;
        try
        {
            SupabaseClient cfg = SupabaseClient.Load();
            if (!cfg.IsConfigured) { state = "NOT_CONFIGURED"; return; }
            state = cfg.TestConnection(8000);
        }
        catch { state = "NETWORK_OR_CONFIG_ERROR"; }
        finally { Interlocked.Exchange(ref running, 0); }
    }

    private static void Sync(object ignored)
    {
        if (Interlocked.Exchange(ref running, 1) != 0) return;
        try
        {
            var cfg = SupabaseClient.Load();
            if (!cfg.IsConfigured) { state = "NOT_CONFIGURED"; return; }
            var cloud = new BilirkisiCloudClient(cfg);
            var session = BilirkisiCloudSessionStore.Load();
            if (session == null) { state = "NO_CLOUD_SESSION"; return; }
            if (!session.IsValid)
            {
                session = cloud.Refresh(session, 10000);
                BilirkisiCloudSessionStore.Save(session);
            }
            var profile = cloud.GetMyProfile(session, 10000);
            if (profile == null || profile.Sicil != session.Sicil)
            { state = "PROFILE_VALIDATION_FAILED"; return; }

            // SAFETY GATE: the current legacy SQLite schema has no per-case owner.
            // Never upload a shared local case database under whichever sicil logged in.
            var caseColumns = SetupDB.Q("PRAGMA table_info(cases)");
            bool hasOwnerColumn = false;
            foreach (System.Data.DataRow column in caseColumns.Rows)
                if (Convert.ToString(column["name"]) == "owner_sicil") hasOwnerColumn = true;
            if (!hasOwnerColumn)
            {
                state = "SYNC_BLOCKED_OWNER_SCHEMA";
                lastSummary = "Kontrol: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " | Dosyaların sicil sahipliği yerel veritabanında tanımlı değil. Veri güvenliği için bulut aktarımı durduruldu.";
                return;
            }
            var unowned = SetupDB.Q("SELECT COUNT(*) AS total FROM cases WHERE owner_sicil IS NULL OR owner_sicil=''");
            if (unowned.Rows.Count != 1 || Convert.ToInt64(unowned.Rows[0]["total"]) > 0)
            {
                state = "SYNC_BLOCKED_UNASSIGNED_CASES";
                lastSummary = "Kontrol: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " | Sahibi belirlenmemiş eski dosyalar: " + Convert.ToInt64(unowned.Rows[0]["total"]) + ". Sicil eşleştirmesi tamamlanmadan bulut aktarımı yapılmayacak.";
                return;
            }

            var api = new BilirkisiSyncApi(cfg);
            var worker = new BilirkisiSyncWorker(api, session, 12000);
            var pushed = worker.PushPending(50);
            var pulled = worker.PullChanges(100);
            var queue = SetupDB.Q("SELECT COUNT(*) AS total, SUM(CASE WHEN attempts>0 THEN 1 ELSE 0 END) AS errors FROM sync_outbox");
            int pendingCount = queue.Rows.Count == 0 ? 0 : Convert.ToInt32(queue.Rows[0]["total"]);
            int retryCount = queue.Rows.Count == 0 || queue.Rows[0]["errors"] == DBNull.Value ? 0 : Convert.ToInt32(queue.Rows[0]["errors"]);
            lastSummary = "Son kontrol: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") +
                " | Gönderilen: " + pushed.Sent + ", alınan: " + pulled.Received +
                " | Bekleyen: " + pendingCount + ", tekrar denenen: " + retryCount +
                " | Hata: " + (pushed.Failed + pulled.Failed) +
                ", desteklenmeyen: " + (pushed.Unsupported + pulled.Unsupported);
            state = (pushed.Failed + pulled.Failed + pushed.Unsupported + pulled.Unsupported) == 0
                ? "SYNC_OK" : "SYNC_WITH_ERRORS";
        }
        catch (Exception ex)
        {
            state = "SYNC_ERROR";
            lastSummary = ex.Message == null ? "Senkronizasyon hatası" :
                (ex.Message.Length > 180 ? ex.Message.Substring(0, 180) : ex.Message);
        }
        finally { Interlocked.Exchange(ref running, 0); }
    }
}
