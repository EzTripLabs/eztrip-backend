namespace Shared.Kernel.Settings;

public sealed class InvitationLinkSettings
{
    public string Secret { get; set; } = string.Empty;
    public string BasePath { get; set; } = "/invitation";
}
