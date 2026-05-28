namespace Shared.Kernel.Settings;

public sealed class EmailInvitationSettings
{
    public int ExpirationDays { get; set; } = 7;
    public string Path { get; set; } = "/invitation/email";
    public int MaxPendingPerEmail { get; set; } = 3;
}
