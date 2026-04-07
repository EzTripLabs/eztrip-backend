namespace Shared.Kernel.Settings;

public class AppSettings
{
    public JwtSettings JwtSettings { get; set; }
    public AuthFlowSettings AuthFlowSettings { get; set; }
    public GoogleOAuthSettings GoogleOAuthSettings { get; set; }
    public SmtpSettings SmtpSettings { get; set; }

    public AppSettings() { }
}
