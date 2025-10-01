using System.Diagnostics;

namespace SkPay.Core.Logging;

public interface IEncryptedLogger
{
    Task LogInfoAsync(string message, CancellationToken cancellationToken = default);
    Task LogWarningAsync(string message, CancellationToken cancellationToken = default);
    Task LogErrorAsync(string message, Exception? exception = null, CancellationToken cancellationToken = default);
}

