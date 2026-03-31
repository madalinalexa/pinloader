using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using PinLoader.Configuration;

namespace PinLoader.Services;

public class PinterestAuthService
{
    private static readonly HttpClient HttpClient = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true
    };

    public async Task<string> GetAccessTokenAsync(PinLoaderConfig config)
    {
        var token = await LoadTokenAsync(config.TokenFilePath);

        if (token is not null && token.ExpiresAt > DateTime.UtcNow)
        {
            return token.AccessToken;
        }

        token = await RunOAuthFlowAsync(config);
        await SaveTokenAsync(token, config.TokenFilePath);
        return token.AccessToken;
    }

    public async Task<TokenData> RunOAuthFlowAsync(PinLoaderConfig config)
    {
        var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));

        var authUrl = $"https://www.pinterest.com/oauth/?response_type=code" +
                      $"&client_id={config.AppId}" +
                      $"&redirect_uri={Uri.EscapeDataString(config.RedirectUri)}" +
                      $"&scope=boards:read,pins:read" +
                      $"&state={state}";

        // Ensure the listener prefix ends with '/'
        var listenerPrefix = config.RedirectUri.EndsWith('/')
            ? config.RedirectUri
            : config.RedirectUri + "/";

        using var listener = new HttpListener();
        listener.Prefixes.Add(listenerPrefix);
        listener.Start();

        Process.Start(new ProcessStartInfo(authUrl) { UseShellExecute = true });

        var context = await listener.GetContextAsync();
        var query = context.Request.QueryString;
        var code = query["code"]
                   ?? throw new InvalidOperationException("No authorization code received from callback.");

        var returnedState = query["state"];
        if (returnedState != state)
        {
            throw new InvalidOperationException("OAuth state mismatch — possible CSRF attack.");
        }

        // Send a friendly response to the browser
        var responseBytes = Encoding.UTF8.GetBytes(
            "<html><body><h2>Authorization successful!</h2><p>You can close this window.</p></body></html>");
        context.Response.ContentType = "text/html";
        context.Response.ContentLength64 = responseBytes.Length;
        await context.Response.OutputStream.WriteAsync(responseBytes);
        context.Response.Close();

        listener.Stop();

        return await ExchangeCodeForTokenAsync(config, code);
    }

    public async Task<TokenData> ExchangeCodeForTokenAsync(PinLoaderConfig config, string code)
    {
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{config.AppId}:{config.AppSecret}"));

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.pinterest.com/v5/oauth/token");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["redirect_uri"] = config.RedirectUri
        });

        using var response = await HttpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var expiresIn = root.GetProperty("expires_in").GetInt32();

        return new TokenData
        {
            AccessToken = root.GetProperty("access_token").GetString() ?? string.Empty,
            RefreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() ?? string.Empty : string.Empty,
            ExpiresAt = DateTime.UtcNow.AddSeconds(expiresIn)
        };
    }

    public async Task SaveTokenAsync(TokenData token, string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(token, JsonOptions);
        await File.WriteAllTextAsync(path, json);
    }

    public async Task<TokenData?> LoadTokenAsync(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<TokenData>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }
}
