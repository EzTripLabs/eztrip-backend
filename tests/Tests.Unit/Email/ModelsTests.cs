using Shared.Kernel.Email.Models;

namespace Tests.Unit.Email;

public class ModelsTests
{
    [Fact]
    public void EmailMessage_ShouldHaveDefaultValues()
    {
        var message = new EmailMessage(EmailType.EmailVerification, "user@test.com", "Subject");

        Assert.NotEqual(Guid.Empty, message.MessageId);
        Assert.Equal(EmailType.EmailVerification, message.Type);
        Assert.Equal("user@test.com", message.To);
        Assert.Equal("Subject", message.Subject);
        Assert.Null(message.BodyHtml);
        Assert.Null(message.BodyPlain);
        Assert.Null(message.FromEmail);
        Assert.Null(message.FromName);
        Assert.Equal("ptBR", message.Language);
        Assert.Equal(EmailPriority.Normal, message.Priority);
        Assert.Null(message.Attachments);
        Assert.Null(message.Metadata);
    }

    [Fact]
    public void EmailMessage_ShouldThrow_WhenToIsNull()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new EmailMessage(EmailType.EmailVerification, null!, "Subject"));

        Assert.Equal("to", ex.ParamName);
    }

    [Fact]
    public void EmailMessage_ShouldThrow_WhenSubjectIsNull()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new EmailMessage(EmailType.EmailVerification, "user@test.com", null!));

        Assert.Equal("subject", ex.ParamName);
    }

    [Fact]
    public void EmailMessage_ShouldAccept_AllOptionalProperties()
    {
        var attachment = new EmailAttachment("doc.pdf", [1, 2, 3], "application/pdf");
        var metadata = new Dictionary<string, string> { ["key"] = "value" };

        var message = new EmailMessage(EmailType.PasswordReset, "user@test.com", "Reset")
        {
            BodyHtml = "<html/>",
            BodyPlain = "text",
            FromEmail = "noreply@eztrip.com",
            FromName = "EzTrip",
            Language = "en-US",
            Priority = EmailPriority.High,
            Attachments = [attachment],
            Metadata = metadata
        };

        Assert.Equal("<html/>", message.BodyHtml);
        Assert.Equal("text", message.BodyPlain);
        Assert.Equal("noreply@eztrip.com", message.FromEmail);
        Assert.Equal("EzTrip", message.FromName);
        Assert.Equal("en-US", message.Language);
        Assert.Equal(EmailPriority.High, message.Priority);
        Assert.Single(message.Attachments!);
        Assert.Single(message.Metadata!);
    }

    [Fact]
    public void EmailMessage_ShouldGenerateUniqueMessageIds()
    {
        var msg1 = new EmailMessage(EmailType.EmailVerification, "a@test.com", "A");
        var msg2 = new EmailMessage(EmailType.EmailVerification, "b@test.com", "B");

        Assert.NotEqual(msg1.MessageId, msg2.MessageId);
    }

    [Fact]
    public void EmailAttachment_ShouldThrow_WhenFileNameIsNull()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new EmailAttachment(null!, [1], "application/pdf"));

        Assert.Equal("fileName", ex.ParamName);
    }

    [Fact]
    public void EmailAttachment_ShouldThrow_WhenContentIsNull()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new EmailAttachment("file.pdf", null!, "application/pdf"));

        Assert.Equal("content", ex.ParamName);
    }

    [Fact]
    public void EmailAttachment_ShouldThrow_WhenMediaTypeIsNull()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new EmailAttachment("file.pdf", [1], null!));

        Assert.Equal("mediaType", ex.ParamName);
    }

    [Fact]
    public void EmailAttachment_ShouldStoreProperties()
    {
        var content = new byte[] { 1, 2, 3, 4 };
        var attachment = new EmailAttachment("photo.jpg", content, "image/jpeg");

        Assert.Equal("photo.jpg", attachment.FileName);
        Assert.Equal(content, attachment.Content);
        Assert.Equal("image/jpeg", attachment.MediaType);
    }

    [Fact]
    public void EmailSendResult_Ok_ShouldSetSuccess()
    {
        var id = Guid.NewGuid();
        var result = EmailSendResult.Ok(id);

        Assert.True(result.Success);
        Assert.Equal(id, result.MessageId);
        Assert.Null(result.Error);
        Assert.False(result.IsTransientError);
    }

    [Fact]
    public void EmailSendResult_Fail_ShouldSetError()
    {
        var id = Guid.NewGuid();
        var result = EmailSendResult.Fail(id, "Connection refused", isTransient: true);

        Assert.False(result.Success);
        Assert.Equal(id, result.MessageId);
        Assert.Equal("Connection refused", result.Error);
        Assert.True(result.IsTransientError);
    }

    [Fact]
    public void EmailSendResult_Fail_ShouldDefaultToTransient()
    {
        var id = Guid.NewGuid();
        var result = EmailSendResult.Fail(id, "Error");

        Assert.False(result.Success);
        Assert.True(result.IsTransientError);
    }

    [Fact]
    public void EmailSendResult_Fail_ShouldAllowNonTransient()
    {
        var id = Guid.NewGuid();
        var result = EmailSendResult.Fail(id, "Invalid address", isTransient: false);

        Assert.False(result.IsTransientError);
    }
}
