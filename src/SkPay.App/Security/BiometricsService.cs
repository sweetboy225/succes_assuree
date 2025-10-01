using Windows.Security.Credentials.UI;

namespace SkPay.App.Security;

public sealed class BiometricsService
{
    public async Task<bool> VerifyWithWindowsHelloAsync()
    {
        try
        {
            var availability = await UserConsentVerifier.CheckAvailabilityAsync();
            if (availability != UserConsentVerifierAvailability.Available)
            {
                return false;
            }

            var result = await UserConsentVerifier.RequestVerificationAsync("Authentifiez-vous avec Windows Hello");
            return result == UserConsentVerificationResult.Verified;
        }
        catch
        {
            return false;
        }
    }
}

