using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ServiceLib.Common;
using ServiceLib.Handler;

namespace ServiceLib.Services;

public sealed class NetForgeSession
{
    public string Email { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Plan { get; set; } = "No Active Plan";
    public string OrderStatus { get; set; } = "none";
    public string OrderId { get; set; } = string.Empty;
}

public sealed class NetForgeAuthService
{
    public static NetForgeAuthService Instance { get; } = new();

    private const string SupabaseUrl = "https://plerynoczfgcvdandglh.supabase.co";
    private const string SupabaseAnonKey = "sb_publishable_y69niS_-SXlIfQexN_8BeQ_zIOnjWgm";

    public const string DefaultRealityNodeUri =
        "vless://2111c9df-6173-4dbc-b8da-e465699af4ea@132.226.190.34:443?encryption=none&fp=chrome&pbk=xq6jnApWg7LTgidFMl1lmQmVpVpvjStWTQkWcmIGI0o&pqv=Qz5R-FkLNYnEbkywQJpJkXQRgAQM9-gSZaJpBL5p2H2gGryUtwrqdvtg3xbudSH6FC7LjlcNn7v-zYzQboFWkdmPww48g37DbXawgK4FkSpn_MIXZE4WQnbjZ2gE4zLwUfL3AnFPcGMVi3Fvvo7aUb3Zmlu1n-tgbs9aTLe69DzLcXb-z9PKzy7Lm_iklySZF5h2YY5F85jusELe6JeQJhleWaPBG38MHjLkSm5JcOAbXJTTl-zLF3AHuuAsd3EdrXxirjrguzxLGoLvjQ8rXXLTPrBw9d-7VT0UdWe3ek8KWkUXGLUWbUcSc_p7yKSYvR_v9HjhqYp_MHcb5WGLV9Ro1erzm3J4zVuBuuvNsfemWZRGQw4BxHtdh9LJNz1CPT4DFz9Agl4HB3SYAP7g5V258HBqE3SOUTwSeRnxzewtrBGLZSrmwZ78GB7YapDavzPtEJROj1QJP9cWIfHYTlur408-pYDAo928EpN7nK12UPEf2eONXyLHrjgoB9QA4CzDe3aZMOvz3GQIIR8JfvprIl9MQMQ4Le09VEZHHPDc9MM--TCexHuw91jkP3Z0dF_neSIVT2u08tpZufR9rvv57nl3JGsiOVqdhJB2i7dHHL1GhEPWKnljY1I_FiCTCeRp9tnmzhup5VSeSUmrWv6TrFQgRCWQ0kwcEZmKvTwlpoVETTJd9BIQFjTxYLFS2aIGGN1JjxiwIRQmB0JbGkD379gGDxIofW3WGZhTMRS0xYSCpYEYExhCXTLYS9vTTDvAOWlYqY2sUK0cfQxzG2ZD4Hl0BY6Fmv8X9R7qcJWfcKcxhFC5C_va2phZ_ChT_pSFzcfRM8RkOGvWBfvMbg19g864_mWuxG266FENi8LG9jFzGFCPBr9YWJcwBUmCqg56Z_L2-bBU5h4FyG5FbOuakLVDq4yUx3zRnzRmjah4g_KuWvhvsYRMgN3o_F9mcSn1syp9ct6uUYSuV0YgwOs6JSFjJUEVvmn7C5f8M4vQDo5U1UeKvQQpCDRPbuZINoAOYz43GgMsTJRUZM9sO1vC9iMs0qjbMLf4XaPp2cz-2KETNFWyY82EyGAZJkqqXgtG870A_GnRTbiYZyZqLKqE36Gjj9agiiJvCkC2RE0FpeS1O4xeUH1YzE0IiNU0yhMC7MXICm5ThKSUdBGGwswQH-NV8-5uErjbd7oeds3G2KKJBWi460tBZ2_XXxrgjhLFvqbJ_olc2-Nvdcy1IvkwSJ5vCQwKLvM9ArONb_DumGuuNEh_lctTc0JG5PD4_HsLD6k2wk9V8K2YbgElFFFojVy77WS5gNZrTnCDyuZWRpgyj7TdIs9C-JmO3HvjYPawpSPtxBDh_DgHI68R6PrVGk58xL24c2hkwzJpLjr3EueIFRcLBUjfGhRxOYer03lKnBi98xjBE77oOiQcEyDfXeyrnXLvbzLgZ2dak0JEYkpocPRVSD3TPvHiy3iGWL5ZZ0dmHnY6vYrwrHoz7rSjz1bd_GTp8-LH9_cq1mdDS6kRn4_hXjbdf3HHWd7N6PyETpdyks4ZoyKt14kuyUhExA2H6G-sRk6Ji80y3XvUK95M2M_CzHNdJT06uxyl-SBv02DAkkl5aOXRkal7wvNlUuQUM-Egrioj4Zy99BSjf145uHeV30jbRiSHOnsDO5lQl8LpFmJnS2OlqyUHgObu3Uin6gcKUoW6w4HnhZOoyjcqgopkVNyk-pkDw7LU4a3fJA4x305kA9N7B_jSAoCvrRKGN3_AazoaO9aqxn7A_xxZM3BVlmkencB8pHak3nh5aq1q-yN_BLbPYnZhpW6LcAkI10qyK9aJ0X5YVBAdbz1p9hBwU7VOXzt4miF0H0U05SG_PTadOc8w5cI9TJZ-Ops_Wrgu8YYlvkK6hFEhNdkEoilXDxCJT4md2IKYlbyWeIehq797eO933jPiDK5WIC2qE2pyrlhhKQVSb7FPmR0TZkBHlLMmxUjej7kx5fCr0NZv2ij1HAWlJzukuqY-RvfERtLQYujPDjb0S2kzcoZBcbGiK_6X0JcsT0pScwAKmh1gtPYnq7fqjDZPi42acdR1K8ENSVdSKbLtpl3fuQ2HKFrc9nokW802rFtTHw4G1B9NOKPTXHoGETgfFTt7d6az_42v9IrhMpqtGFZLSbDfgdBfmyTb7EkklxmFhrJzd2UAxrJx-aj2BsgK8MM41Ob8b72jiV-sAyJVJR_oC657MWUf1kf6MnDzdruH_WTs2WcnKc-YNgyVh7I5KoRNKAVyskiOE_wzxasz3hjo5RB9G4H0Zlch2TeKLWSQW_2RJAEFF3mnmxZAk1-kx1jRLZQIrre4tJBnEAGC0914i-mszB3ZoxThr9G69f6ZL4FziQKwonLWFjN6nga8JQpA2Ip2QU6z1HOiSlaCgDfeokLghQdnVsv3YXdsvl7988Sq9nkTuWLKyQlipFjwu4NIVVyQnYGpjdKoS99VNWqmAxnLR5gH-pDWeDj1YTlasIT94Xg1gntGSHqMzMOVJT1a-xtJ0NgtpJrMXYnLz3wirSL3tz3DebA8NxnRuV-fmqDOl7-RSPRfUO8whs9go43wAaWusn7UxBzMqbDmAQk&security=reality&sid=249383640426e1&sni=int-optimizely.zoom.com&spx=%2Ff0574fb4711de8b&support-x25519mlkem768=true&type=tcp#Zoom%20Reality-NetForge";

    private readonly HttpClient _http;
    public NetForgeSession? CurrentSession { get; private set; }

    private NetForgeAuthService()
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        _http.DefaultRequestHeaders.Add("apikey", SupabaseAnonKey);
    }

    private static string SessionFilePath => Utils.GetConfigPath("netforge_session.json");

    public NetForgeSession? LoadSession()
    {
        try
        {
            if (!File.Exists(SessionFilePath))
            {
                return null;
            }
            var json = File.ReadAllText(SessionFilePath);
            CurrentSession = JsonSerializer.Deserialize<NetForgeSession>(json);
            return CurrentSession;
        }
        catch
        {
            return null;
        }
    }

    public void SaveSession(NetForgeSession session)
    {
        CurrentSession = session;
        var json = JsonSerializer.Serialize(session, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SessionFilePath, json);
    }

    public void ClearSession()
    {
        CurrentSession = null;
        if (File.Exists(SessionFilePath))
        {
            File.Delete(SessionFilePath);
        }
    }

    public async Task<(NetForgeSession? Session, string Error)> SignInAsync(string email, string password)
    {
        email = email.Trim();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (null, "Please enter both email and password.");
        }

        try
        {
            var payload = JsonSerializer.Serialize(new { email, password });
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync($"{SupabaseUrl}/auth/v1/token?grant_type=password", content);
            var body = await resp.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (!resp.IsSuccessStatusCode)
            {
                var err = root.TryGetProperty("msg", out var m) ? m.GetString()
                        : root.TryGetProperty("error_description", out var ed) ? ed.GetString()
                        : $"Sign in failed ({(int)resp.StatusCode})";
                return (null, err ?? "Authentication failed.");
            }

            var session = new NetForgeSession
            {
                Email = email,
                AccessToken = root.TryGetProperty("access_token", out var at) ? at.GetString() ?? "" : "",
                RefreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() ?? "" : "",
                UserId = root.TryGetProperty("user", out var u) && u.TryGetProperty("id", out var uid)
                    ? uid.GetString() ?? ""
                    : ""
            };

            await SyncOrderStatusAsync(session);
            SaveSession(session);
            return (session, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Network error: {ex.Message}");
        }
    }

    public async Task<(NetForgeSession? Session, string Error)> SignUpAsync(string email, string password)
    {
        email = email.Trim();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (null, "Please enter both email and password.");
        }

        try
        {
            var payload = JsonSerializer.Serialize(new { email, password });
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync($"{SupabaseUrl}/auth/v1/signup", content);
            var body = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                return (null, $"Registration failed: {body}");
            }

            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("access_token", out var at) || string.IsNullOrEmpty(at.GetString()))
            {
                return (null, "Account created! Please verify your email link, then click Sign In.");
            }

            var session = new NetForgeSession
            {
                Email = email,
                AccessToken = at.GetString() ?? "",
            };
            await SyncOrderStatusAsync(session);
            SaveSession(session);
            return (session, string.Empty);
        }
        catch (Exception ex)
        {
            return (null, $"Network error: {ex.Message}");
        }
    }

    public async Task SyncOrderStatusAsync(NetForgeSession session)
    {
        try
        {
            var encoded = Uri.EscapeDataString(session.Email);
            using var req = new HttpRequestMessage(
                HttpMethod.Get,
                $"{SupabaseUrl}/rest/v1/orders?user_email=eq.{encoded}&order=created_at.desc&limit=1");
            if (!string.IsNullOrEmpty(session.AccessToken))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
            }

            using var resp = await _http.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                return;
            }

            var body = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            {
                session.OrderStatus = "none";
                session.Plan = "No Active Plan";
                return;
            }

            var row = doc.RootElement[0];
            session.OrderStatus = row.TryGetProperty("status", out var st) ? (st.GetString() ?? "none").ToLowerInvariant() : "none";
            session.OrderId = row.TryGetProperty("order_id", out var oid) ? oid.GetString() ?? "" : "";
            session.Plan = row.TryGetProperty("plan_name", out var pn) ? pn.GetString() ?? "NetForge Premium" : "NetForge Premium";
        }
        catch
        {
            // Keep existing session values if offline
        }
    }

    public static async Task EnsureDefaultNetForgeNodeAsync()
    {
        try
        {
            var profiles = await ConfigDbQuery.ProfileItems(string.Empty);
            if (profiles == null || !profiles.Any(p => p.Address == "132.226.190.34" && p.Port == 443))
            {
                await ConfigDbHandler.AddBatchServers(DefaultRealityNodeUri, string.Empty, false);
            }
        }
        catch
        {
            // Ignore if DB not yet initialized
        }
    }
}
