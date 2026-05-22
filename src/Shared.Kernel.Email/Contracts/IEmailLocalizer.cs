namespace Shared.Kernel.Email.Contracts;

public interface IEmailLocalizer
{
    string Translate(string key, string language);
    string TranslateWithParams(string key, string language, params object[] args);
}
