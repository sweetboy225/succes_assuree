using SkPay.Core.Logging;
using System.Security.Cryptography;
using System.Text;

namespace SkPay.App.Services;

public sealed class EncryptedLogger : IEncryptedLogger
{
    private readonly IKeyProvider _keyProvider;
    private readonly IHttpLogSender _logSender;

    public EncryptedLogger(IKeyProvider keyProvider, IHttpLogSender logSender)
    {
        _keyProvider = keyProvider;
        _logSender = logSender;
    }

    public Task LogInfoAsync(string message, CancellationToken cancellationToken = default)
        => SendAsync("INFO", message, null, cancellationToken);

    public Task LogWarningAsync(string message, CancellationToken cancellationToken = default)
        => SendAsync("WARN", message, null, cancellationToken);

    public Task LogErrorAsync(string message, Exception? exception = null, CancellationToken cancellationToken = default)
        => SendAsync("ERROR", message, exception, cancellationToken);

    private async Task SendAsync(string level, string message, Exception? exception, CancellationToken ct)
    {
        var payload = new
        {
            ts = DateTimeOffset.UtcNow,
            level,
            message,
            exception = exception?.ToString()
        };

        var json = System.Text.Json.JsonSerializer.Serialize(payload);

        var (key, iv) = await _keyProvider.GetAesKeyAsync(ct);
        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        var bytes = Encoding.UTF8.GetBytes(json);
        var cipher = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

        await _logSender.SendAsync(Convert.ToBase64String(cipher), Convert.ToBase64String(iv), ct);
    }
}

public interface IKeyProvider
{
    Task<(byte[] Key, byte[] IV)> GetAesKeyAsync(CancellationToken ct);
}

public interface IHttpLogSender
{
    Task SendAsync(string base64Cipher, string base64Iv, CancellationToken ct);
}

