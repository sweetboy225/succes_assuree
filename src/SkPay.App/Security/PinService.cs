using System.Security.Cryptography;

namespace SkPay.App.Security;

public sealed class PinService
{
    private const int SaltSizeBytes = 16;
    private const int HashSizeBytes = 32;
    private const int Iterations = 100_000;

    private static string GetPinPath()
    {
        var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        var dir = Path.Combine(baseDir, "SkPay");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "pin.dat");
    }

    public async Task<bool> IsPinSetAsync()
    {
        return File.Exists(GetPinPath());
    }

    public async Task SetPinAsync(string pin, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(pin) || pin.Length < 6)
        {
            throw new ArgumentException("PIN doit contenir au moins 6 chiffres");
        }

        var salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        var hash = HashPin(pin, salt);
        var blob = new byte[salt.Length + hash.Length];
        Buffer.BlockCopy(salt, 0, blob, 0, salt.Length);
        Buffer.BlockCopy(hash, 0, blob, salt.Length, hash.Length);

        var protectedBlob = ProtectedData.Protect(blob, null, DataProtectionScope.LocalMachine);
        await File.WriteAllBytesAsync(GetPinPath(), protectedBlob, ct);
        CryptographicOperations.ZeroMemory(blob);
        CryptographicOperations.ZeroMemory(hash);
    }

    public async Task<bool> VerifyPinAsync(string pin, CancellationToken ct = default)
    {
        if (!File.Exists(GetPinPath()))
        {
            return false;
        }

        var protectedBlob = await File.ReadAllBytesAsync(GetPinPath(), ct);
        var blob = ProtectedData.Unprotect(protectedBlob, null, DataProtectionScope.LocalMachine);

        var salt = new byte[SaltSizeBytes];
        var storedHash = new byte[HashSizeBytes];
        Buffer.BlockCopy(blob, 0, salt, 0, SaltSizeBytes);
        Buffer.BlockCopy(blob, SaltSizeBytes, storedHash, 0, HashSizeBytes);

        var computed = HashPin(pin, salt);
        var equal = CryptographicOperations.FixedTimeEquals(storedHash, computed);
        CryptographicOperations.ZeroMemory(computed);
        return equal;
    }

    private static byte[] HashPin(string pin, byte[] salt)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(pin, salt, Iterations, HashAlgorithmName.SHA256);
        return pbkdf2.GetBytes(HashSizeBytes);
    }
}

