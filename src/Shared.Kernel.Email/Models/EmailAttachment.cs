namespace Shared.Kernel.Email.Models;

public sealed class EmailAttachment
{
    public string FileName { get; init; }
    public byte[] Content { get; init; }
    public string MediaType { get; init; }

    public EmailAttachment(string fileName, byte[] content, string mediaType)
    {
        FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
        Content = content ?? throw new ArgumentNullException(nameof(content));
        MediaType = mediaType ?? throw new ArgumentNullException(nameof(mediaType));
    }
}
