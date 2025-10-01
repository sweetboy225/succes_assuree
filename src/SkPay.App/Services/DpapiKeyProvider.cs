using System.Security.Cryptography;

namespace SkPay.App.Services;

public sealed class DpapiKeyProvider : IKeyProvider
{
    private byte[]? _protectedKey;
    private readonly object _sync = new();

    public Task<(byte[] Key, byte[] IV)> GetAesKeyAsync(CancellationToken ct)
    {
        var key = GetOrCreateKey();
        var iv = RandomNumberGenerator.GetBytes(16);
        return Task.FromResult((key, iv));
    }

    private byte[] GetOrCreateKey()
    {
        lock (_sync)
        {
            if (_protectedKey is null)
            {
                var raw = RandomNumberGenerator.GetBytes(32);
                _protectedKey = ProtectedData.Protect(raw, null, DataProtectionScope.LocalMachine);
                Array.Clear(raw, 0, raw.Length);
            }

            var unprotected = ProtectedData.Unprotect(_protectedKey, null, DataProtectionScope.LocalMachine);
            return unprotected;
        }
    }
}

