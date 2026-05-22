using System.Security.Cryptography;
using Shared.Kernel.Email.Configuration;

namespace Shared.Kernel.Email.Security;

public sealed class EmailUnsubscribeTokenGenerator
{
    private readonly byte[] key;

    public EmailUnsubscribeTokenGenerator(EmailOptions emailOptions)
    {
        key = emailOptions.Unsubscribe.GetTokenKey();
    }

    public string GenerateToken(string email)
    {
        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(email));
        return Convert.ToBase64String(hash);
    }

    public bool ValidateToken(string email, string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return false;

        var expected = GenerateToken(email);
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(expected),
            Convert.FromBase64String(token));
    }
}
