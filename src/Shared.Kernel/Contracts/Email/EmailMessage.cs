namespace Shared.Kernel.Contracts.Email;

public record EmailMessage(string To, string Subject, string Body);
