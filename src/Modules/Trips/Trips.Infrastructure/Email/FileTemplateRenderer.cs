using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Localization;

namespace Trips.Infrastructure.Email;

public sealed class FileTemplateRenderer : ITemplateRenderer
{
    private readonly EmailTemplateSettings settings;
    private readonly IEmailLocalizer localizer;
    private readonly ILogger<FileTemplateRenderer> logger;
    private readonly Dictionary<string, string> cache = [];
    private readonly object cacheLock = new();

    public FileTemplateRenderer(
        EmailOptions emailOptions,
        IEmailLocalizer localizer,
        ILogger<FileTemplateRenderer> logger)
    {
        this.settings = emailOptions.Templates;
        this.localizer = localizer;
        this.logger = logger;
    }

    public Task<string> RenderAsync(string templateName, string language, object model, CancellationToken ct = default)
    {
        var html = GetCompiledTemplate(templateName);

        html = ResolveTranslations(html, language);
        html = ResolveModel(html, model);

        return Task.FromResult(html);
    }

    private string GetCompiledTemplate(string templateName)
    {
        var cacheKey = templateName;

        if (cache.TryGetValue(cacheKey, out var cached))
            return cached;

        var path = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            settings.TemplatesBasePath,
            $"{templateName}{settings.TemplatesExtension}");

        if (!File.Exists(path))
        {
            logger.LogWarning("Template {Path} not found, using fallback", path);
            return "<html><body><p>Email template unavailable.</p></body></html>";
        }

        var content = File.ReadAllText(path);

        lock (cacheLock)
        {
            cache[cacheKey] = content;
        }

        return content;
    }

    private string ResolveTranslations(string html, string language)
    {
        return Regex.Replace(
            html,
            @"\{\{email\.[\w.]+?\}\}",
            match =>
            {
                var key = match.Value.Trim('{', '}');
                return localizer.Translate(key, language);
            });
    }

    private static string ResolveModel(string html, object model)
    {
        if (model is null)
            return html;

        var properties = model.GetType().GetProperties();

        foreach (var prop in properties)
        {
            var value = prop.GetValue(model)?.ToString() ?? string.Empty;
            html = html.Replace($"{{{{{prop.Name}}}}}", value);
        }

        return html;
    }
}
