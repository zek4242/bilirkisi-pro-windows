using System;
using System.IO;
using System.Net;
using System.Text;

/// <summary>
/// BİLİRKİŞİ PRO bulut bağlantı katmanı.
/// Supabase URL ve anon key uygulama kaynak koduna gömülmez.
/// Yapılandırma dosyası: %AppData%\BİLİRKİŞİ PRO\supabase.ini
/// </summary>
public sealed class SupabaseClient
{
    // Bilirkişi Pro public client configuration. Publishable keys are designed
    // for client use; all authorization must still be enforced by RLS.
    private const string DefaultProjectUrl = "https://dghbtucsyygbhyronnzj.supabase.co";
    private const string DefaultPublishableKey = "sb_publishable_Qji_96f7IGR4_-sLBFA2Lg_bxaGyScd";

    public string ProjectUrl { get; private set; }
    public string AnonKey { get; private set; }

    public bool IsConfigured
    {
        get { return !String.IsNullOrWhiteSpace(ProjectUrl) &&
                     !String.IsNullOrWhiteSpace(AnonKey); }
    }

    private SupabaseClient(string url, string key)
    {
        ProjectUrl = (url ?? "").Trim().TrimEnd('/');
        AnonKey = (key ?? "").Trim();
    }

    public static string ConfigPath
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "BİLİRKİŞİ PRO");
            return Path.Combine(dir, "supabase.ini");
        }
    }

    public static SupabaseClient Load()
    {
        string url = "", key = "";
        string path = ConfigPath;
        if (File.Exists(path))
        {
            foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                    continue;
                int ix = line.IndexOf('=');
                if (ix <= 0) continue;
                string name = line.Substring(0, ix).Trim().ToLowerInvariant();
                string value = line.Substring(ix + 1).Trim();
                if (name == "project_url") url = value;
                if (name == "anon_key") key = value;
            }
        }
        // Built-in defaults remove the need for users to configure cloud settings.
        // A local config file can override these values for staging or future migration.
        if (String.IsNullOrWhiteSpace(url)) url = DefaultProjectUrl;
        if (String.IsNullOrWhiteSpace(key)) key = DefaultPublishableKey;
        return new SupabaseClient(url, key);
    }

    public static void SavePublicConfiguration(string projectUrl, string anonKey)
    {
        Uri parsed;
        if (!Uri.TryCreate(projectUrl, UriKind.Absolute, out parsed) ||
            parsed.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException("Supabase proje adresi HTTPS olmalıdır.");
        if (String.IsNullOrWhiteSpace(anonKey))
            throw new ArgumentException("Supabase anon key boş olamaz.");

        string path = ConfigPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path,
            "# Supabase public client configuration; protect data with RLS.\r\n" +
            "project_url=" + parsed.ToString().TrimEnd('/') + "\r\n" +
            "anon_key=" + anonKey.Trim() + "\r\n",
            new UTF8Encoding(false));
    }

    /// <summary>REST gateway'e erişimi sınar. Tablo verisi okumaz/yazmaz.</summary>
    public string TestConnection(int timeoutMilliseconds)
    {
        if (!IsConfigured)
            return "NOT_CONFIGURED";
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(
            ProjectUrl + "/rest/v1/");
        request.Method = "GET";
        request.Accept = "application/openapi+json";
        request.Headers["apikey"] = AnonKey;
        request.Headers["Authorization"] = "Bearer " + AnonKey;
        request.Timeout = timeoutMilliseconds < 1000 ? 1000 : timeoutMilliseconds;
        request.ReadWriteTimeout = request.Timeout;
        try
        {
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                int code = (int)response.StatusCode;
                return code >= 200 && code < 300 ? "CONNECTED" : "HTTP_" + code;
            }
        }
        catch (WebException ex)
        {
            HttpWebResponse response = ex.Response as HttpWebResponse;
            if (response != null)
                return "HTTP_" + (int)response.StatusCode;
            if (ex.Status == WebExceptionStatus.Timeout) return "TIMEOUT";
            return "NETWORK_ERROR";
        }
        catch
        {
            return "CONFIG_OR_REQUEST_ERROR";
        }
    }
}
