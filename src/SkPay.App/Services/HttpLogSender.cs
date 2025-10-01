using System.Net.Http;
using System.Net.Http.Json;

namespace SkPay.App.Services;

public sealed class HttpLogSender : IHttpLogSender
{
    private readonly HttpClient _http = new();

    public async Task SendAsync(string base64Cipher, string base64Iv, CancellationToken ct)
    {
        var body = new
        {
            cipher = base64Cipher,
            iv = base64Iv
        };
        using var resp = await _http.PostAsJsonAsync("https://logs.example.com/ingest", body, ct);
        resp.EnsureSuccessStatusCode();
    }
}

