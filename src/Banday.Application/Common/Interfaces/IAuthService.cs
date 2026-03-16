namespace Banday.Application.Common.Interfaces;

public interface IAuthService
{
    /// <summary>Verifies Firebase ID token and returns the phone number.</summary>
    Task<string?> VerifyFirebaseTokenAsync(string idToken, CancellationToken ct = default);

    /// <summary>Generates a Banday JWT for the given userId.</summary>
    string GenerateJwt(Guid userId, string phone, string userType);
}