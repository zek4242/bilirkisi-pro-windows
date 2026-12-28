using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

/// <summary>
/// Supabase Auth password sign-in.
/// This class never stores the user's password or tokens on disk.
/// </summary>
public sealed class SupabaseAuthResult
{
    public bool Success { get; internal set; }
    public string UserId { get; internal set; }
    public string AccessToken { get; internal set; }
    public string RefreshToken { get; internal set; }
    public string ErrorCode { get; internal set; }
    public string Message { get; internal set; }
}

public sealed class SupabaseAuthClient
{
    private readonly SupabaseClient config;

    public SupabaseAuthClient(SupabaseClient configuration)
    {
        if (configuration == null || !configuration.IsConfigured)
            throw new ArgumentException("Supabase yapılandırması eksik.");
        config = configuration;
    }

    public SupabaseAuthResult SignInWithPassword(string email, string password, int timeoutMs)
    {
        SupabaseAuthResult result = new SupabaseAuthResult();
        if (String.IsNullOrWhiteSpace(email) || String.IsNullOrEmpty(password))
        {
            result.ErrorCode = "MISSING_CREDENTIALS";
            result.Message = "E-posta ve parola gereklidir.";
            return result;
        }

        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string payload = serializer.Serialize(new {
                email = email.Trim(),
                password = password
            });
            byte[] bytes = Encoding.UTF8.GetBytes(payload);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(
                config.ProjectUrl + "/auth/v1/token?grant_type=password");
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Headers["apikey"] = config.AnonKey;
            request.Timeout = timeoutMs < 1000 ? 1000 : timeoutMs;
            request.ReadWriteTimeout = request.Timeout;
            request.ContentLength = bytes.Length;
            using (Stream stream = request.GetRequestStream())
                stream.Write(bytes, 0, bytes.Length);

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                var data = serializer.DeserializeObject(reader.ReadToEnd())
                    as System.Collections.Generic.Dictionary<string, object>;
                if (data == null)
                {
                    result.ErrorCode = "INVALID_RESPONSE";
                    result.Message = "Sunucudan geçersiz yanıt alındı.";
                    return result;
                }
                object token, refresh, userObject;
                if (!data.TryGetValue("access_token", out token) ||
                    !data.TryGetValue("refresh_token", out refresh) ||
                    !data.TryGetValue("user", out userObject))
                {
                    result.ErrorCode = "AUTH_RESPONSE_INCOMPLETE";
                    result.Message = "Giriş yanıtında oturum bilgileri eksik.";
                    return result;
                }
                var user = userObject as System.Collections.Generic.Dictionary<string, object>;
                object id;
                if (user == null || !user.TryGetValue("id", out id))
                {
                    result.ErrorCode = "USER_ID_MISSING";
                    result.Message = "Kimlik yanıtında kullanıcı kimliği bulunamadı.";
                    return result;
                }
                result.Success = true;
                result.UserId = Convert.ToString(id);
                result.AccessToken = Convert.ToString(token);
                result.RefreshToken = Convert.ToString(refresh);
                result.Message = "Giriş başarılı.";
                return result;
            }
        }
        catch (WebException ex)
        {
            HttpWebResponse response = ex.Response as HttpWebResponse;
            if (response != null)
            {
                result.ErrorCode = "AUTH_HTTP_" + (int)response.StatusCode;
                result.Message = "Kimlik doğrulama başarısız. Bilgileri ve Supabase Auth ayarlarını kontrol edin.";
            }
            else
            {
                result.ErrorCode = ex.Status == WebExceptionStatus.Timeout ? "TIMEOUT" : "NETWORK_ERROR";
                result.Message = "Supabase sunucusuna ulaşılamadı.";
            }
            return result;
        }
        catch
        {
            result.ErrorCode = "AUTH_REQUEST_ERROR";
            result.Message = "Kimlik doğrulama isteği tamamlanamadı.";
            return result;
        }
    }
}
