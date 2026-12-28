using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Globalization;

/// <summary>
/// Bilirkişi Pro için güvenli REST yardımcıları ve SQLite outbox hazırlığı.
/// Sunucuya yalnızca doğrulanmış kullanıcı access token'ı ile erişir.
/// </summary>
public sealed class BilirkisiSyncApi
{
    readonly SupabaseClient cfg;
    readonly JavaScriptSerializer json = new JavaScriptSerializer();
    public BilirkisiSyncApi(SupabaseClient config)
    {
        if(config==null || !config.IsConfigured) throw new ArgumentException("Bulut ayarları eksik.");
        cfg=config;
    }

    // Establish a per-sicil clean-start checkpoint so old cloud journal rows
    // are not replayed into a freshly initialized desktop installation.
    public long LatestVisibleChangeId(BilirkisiCloudSession session,int timeoutMs)
    {
        string raw=Select("bp_sync_changes","select=id&order=id.desc&limit=1",session,timeoutMs);
        var rows=json.Deserialize<List<Dictionary<string,object>>>(raw);
        if(rows==null || rows.Count==0) return 0;
        object value;
        long id;
        if(!rows[0].TryGetValue("id",out value) || value==null ||
           !Int64.TryParse(Convert.ToString(value,CultureInfo.InvariantCulture),NumberStyles.Integer,CultureInfo.InvariantCulture,out id))
            throw new InvalidOperationException("Bulut senkron başlangıç noktası okunamadı.");
        return Math.Max(0,id);
    }

    public string PullChanges(long afterId,int limit,BilirkisiCloudSession session,int timeoutMs)
    {
        if(afterId<0) afterId=0;
        if(limit<1) limit=200;
        if(limit>500) limit=500;
        string body=json.Serialize(new { p_after=afterId, p_limit=limit });
        var req=(HttpWebRequest)WebRequest.Create(cfg.ProjectUrl+"/rest/v1/rpc/bp_pull_changes");
        req.Method="POST"; req.Accept="application/json"; req.ContentType="application/json";
        req.Headers["apikey"]=cfg.AnonKey;
        req.Headers["Authorization"]="Bearer "+(session==null?"":session.AccessToken);
        byte[] bytes=Encoding.UTF8.GetBytes(body); req.ContentLength=bytes.Length;
        req.Timeout=Math.Max(1000,timeoutMs); req.ReadWriteTimeout=req.Timeout;
        using(var stream=req.GetRequestStream()) stream.Write(bytes,0,bytes.Length);
        using(var response=(HttpWebResponse)req.GetResponse())
        using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8))
            return reader.ReadToEnd();
    }

    public string Select(string table,string query,BilirkisiCloudSession session,int timeoutMs)
    {
        return Send("GET",table+"?"+query,null,session,timeoutMs);
    }
    public string Insert(string table,object payload,BilirkisiCloudSession session,int timeoutMs)
    {
        return Send("POST",table,payload,session,timeoutMs);
    }
    public string Upsert(string table,object payload,BilirkisiCloudSession session,int timeoutMs)
    {
        return Send("POST",table+"?on_conflict=id",payload,session,timeoutMs,"resolution=merge-duplicates,return=representation");
    }
    public string UpsertBy(string table,string conflictColumns,object payload,BilirkisiCloudSession session,int timeoutMs)
    {
        if(String.IsNullOrWhiteSpace(conflictColumns) || conflictColumns.Contains(" "))
            throw new ArgumentException("Conflict alanı geçersiz.");
        return Send("POST",table+"?on_conflict="+Uri.EscapeDataString(conflictColumns),payload,session,timeoutMs,
            "resolution=merge-duplicates,return=representation");
    }

    public string Delete(string table,string filter,BilirkisiCloudSession session,int timeoutMs)
    {
        return Send("DELETE",table+"?"+filter,null,session,timeoutMs,"return=minimal");
    }

    public string Update(string table,string filter,object payload,BilirkisiCloudSession session,int timeoutMs)
    {
        return Send("PATCH",table+"?"+filter,payload,session,timeoutMs,"return=representation");
    }

    string Send(string method,string path,object payload,BilirkisiCloudSession session,int timeoutMs,string prefer=null)
    {
        if(session==null || !session.IsValid) throw new InvalidOperationException("Bulut oturumu geçersiz.");
        if(String.IsNullOrWhiteSpace(path) || path.StartsWith("/") || path.Contains("..") || path.Contains("://"))
            throw new ArgumentException("API yolu geçersiz.");
        var req=(HttpWebRequest)WebRequest.Create(cfg.ProjectUrl+"/rest/v1/"+path);
        req.Method=method; req.Accept="application/json";
        req.Headers["apikey"]=cfg.AnonKey;
        req.Headers["Authorization"]="Bearer "+session.AccessToken;
        if(!String.IsNullOrEmpty(prefer)) req.Headers["Prefer"]=prefer;
        if(payload!=null)
        {
            byte[] bytes=Encoding.UTF8.GetBytes(json.Serialize(payload));
            req.ContentType="application/json"; req.ContentLength=bytes.Length;
            using(var stream=req.GetRequestStream()) stream.Write(bytes,0,bytes.Length);
        }
        req.Timeout=Math.Max(1000,timeoutMs); req.ReadWriteTimeout=req.Timeout;
        using(var response=(HttpWebResponse)req.GetResponse())
        using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8))
            return reader.ReadToEnd();
    }
}

public static class BilirkisiLocalOutbox
{
    /// <summary>Idempotent local schema upgrade. Existing business tables are not rewritten.</summary>
    public static void EnsureQueueTable()
    {
        // Repair databases/backups that contain outbox triggers but lost the queue table.
        // CREATE IF NOT EXISTS preserves any existing queued rows.
        SetupDB.EnsureOutboxSchema();
    }

    public static void Ensure()
    {
        EnsureQueueTable();
        // Older preview builds created a UNIQUE key containing second-resolution created_at.
        // Two edits to the same row in one second could then fail inside an SQLite trigger.
        // Rebuild that legacy queue without the fragile uniqueness constraint, preserving rows.
        var outboxIndexes=SetupDB.Q("PRAGMA index_list(sync_outbox)");
        bool hasUniqueOutboxIndex=false;
        foreach(DataRow ix in outboxIndexes.Rows)
            if(Convert.ToString(ix["unique"])=="1") hasUniqueOutboxIndex=true;
        if(hasUniqueOutboxIndex)
        {
            SetupDB.Q("BEGIN IMMEDIATE");
            try
            {
                // Rebuild in place without renaming a second table to sync_outbox.
                // The previous rename sequence can fail with "already another table
                // or index with this name" when a legacy schema object/trigger remains.
                // A TEMP backup preserves all queue rows while the real table is recreated.
                SetupDB.Q("DROP TABLE IF EXISTS temp.bp_sync_outbox_migration_backup");
                SetupDB.Q("CREATE TEMP TABLE bp_sync_outbox_migration_backup AS SELECT id,entity,local_id,operation,created_at,attempts,last_error FROM sync_outbox");
                SetupDB.Q("DROP TABLE sync_outbox");
                SetupDB.Q("CREATE TABLE sync_outbox(id INTEGER PRIMARY KEY AUTOINCREMENT,entity TEXT NOT NULL,local_id TEXT NOT NULL,operation TEXT NOT NULL,created_at TEXT NOT NULL,attempts INTEGER NOT NULL DEFAULT 0,last_error TEXT)");
                SetupDB.Q("INSERT INTO sync_outbox(id,entity,local_id,operation,created_at,attempts,last_error) SELECT id,entity,local_id,operation,created_at,attempts,last_error FROM temp.bp_sync_outbox_migration_backup");
                SetupDB.Q("DROP TABLE temp.bp_sync_outbox_migration_backup");
                SetupDB.Q("COMMIT");
            }
            catch
            {
                try { SetupDB.Q("ROLLBACK"); } catch {}
                throw;
            }
        }
        SetupDB.Q("CREATE INDEX IF NOT EXISTS ix_sync_outbox_pending ON sync_outbox(id,attempts)");
        SetupDB.Q("CREATE TABLE IF NOT EXISTS sync_state(name TEXT PRIMARY KEY,value TEXT NOT NULL)");
        var messageCols=SetupDB.Q("PRAGMA table_info(messages)");
        bool hasGuid=false;
        foreach(DataRow col in messageCols.Rows) if(Convert.ToString(col["name"])=="client_guid") hasGuid=true;
        if(!hasGuid) SetupDB.Q("ALTER TABLE messages ADD COLUMN client_guid TEXT");
        var missing=SetupDB.Q("SELECT id FROM messages WHERE client_guid IS NULL OR client_guid=''");
        foreach(DataRow row in missing.Rows) SetupDB.Q("UPDATE messages SET client_guid=? WHERE id=?",Guid.NewGuid().ToString("D"),Convert.ToString(row["id"]));
        SetupDB.Q("CREATE UNIQUE INDEX IF NOT EXISTS ix_messages_client_guid ON messages(client_guid)");
        SetupDB.Q("INSERT OR IGNORE INTO sync_state(name,value) VALUES('schema_version','1')");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_cases_insert AFTER INSERT ON cases BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('case',CAST(NEW.id AS TEXT),'upsert',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_cases_update AFTER UPDATE ON cases BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('case',CAST(NEW.id AS TEXT),'upsert',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_cases_delete AFTER DELETE ON cases BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('case',CAST(OLD.id AS TEXT),'delete',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_payments_insert AFTER INSERT ON payments BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('payment',CAST(NEW.id AS TEXT),'upsert',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_payments_update AFTER UPDATE ON payments BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('payment',CAST(NEW.id AS TEXT),'upsert',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_payments_delete AFTER DELETE ON payments BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('payment',CAST(OLD.id AS TEXT),'delete',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_messages_insert AFTER INSERT ON messages BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('message',CAST(NEW.id AS TEXT),'upsert',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_messages_update AFTER UPDATE ON messages BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('message',CAST(NEW.id AS TEXT),'upsert',datetime('now')); END");
        SetupDB.Q("CREATE TRIGGER IF NOT EXISTS bp_outbox_messages_delete AFTER DELETE ON messages BEGIN INSERT INTO sync_outbox(entity,local_id,operation,created_at) VALUES('message',CAST(OLD.id AS TEXT),'delete',datetime('now')); END");
    }
}
