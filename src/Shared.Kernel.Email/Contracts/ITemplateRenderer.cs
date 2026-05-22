namespace Shared.Kernel.Email.Contracts;

public interface ITemplateRenderer
{
    Task<string> RenderAsync(string templateName, string language, object model, CancellationToken cancellationToken = default);
}
