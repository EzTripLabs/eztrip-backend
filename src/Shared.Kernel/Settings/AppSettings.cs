namespace Shared.Kernel.Settings;

public class AppSettings
{
    public JwtSettings JwtSettings { get; set; }
    public AuthFlowSettings AuthFlowSettings { get; set; }
    public GoogleOAuthSettings GoogleOAuthSettings { get; set; }
	public InvitationLinkSettings InvitationLinkSettings { get; set; }
    public EmailInvitationSettings EmailInvitationSettings { get; set; }
    public UrlSettings UrlSettings { get; set; }

    public AppSettings() { }
}
