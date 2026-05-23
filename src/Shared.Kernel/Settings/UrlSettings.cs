namespace Shared.Kernel.Settings;

public sealed class UrlSettings
{
    public string ApiBaseUrl { get; set; } = "http://localhost:5000";
    public string ApiBasePath { get; set; } = "";
    public string FrontendBaseUrl { get; set; } = "http://localhost:5173";

    public string ApiOrigin => ApiBaseUrl.TrimEnd('/');
    public string FrontendOrigin => FrontendBaseUrl.TrimEnd('/');
    public string FullApiBaseUrl => ApiOrigin + (string.IsNullOrEmpty(ApiBasePath)
        ? string.Empty
        : "/" + ApiBasePath.Trim('/'));
}
