using System.Security.Cryptography;

namespace Shared.Kernel.Email.Configuration;

public sealed class EmailUnsubscribeSettings
{
    public string UnsubscribePath { get; set; } = "/email/unsubscribe";
    public string TokenSecret { get; set; } = string.Empty;
    public string ConfirmationRedirectPath { get; set; } = "/";

    internal byte[] GetTokenKey()
    {
        if (!string.IsNullOrEmpty(TokenSecret))
            return System.Text.Encoding.UTF8.GetBytes(TokenSecret);

        var key = new byte[32];
        RandomNumberGenerator.Fill(key);
        return key;
    }
}
