namespace Shared.Kernel.Email.Configuration;

public sealed class EmailTemplateSettings
{
    public string TemplatesBasePath { get; set; } = "Email/Templates/Compiled";
    public string TemplatesExtension { get; set; } = ".html";
}
