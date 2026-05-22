namespace Shared.Kernel.Email.Configuration;

public sealed class EmailRetrySettings
{
    public int MaxRetryAttempts { get; set; } = 5;
    public int RetryDelayBaseSeconds { get; set; } = 30;
    public double RetryDelayMultiplier { get; set; } = 2.0;
    public int MaxDelaySeconds { get; set; } = 3600;
    public bool DeadLetterAfterMaxRetries { get; set; } = true;
}
