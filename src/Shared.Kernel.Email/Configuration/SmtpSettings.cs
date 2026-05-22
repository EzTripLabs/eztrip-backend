namespace Shared.Kernel.Email.Configuration;

public sealed class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool UseSsl { get; set; }
    public bool UseStartTls { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool UseOAuth2 { get; set; }
    public string? OAuth2ClientId { get; set; }
    public string? OAuth2ClientSecret { get; set; }
    public string? OAuth2RefreshToken { get; set; }
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public int MaxConnectionPoolSize { get; set; } = 5;
    public int ConnectionLifetimeMinutes { get; set; } = 10;
    public int ThrottlePerSecond { get; set; } = 10;
    public int SmtpTimeoutSeconds { get; set; } = 30;
}
