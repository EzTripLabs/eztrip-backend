using System.Text.Json;
using Shared.Kernel.Email.Contracts;

namespace Shared.Kernel.Email.Localization;

public sealed class JsonEmailLocalizer : IEmailLocalizer
{
    private readonly Dictionary<string, Dictionary<string, string>> translations;

    public JsonEmailLocalizer(string resourcesBasePath)
    {
        translations = [];
        LoadResources(resourcesBasePath);
    }

    private void LoadResources(string basePath)
    {
        if (!Directory.Exists(basePath))
            return;

        foreach (var file in Directory.GetFiles(basePath, "*.json"))
        {
            var langCode = Path.GetFileNameWithoutExtension(file);
            var json = File.ReadAllText(file);
            var entries = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            if (entries is not null)
                translations[langCode] = entries;
        }
    }

    public string Translate(string key, string language)
    {
        language = NormalizeLanguage(language);

        if (translations.TryGetValue(language, out var langEntries) &&
            langEntries.TryGetValue(key, out var value))
        {
            return value;
        }

        if (translations.TryGetValue("en-US", out var enEntries) &&
            enEntries.TryGetValue(key, out var enValue))
        {
            return enValue;
        }

        return key;
    }

    public string TranslateWithParams(string key, string language, params object[] args)
    {
        var template = Translate(key, language);
        return string.Format(template, args);
    }

    private static string NormalizeLanguage(string language)
    {
        if (language.Equals("ptBR", StringComparison.OrdinalIgnoreCase))
            return "pt-BR";
        if (language.Equals("enUS", StringComparison.OrdinalIgnoreCase))
            return "en-US";
        return language;
    }
}
