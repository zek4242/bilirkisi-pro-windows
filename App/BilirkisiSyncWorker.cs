using System;
using System.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;

/// <summary>
/// Bilirkişi Pro safe outbound sync worker for case/payment records.
/// Message sync is deliberately excluded until UUID/legacy-ID mapping is deployed.
/// </summary>
public sealed class BilirkisiSyncWorker
{
    readonly BilirkisiSyncApi api;
    readonly BilirkisiCloudSession session;
    readonly string sicil;
    readonly int timeout;
    readonly JavaScriptSerializer json=new JavaScriptSerializer();

    public BilirkisiSyncWorker(BilirkisiSyncApi apiClient,BilirkisiCloudSession cloudSession,int timeoutMs)
    {
        if(apiClient==null || cloudSession==null || !cloudSession.IsValid)
            throw new ArgumentException("Geçerli bulut oturumu gerekli.");
        api=apiClient; session=cloudSession; sicil=cloudSession.Sicil; timeout=Math.Max(3000,timeoutMs);
        SetupDB.Q("CREATE TABLE IF NOT EXISTS bp_remote_case_map(remote_id TEXT PRIMARY KEY,local_id TEXT NOT NULL)");
        SetupDB.Q("CREATE TABLE IF NOT EXISTS bp_remote_payment_map(remote_id TEXT PRIMARY KEY,local_id TEXT NOT NULL)");
        SetupDB.Q("CREATE TABLE IF NOT EXISTS bp_remote_message_map(remote_id TEXT PRIMARY KEY,local_id TEXT NOT NULL)");
    }

    public BilirkisiSyncResult PushPending(int maxItems)
    {
        var result=new BilirkisiSyncResult();
        maxItems=Math.Max(1,Math.Min(maxItems,100));
        var pending=SetupDB.Q("SELECT id,entity,local_id,operation FROM sync_outbox ORDER BY id LIMIT ?",maxItems.ToString(CultureInfo.InvariantCulture));
        foreach(DataRow item in pending.Rows)
        {
            string queueId=Convert.ToString(item["id"]);
            string entity=Convert.ToString(item["entity"]);
            string localId=Convert.ToString(item["local_id"]);
            string operation=Convert.ToString(item["operation"]);
            try
            {
                if(entity=="case") PushCase(localId,operation);
                else if(entity=="payment") PushPayment(localId,operation);
                else if(entity=="message") PushMessage(localId,operation);
                else { result.Unsupported++; continue; }
                SetupDB.Q("DELETE FROM sync_outbox WHERE id=?",queueId);
                result.Sent++;
            }
            catch(Exception ex)
            {
                SetupDB.Q("UPDATE sync_outbox SET attempts=attempts+1,last_error=? WHERE id=?",SafeError(ex.Message),queueId);
                result.Failed++;
            }
        }
        return result;
    }

    public BilirkisiSyncResult PullChanges(int maxItems)
    {
        var result=new BilirkisiSyncResult();
        maxItems=Math.Max(1,Math.Min(maxItems,200));
        long cursor=ReadCursor();
        string raw=api.PullChanges(cursor,maxItems,session,timeout);
        var changes=json.Deserialize<List<Dictionary<string,object>>>(raw);
        if(changes==null) return result;

        foreach(var change in changes)
        {
            string entity=Val(change,"entity");
            string entityId=Val(change,"entity_id");
            string operation=Val(change,"operation");
            long changeId=LongVal(change,"change_id");
            try
            {
                if(entity=="case") PullCase(entityId,operation);
                else if(entity=="payment") PullPayment(entityId,operation);
                else if(entity=="message") PullMessage(entityId,operation);
                else { result.Unsupported++; break; }
                SaveCursor(changeId);
                result.Received++;
            }
            catch(Exception ex)
            {
                result.Failed++;
                result.LastError=SafeError(ex.Message);
                break; // Cursor remains before failed row; retry next cycle.
            }
        }
        return result;
    }

    void PullCase(string remoteId,string operation)
    {
        if(operation=="delete")
        {
            var local=SetupDB.Q("SELECT c.id FROM cases c JOIN bp_remote_case_map m ON m.local_id=c.id WHERE m.remote_id=? AND c.owner_sicil=?",remoteId,sicil);
            if(local.Rows.Count==1)
            {
                string localId=Convert.ToString(local.Rows[0][0]);
                SetupDB.Q("DELETE FROM cases WHERE id=? AND owner_sicil=?",localId,sicil);
                SetupDB.Q("DELETE FROM sync_outbox WHERE entity='case' AND local_id=?",localId);
            }
            return;
        }

        string raw=api.Select("bp_cases","select=id,legacy_id,owner_sicil,court,file,received,delivered,expected,note,clerk,prosecutor,clerk_phone,duration_days,deleted_at&owner_sicil=eq."+Q(sicil)+"&id=eq."+Q(remoteId),session,timeout);
        var rows=json.Deserialize<List<Dictionary<string,object>>>(raw);
        if(rows==null || rows.Count!=1) throw new InvalidOperationException("Merkezi dosya kaydı bulunamadı.");
        var r=rows[0];
        string legacy=Val(r,"legacy_id");
        if(String.IsNullOrWhiteSpace(legacy)) throw new InvalidOperationException("Merkezi dosyada yerel eşleştirme numarası yok.");
        if(!String.IsNullOrWhiteSpace(Val(r,"deleted_at")))
        {
            SetupDB.Q("DELETE FROM cases WHERE id=? AND owner_sicil=?",legacy,sicil);
            SetupDB.Q("DELETE FROM sync_outbox WHERE entity='case' AND local_id=?",legacy);
            return;
        }
        string delivered=Val(r,"delivered");
        var exists=SetupDB.Q("SELECT id,owner_sicil FROM cases WHERE id=?",legacy);
        if(exists.Rows.Count==1 && Convert.ToString(exists.Rows[0]["owner_sicil"])!=sicil)
            throw new InvalidOperationException("Yerel kayıt numarası başka bir sicile ait; kayıt üzerine yazılmadı.");
        if(exists.Rows.Count==0)
        {
            SetupDB.Q("INSERT INTO cases(id,court,file,received,delivered,expected,note,clerk,prosecutor,clerk_phone,duration_days,owner_sicil) VALUES(?,?,?,?,NULLIF(?,''),?,?,?,?,?,?,?)",
                legacy,Val(r,"court"),Val(r,"file"),Val(r,"received"),delivered,Val(r,"expected"),Val(r,"note"),Val(r,"clerk"),Val(r,"prosecutor"),Val(r,"clerk_phone"),Val(r,"duration_days"),Val(r,"owner_sicil"));
        }
        else
        {
            SetupDB.Q("UPDATE cases SET owner_sicil=?,court=?,file=?,received=?,delivered=NULLIF(?,''),expected=?,note=?,clerk=?,prosecutor=?,clerk_phone=?,duration_days=? WHERE id=?",
                Val(r,"owner_sicil"),Val(r,"court"),Val(r,"file"),Val(r,"received"),delivered,Val(r,"expected"),Val(r,"note"),Val(r,"clerk"),Val(r,"prosecutor"),Val(r,"clerk_phone"),Val(r,"duration_days"),legacy);
        }
        SetupDB.Q("DELETE FROM sync_outbox WHERE entity='case' AND local_id=?",legacy);
        SetupDB.Q("INSERT OR REPLACE INTO bp_remote_case_map(remote_id,local_id) VALUES(?,?)",remoteId,legacy);
    }

    void PullPayment(string remoteId,string operation)
    {
        if(operation=="delete")
        {
            var map=SetupDB.Q("SELECT m.local_id FROM bp_remote_payment_map m JOIN payments p ON p.id=m.local_id JOIN cases c ON c.id=p.case_id WHERE m.remote_id=? AND c.owner_sicil=?",remoteId,sicil);
            if(map.Rows.Count==1)
            {
                string localId=Convert.ToString(map.Rows[0][0]);
                SetupDB.Q("DELETE FROM payments WHERE id=? AND EXISTS(SELECT 1 FROM cases c WHERE c.id=payments.case_id AND c.owner_sicil=?)",localId,sicil);
                SetupDB.Q("DELETE FROM sync_outbox WHERE entity='payment' AND local_id=?",localId);
                SetupDB.Q("DELETE FROM bp_remote_payment_map WHERE remote_id=?",remoteId);
            }
            return;
        }

        string raw=api.Select("bp_payments","select=id,legacy_id,case_id,paid,amount,note&id=eq."+Q(remoteId),session,timeout);
        var rows=json.Deserialize<List<Dictionary<string,object>>>(raw);
        if(rows==null || rows.Count!=1) throw new InvalidOperationException("Merkezi ödeme kaydı bulunamadı.");
        var r=rows[0];
        string localPaymentId=Val(r,"legacy_id");
        string remoteCaseId=Val(r,"case_id");
        string caseJson=api.Select("bp_cases","select=legacy_id&owner_sicil=eq."+Q(sicil)+"&id=eq."+Q(remoteCaseId),session,timeout);
        var remoteCases=json.Deserialize<List<Dictionary<string,object>>>(caseJson);
        if(remoteCases==null || remoteCases.Count!=1) throw new InvalidOperationException("Ödemenin bağlı olduğu merkezi dosya bulunamadı.");
        string localCaseId=Val(remoteCases[0],"legacy_id");
        if(String.IsNullOrWhiteSpace(localCaseId)) throw new InvalidOperationException("Merkezi dosyanın yerel eşleştirme numarası eksik.");
        var exists=SetupDB.Q("SELECT p.id FROM payments p JOIN cases c ON c.id=p.case_id WHERE p.id=? AND c.owner_sicil=?",localPaymentId,sicil);
        if(exists.Rows.Count==0)
            SetupDB.Q("INSERT INTO payments(id,case_id,paid,amount,note) VALUES(?,?,?,?,?)",localPaymentId,localCaseId,Val(r,"paid"),Val(r,"amount"),Val(r,"note"));
        else
            SetupDB.Q("UPDATE payments SET case_id=?,paid=?,amount=?,note=? WHERE id=? AND EXISTS(SELECT 1 FROM cases c WHERE c.id=payments.case_id AND c.owner_sicil=?)",localCaseId,Val(r,"paid"),Val(r,"amount"),Val(r,"note"),localPaymentId,sicil);
        SetupDB.Q("DELETE FROM sync_outbox WHERE entity='payment' AND local_id=?",localPaymentId);
        SetupDB.Q("INSERT OR REPLACE INTO bp_remote_payment_map(remote_id,local_id) VALUES(?,?)",remoteId,localPaymentId);
    }

    long ReadCursor()
    {
        var t=SetupDB.Q("SELECT value FROM sync_state WHERE name='remote_cursor'");
        long value=0;
        if(t.Rows.Count==1) Int64.TryParse(Convert.ToString(t.Rows[0][0]),out value);
        return Math.Max(0,value);
    }
    void SaveCursor(long value)
    {
        SetupDB.Q("INSERT OR REPLACE INTO sync_state(name,value) VALUES('remote_cursor',?)",value.ToString(CultureInfo.InvariantCulture));
    }
    static string Val(Dictionary<string,object> d,string key)
    {
        object v;
        if(d==null || !d.TryGetValue(key,out v) || v==null) return "";
        return Convert.ToString(v,CultureInfo.InvariantCulture);
    }
    static long LongVal(Dictionary<string,object> d,string key)
    {
        long n;
        return Int64.TryParse(Val(d,key),NumberStyles.Integer,CultureInfo.InvariantCulture,out n)?n:0;
    }

    void PushMessage(string localId,string operation)
    {
        var t=SetupDB.Q("SELECT id,sender_sicil,recipient_sicil,subject,body,created_at,read_at,is_broadcast,client_guid FROM messages WHERE id=?",localId);
        if(operation=="delete")
            throw new NotSupportedException("Mesaj silme için merkezi tombstone/RLS politikası henüz doğrulanmadı; işlem kuyrukta korundu.");
        if(t.Rows.Count!=1) throw new InvalidOperationException("Yerel mesaj kaydı bulunamadı; kuyruk korunuyor.");
        var r=t.Rows[0];
        string sender=Convert.ToString(r["sender_sicil"]);
        if(sender!=sicil)
        {
            string readAt=Convert.ToString(r["read_at"]);
            if(String.IsNullOrWhiteSpace(readAt))
                throw new InvalidOperationException("Alıcı mesaj güncellemesi yalnızca okundu bilgisi içerebilir.");
            api.Update("bp_messages","client_message_id=eq."+Q(Convert.ToString(r["client_guid"]))+"&recipient_sicil=eq."+Q(sicil),
                new { read_at=readAt },session,timeout);
            return;
        }
        var payload=new Dictionary<string,object>();
        payload["client_message_id"]=Convert.ToString(r["client_guid"]);
        payload["legacy_id"]=Int64.Parse(localId,CultureInfo.InvariantCulture);
        payload["sender_sicil"]=sender;
        payload["recipient_sicil"]=Convert.ToString(r["recipient_sicil"]);
        payload["subject"]=Convert.ToString(r["subject"]);
        payload["body"]=Convert.ToString(r["body"]);
        payload["created_at"]=Convert.ToString(r["created_at"]);
        payload["is_broadcast"]=Convert.ToString(r["is_broadcast"])=="1";
        api.UpsertBy("bp_messages","client_message_id",payload,session,timeout);
    }

    void PullMessage(string remoteId,string operation)
    {
        if(operation=="delete")
        {
            var map=SetupDB.Q("SELECT local_id FROM bp_remote_message_map WHERE remote_id=?",remoteId);
            if(map.Rows.Count==1)
            {
                string deletedLocalMessageId=Convert.ToString(map.Rows[0][0]);
                SetupDB.Q("DELETE FROM messages WHERE id=?",deletedLocalMessageId);
                SetupDB.Q("DELETE FROM sync_outbox WHERE entity='message' AND local_id=?",deletedLocalMessageId);
                SetupDB.Q("DELETE FROM bp_remote_message_map WHERE remote_id=?",remoteId);
            }
            return;
        }
        string raw=api.Select("bp_messages","select=id,legacy_id,client_message_id,sender_sicil,recipient_sicil,subject,body,created_at,read_at,is_broadcast,deleted_at&id=eq."+Q(remoteId),session,timeout);
        var rows=json.Deserialize<List<Dictionary<string,object>>>(raw);
        if(rows==null || rows.Count!=1) throw new InvalidOperationException("Merkezi mesaj bulunamadı veya erişim izni yok.");
        var r=rows[0];
        if(!String.IsNullOrEmpty(Val(r,"deleted_at"))) return;
        string guid=Val(r,"client_message_id");
        var existing=SetupDB.Q("SELECT id FROM messages WHERE client_guid=?",guid);
        string localId;
        if(existing.Rows.Count==1)
        {
            localId=Convert.ToString(existing.Rows[0][0]);
            // Never overwrite locally composed message body from a remote echo.
            // Read state is monotonic: an empty/stale remote echo must never
            // turn a locally read message back into unread. Only apply a real
            // remote read timestamp, and only while the local row is still unread.
            string remoteReadAt=Val(r,"read_at");
            if(!String.IsNullOrWhiteSpace(remoteReadAt))
                SetupDB.Q("UPDATE messages SET read_at=? WHERE id=? AND recipient_sicil=? AND (read_at IS NULL OR read_at='')",
                    remoteReadAt,localId,sicil);
        }
        else
        {
            SetupDB.Q("INSERT INTO messages(sender_sicil,recipient_sicil,subject,body,created_at,read_at,is_broadcast,client_guid) VALUES(?,?,?,?,?,?,?,?)",
                Val(r,"sender_sicil"),Val(r,"recipient_sicil"),Val(r,"subject"),Val(r,"body"),Val(r,"created_at"),Val(r,"read_at"),Val(r,"is_broadcast")=="true"?"1":"0",guid);
            var inserted=SetupDB.Q("SELECT id FROM messages WHERE client_guid=?",guid);
            localId=Convert.ToString(inserted.Rows[0][0]);
        }
        SetupDB.Q("DELETE FROM sync_outbox WHERE entity='message' AND local_id=?",localId);
        SetupDB.Q("INSERT OR REPLACE INTO bp_remote_message_map(remote_id,local_id) VALUES(?,?)",remoteId,localId);
    }

    void PushCase(string localId,string operation)
    {
        if(operation=="delete")
        {
            // Soft-delete remote row by its stable owner+legacy id.
            api.Update("bp_cases","owner_sicil=eq."+Q(sicil)+"&legacy_id=eq."+Q(localId),
                new { deleted_at=DateTime.UtcNow.ToString("o",CultureInfo.InvariantCulture) },session,timeout);
            return;
        }
        var t=SetupDB.Q("SELECT id,court,file,received,delivered,expected,note,clerk,prosecutor,clerk_phone,duration_days,owner_sicil FROM cases WHERE id=? AND owner_sicil=?",localId,sicil);
        if(t.Rows.Count!=1) throw new InvalidOperationException("Yerel kayıt bulunamadı; kuyruk korunuyor.");
        var r=t.Rows[0];
        var payload=new Dictionary<string,object>();
        payload["owner_sicil"]=Convert.ToString(r["owner_sicil"]);
        payload["legacy_id"]=Int64.Parse(localId,CultureInfo.InvariantCulture);
        payload["court"]=Convert.ToString(r["court"]);
        payload["file"]=Convert.ToString(r["file"]);
        payload["received"]=Convert.ToString(r["received"]);
        string delivered=Convert.ToString(r["delivered"]);
        payload["delivered"]=String.IsNullOrWhiteSpace(delivered)?null:(object)delivered;
        payload["expected"]=Int64.Parse(Convert.ToString(r["expected"]),CultureInfo.InvariantCulture);
        payload["note"]=Convert.ToString(r["note"]);
        payload["clerk"]=Convert.ToString(r["clerk"]);
        payload["prosecutor"]=Convert.ToString(r["prosecutor"]);
        payload["clerk_phone"]=Convert.ToString(r["clerk_phone"]);
        payload["duration_days"]=Int32.Parse(Convert.ToString(r["duration_days"]),CultureInfo.InvariantCulture);
        api.UpsertBy("bp_cases","owner_sicil,legacy_id",payload,session,timeout);
    }

    void PushPayment(string localId,string operation)
    {
        var t=SetupDB.Q("SELECT p.id,p.case_id,p.paid,p.amount,p.note FROM payments p JOIN cases c ON c.id=p.case_id WHERE p.id=? AND c.owner_sicil=?",localId,sicil);
        if(operation=="delete")
            throw new NotSupportedException("Ödeme silme için merkezi tombstone protokolü henüz uygulanmadı; işlem kuyrukta korundu.");
        if(t.Rows.Count!=1) throw new InvalidOperationException("Yerel ödeme kaydı bulunamadı; kuyruk korunuyor.");
        var r=t.Rows[0];
        string localCaseId=Convert.ToString(r["case_id"]);
        var caseRow=SetupDB.Q("SELECT court,file FROM cases WHERE id=? AND owner_sicil=?",localCaseId,sicil);
        if(caseRow.Rows.Count!=1) throw new InvalidOperationException("Ödeme dosyası yerelde bulunamadı.");
        string caseJson=api.Select("bp_cases","select=id&owner_sicil=eq."+Q(sicil)+"&legacy_id=eq."+Q(localCaseId),session,timeout);
        var caseRows=json.Deserialize<List<Dictionary<string,object>>>(caseJson);
        if(caseRows==null || caseRows.Count!=1) throw new InvalidOperationException("Ödemenin merkezi dosya eşlemesi bulunamadı.");
        string remoteCaseId=Convert.ToString(caseRows[0]["id"]);
        var payload=new Dictionary<string,object>();
        payload["case_id"]=Int64.Parse(remoteCaseId,CultureInfo.InvariantCulture);
        payload["legacy_id"]=Int64.Parse(localId,CultureInfo.InvariantCulture);
        payload["paid"]=Convert.ToString(r["paid"]);
        payload["amount"]=Int64.Parse(Convert.ToString(r["amount"]),CultureInfo.InvariantCulture);
        payload["note"]=Convert.ToString(r["note"]);
        api.UpsertBy("bp_payments","case_id,legacy_id",payload,session,timeout);
    }

    static string Q(string value){return Uri.EscapeDataString(value??"");}
    static string SafeError(string value){if(value==null)return "Unknown";value=value.Replace("\r"," ").Replace("\n"," ");return value.Length>350?value.Substring(0,350):value;}
}

public sealed class BilirkisiSyncResult
{
    public int Sent { get; internal set; }
    public int Failed { get; internal set; }
    public int Unsupported { get; internal set; }
    public int Received { get; internal set; }
    public string LastError { get; internal set; }
}
