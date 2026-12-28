using System;
using System.IO;
using System.Net;
using System.Text;
using System.Security.Cryptography;
using System.Net.Security;
using System.Web.Script.Serialization;
using System.Collections.Generic;

/// <summary>
/// Bilirkişi Pro sicil tabanlı bulut oturumu.
/// Sicil/parola yalnızca sicil-login Edge Function'a gönderilir.
/// Oturum DPAPI CurrentUser ile şifrelenerek yerel Windows profiline bağlanır.
/// </summary>
public sealed class BilirkisiCloudSession
{
    public string UserId { get; private set; }
    public string Sicil { get; private set; }
    public string AccessToken { get; private set; }
    public string RefreshToken { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public bool IsValid { get { return !String.IsNullOrEmpty(AccessToken) && ExpiresAtUtc > DateTime.UtcNow.AddMinutes(1); } }

    internal BilirkisiCloudSession(string userId,string sicil,string access,string refresh,int expiresIn)
    {
        UserId=userId; Sicil=sicil; AccessToken=access; RefreshToken=refresh;
        ExpiresAtUtc=DateTime.UtcNow.AddSeconds(Math.Max(60,expiresIn));
    }

    internal BilirkisiCloudSession(string userId,string sicil,string access,string refresh,DateTime expires)
    {
        UserId=userId; Sicil=sicil; AccessToken=access; RefreshToken=refresh; ExpiresAtUtc=expires;
    }
}

public sealed class BilirkisiCloudProfile
{
    public string Sicil { get; private set; }
    public string Role { get; private set; }
    public BilirkisiCloudProfile(string sicil,string role){Sicil=sicil;Role=role;}
}

public sealed class BilirkisiCloudClient
{
    readonly SupabaseClient config;
    readonly JavaScriptSerializer json = new JavaScriptSerializer();
    const string FunctionName = "sicil-login";
    public BilirkisiCloudClient(SupabaseClient cfg)
    {
        // Windows/.NET Framework cihazlarında TLS 1.2 açıkça etkinleştirilir.
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        if(cfg==null || !cfg.IsConfigured) throw new ArgumentException("Bulut ayarları eksik.");
        config=cfg;
    }

    static InvalidOperationException CloudHttpError(string stage, WebException ex)
    {
        var response = ex.Response as HttpWebResponse;
        string status = response == null ? ex.Status.ToString() : ((int)response.StatusCode) + " " + response.StatusCode;
        string body = "";
        try { if (response != null) using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8)) body = reader.ReadToEnd(); } catch { }
        if (body.Length > 1200) body = body.Substring(0, 1200);
        string detail = stage + " başarısız (" + status + ")." + (String.IsNullOrWhiteSpace(body) ? "" : " Sunucu yanıtı: " + body);
        try {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Bilirki PRO");
            Directory.CreateDirectory(dir);
            // Teknik ayrıntılar yalnızca yerel tanılama günlüğünde tutulur.
            File.AppendAllText(Path.Combine(dir, "Bulut-Giris.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + detail + Environment.NewLine, Encoding.UTF8);
        } catch { }
        string userMessage = response != null && (int)response.StatusCode == 401
            ? "Sicil numarası veya şifre hatalı."
            : response != null && (int)response.StatusCode == 403
                ? "Bu hesaba erişim izni yok. Yöneticiyle iletişime geçin."
                : response != null && (int)response.StatusCode >= 500
                    ? "Sunucuya şu anda ulaşılamıyor. Lütfen tekrar deneyin."
                    : "Bulut hesabı doğrulanamadı. Lütfen tekrar deneyin.";
        return new InvalidOperationException(userMessage, ex);
    }

    public BilirkisiCloudSession SignIn(string sicil,string password,int timeoutMs)
    {
        if(String.IsNullOrWhiteSpace(sicil) || String.IsNullOrEmpty(password))
            throw new ArgumentException("Sicil ve parola zorunludur.");
        if(sicil.Length<3 || sicil.Length>12) throw new ArgumentException("Sicil biçimi geçersiz.");
        for(int i=0;i<sicil.Length;i++) if(sicil[i]<'0'||sicil[i]>'9') throw new ArgumentException("Sicil yalnızca rakam içermelidir.");
        var body=json.Serialize(new { sicil=sicil, password=password });
        var data=Post(config.ProjectUrl+"/functions/v1/"+FunctionName,body,null,timeoutMs);
        string access=Get(data,"access_token"), refresh=Get(data,"refresh_token");
        string user=GetNested(data,"user","id");
        int expires=GetInt(data,"expires_in",3600);
        if(String.IsNullOrEmpty(access)||String.IsNullOrEmpty(refresh)||String.IsNullOrEmpty(user))
            throw new InvalidOperationException("Bulut oturum yanıtı eksik.");
        return new BilirkisiCloudSession(user,sicil,access,refresh,expires);
    }

    public BilirkisiCloudProfile GetMyProfile(BilirkisiCloudSession session,int timeoutMs)
    {
        if(session==null || !session.IsValid) throw new InvalidOperationException("Bulut oturumu geçersiz.");
        string url=config.ProjectUrl+"/rest/v1/bp_user_links?select=sicil,role,active&user_id=eq."+Uri.EscapeDataString(session.UserId);
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.Method="GET"; req.Accept="application/json";
        req.Headers["apikey"]=config.AnonKey;
        req.Headers["Authorization"]="Bearer "+session.AccessToken;
        req.Timeout=Math.Max(1000,timeoutMs); req.ReadWriteTimeout=req.Timeout;
        try
        {
        using(var response=(HttpWebResponse)req.GetResponse())
        using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8))
        {
            var rows=json.Deserialize<List<Dictionary<string,object>>>(reader.ReadToEnd());
            if(rows==null || rows.Count!=1) throw new InvalidOperationException("Sicil bulut hesabıyla eşleşmiyor.");
            var row=rows[0];
            string sicil=Get(row,"sicil"), role=Get(row,"role"), active=Get(row,"active");
            if(sicil!=session.Sicil || !(active=="true" || active=="True"))
                throw new InvalidOperationException("Bulut hesabı pasif veya sicil eşleşmesi hatalı.");
            if(role!="user" && role!="admin" && role!="proadmin")
                throw new InvalidOperationException("Bulut rolü geçersiz.");
            return new BilirkisiCloudProfile(sicil,role);
        }
        }
        catch(WebException ex) { throw CloudHttpError("Bulut sicil/rol profili okuma", ex); }
    }

    public BilirkisiCloudSession Refresh(BilirkisiCloudSession current,int timeoutMs)
    {
        if(current==null || String.IsNullOrEmpty(current.RefreshToken))
            throw new InvalidOperationException("Yenilenecek oturum bulunamadı.");
        var data=Post(config.ProjectUrl+"/auth/v1/token?grant_type=refresh_token",
            json.Serialize(new { refresh_token=current.RefreshToken }),null,timeoutMs);
        string access=Get(data,"access_token"), refresh=Get(data,"refresh_token");
        string user=GetNested(data,"user","id");
        if(String.IsNullOrEmpty(access)||String.IsNullOrEmpty(refresh)||String.IsNullOrEmpty(user))
            throw new InvalidOperationException("Oturum yenileme yanıtı eksik.");
        return new BilirkisiCloudSession(user,current.Sicil,access,refresh,GetInt(data,"expires_in",3600));
    }

    public BilirkisiCloudSession RestoreSession(int timeoutMs)
    {
        var saved=BilirkisiCloudSessionStore.Load();
        if(saved==null) return null;
        if(!saved.IsValid)
        {
            saved=Refresh(saved,timeoutMs);
            BilirkisiCloudSessionStore.Save(saved);
        }
        // Validate current server-side profile on every restoration.
        GetMyProfile(saved,timeoutMs);
        return saved;
    }

    public string GetAuthenticated(string relativePath,BilirkisiCloudSession session,int timeoutMs)
    {
        if(session==null || !session.IsValid) throw new InvalidOperationException("Bulut oturumu geçersiz veya süresi dolmuş.");
        if(String.IsNullOrWhiteSpace(relativePath) || relativePath.StartsWith("http",StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Yalnızca göreli API yolu kullanılabilir.");
        var req=(HttpWebRequest)WebRequest.Create(config.ProjectUrl+relativePath);
        req.Method="GET"; req.Accept="application/json";
        req.Headers["apikey"]=config.AnonKey;
        req.Headers["Authorization"]="Bearer "+session.AccessToken;
        req.Timeout=Math.Max(1000,timeoutMs); req.ReadWriteTimeout=req.Timeout;
        using(var response=(HttpWebResponse)req.GetResponse())
        using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8))
            return reader.ReadToEnd();
    }

    static Dictionary<string,object> Post(string url,string body,string bearer,int timeoutMs)
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        var cfg=SupabaseClient.Load();
        byte[] bytes=Encoding.UTF8.GetBytes(body);
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.Method="POST"; req.ContentType="application/json"; req.Accept="application/json";
        req.Headers["apikey"]=cfg.AnonKey;
        if(!String.IsNullOrEmpty(bearer)) req.Headers["Authorization"]="Bearer "+bearer;
        req.Timeout=Math.Max(1000,timeoutMs); req.ReadWriteTimeout=req.Timeout; req.ContentLength=bytes.Length;
        using(var stream=req.GetRequestStream()) stream.Write(bytes,0,bytes.Length);
        try
        {
            using(var response=(HttpWebResponse)req.GetResponse())
            using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8))
                return new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(reader.ReadToEnd());
        }
        catch(WebException ex) { throw CloudHttpError("Sicil giriş servisi", ex); }
    }

    static string Get(Dictionary<string,object> d,string key)
    { object v; return d!=null && d.TryGetValue(key,out v) && v!=null ? Convert.ToString(v) : ""; }
    static string GetNested(Dictionary<string,object> d,string key,string child)
    { object v; if(d==null||!d.TryGetValue(key,out v))return ""; var n=v as Dictionary<string,object>;return Get(n,child); }
    static int GetInt(Dictionary<string,object> d,string key,int fallback)
    { int n; return Int32.TryParse(Get(d,key),out n)?n:fallback; }
}

public static class BilirkisiCloudSessionStore
{
    static readonly byte[] Entropy=Encoding.UTF8.GetBytes("BilirkişiPro.CloudSession.v1");
    static string PathName
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Bilirkişi Pro","cloud-session.bin"); }
    }
    public static void Save(BilirkisiCloudSession s)
    {
        if(s==null) throw new ArgumentNullException("s");
        Directory.CreateDirectory(Path.GetDirectoryName(PathName));
        var j=new JavaScriptSerializer();
        string payload=j.Serialize(new { user=s.UserId,sicil=s.Sicil,access=s.AccessToken,refresh=s.RefreshToken,expires=s.ExpiresAtUtc.ToString("o") });
        byte[] raw=Encoding.UTF8.GetBytes(payload);
        byte[] protectedBytes=ProtectedData.Protect(raw,Entropy,DataProtectionScope.CurrentUser);
        File.WriteAllBytes(PathName,protectedBytes);
    }
    public static BilirkisiCloudSession Load()
    {
        if(!File.Exists(PathName)) return null;
        try
        {
            byte[] raw=ProtectedData.Unprotect(File.ReadAllBytes(PathName),Entropy,DataProtectionScope.CurrentUser);
            var d=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(Encoding.UTF8.GetString(raw));
            DateTime expires;
            if(!DateTime.TryParse(Get(d,"expires"),null,System.Globalization.DateTimeStyles.RoundtripKind,out expires)) return null;
            var s=new BilirkisiCloudSession(Get(d,"user"),Get(d,"sicil"),Get(d,"access"),Get(d,"refresh"),expires);
            return s;
        }
        catch { return null; }
    }
    public static void Clear()
    {
        try { if(File.Exists(PathName)) File.Delete(PathName); } catch {}
    }
    static string Get(Dictionary<string,object> d,string key)
    { object v; return d!=null && d.TryGetValue(key,out v) && v!=null ? Convert.ToString(v) : ""; }
}
