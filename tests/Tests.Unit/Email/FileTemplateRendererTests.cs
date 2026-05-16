using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Trips.Infrastructure.Email;

namespace Tests.Unit.Email;

public class FileTemplateRendererTests
{
    private readonly EmailTemplateSettings settings = new()
    {
        TemplatesBasePath = "Email/Templates/Compiled",
        TemplatesExtension = ".html"
    };

    private readonly IEmailLocalizer localizer = Substitute.For<IEmailLocalizer>();
    private readonly ILogger<FileTemplateRenderer> logger = Substitute.For<ILogger<FileTemplateRenderer>>();

	private string SetupTemplateFile(string templateName, string content)
	{
		var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, settings.TemplatesBasePath);
		Directory.CreateDirectory(dir);
		var path = Path.Combine(dir, $"{templateName}{settings.TemplatesExtension}");
		File.WriteAllText(path, content);
		return path;
	}

	[Fact]
    public async Task RenderAsync_ShouldResolveTranslationKeys()
    {
        var html = "<html><body>{{email.verification.title}}</body></html>";
        SetupTemplateFile("TestTemplate", html);

        localizer.Translate("email.verification.title", "en-US").Returns("Verify your email");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestTemplate", "en-US", new { });

        Assert.Contains("Verify your email", result);
        Assert.DoesNotContain("{{email.verification.title}}", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldResolveMultiLevelTranslationKeys()
    {
        var html = "<html><body>{{email.common.footer.contact}}</body></html>";
        SetupTemplateFile("TestMultiLevel", html);

        localizer.Translate("email.common.footer.contact", "en-US")
            .Returns("suporte@eztrip.com.br");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestMultiLevel", "en-US", new { });

        Assert.Contains("suporte@eztrip.com.br", result);
        Assert.DoesNotContain("{{email.common.footer.contact}}", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldResolveAllTranslationKeys_InCompleteTemplate()
    {
        var html = @"
            <html>
            <body>
                {{email.verification.title}}
                {{email.verification.hello}}
                {{email.verification.body}}
                {{email.verification.cta}}
                {{email.common.footer.contact}}
                {{email.common.footer.rights}}
                {{email.common.unsubscribe}}
            </body>
            </html>";
        SetupTemplateFile("TestAllKeys", html);

        localizer.Translate(Arg.Any<string>(), Arg.Is<string>(s => s == "en-US"))
            .Returns(call => call.ArgAt<string>(0) switch
            {
                "email.verification.title" => "Verify your email",
                "email.verification.hello" => "Hello!",
                "email.verification.body" => "Click the link.",
                "email.verification.cta" => "Confirm",
                "email.common.footer.contact" => "Contact us",
                "email.common.footer.rights" => "All rights reserved",
                "email.common.unsubscribe" => "Unsubscribe",
                _ => call.Arg<string>()
            });

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestAllKeys", "en-US", new { });

        Assert.DoesNotContain("{{email.", result);
        Assert.Contains("Verify your email", result);
        Assert.Contains("Hello!", result);
        Assert.Contains("Click the link.", result);
        Assert.Contains("Confirm", result);
        Assert.Contains("Contact us", result);
        Assert.Contains("All rights reserved", result);
        Assert.Contains("Unsubscribe", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldResolveModelProperties()
    {
        var html = "<html><body>{{confirmationUrl}} {{year}}</body></html>";
        SetupTemplateFile("TestModel", html);

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestModel", "en-US", new
        {
            confirmationUrl = "https://example.com/verify?token=abc",
            year = 2026
        });

        Assert.Contains("https://example.com/verify?token=abc", result);
        Assert.Contains("2026", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldResolveModelAndTranslations_Together()
    {
        var html = "<html><body>{{email.verification.title}} - {{confirmationUrl}}</body></html>";
        SetupTemplateFile("TestCombined", html);

        localizer.Translate("email.verification.title", "en-US").Returns("Verify");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestCombined", "en-US", new
        {
            confirmationUrl = "https://example.com/verify"
        });

        Assert.Contains("Verify - https://example.com/verify", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldReturnFallback_WhenTemplateNotFound()
    {
        var renderer = new FileTemplateRenderer(settings, localizer, logger);

        var result = await renderer.RenderAsync("NonExistentTemplate", "en-US", new { });

        Assert.Contains("Email template unavailable.", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldHandleNullModel()
    {
        var html = "<html><body>{{email.verification.title}}</body></html>";
        SetupTemplateFile("TestNullModel", html);

        localizer.Translate("email.verification.title", "en-US").Returns("Verify");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);

        var result = await renderer.RenderAsync("TestNullModel", "en-US", null!);

        Assert.Contains("Verify", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldHandleEmptyModel()
    {
        var html = "<html><body>{{email.verification.title}}</body></html>";
        SetupTemplateFile("TestEmptyModel", html);

        localizer.Translate("email.verification.title", "en-US").Returns("Verify");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);

        var result = await renderer.RenderAsync("TestEmptyModel", "en-US", new { });

        Assert.Contains("Verify", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldCacheTemplate_AfterFirstLoad()
    {
        var html = "<html><body>{{email.verification.title}}</body></html>";
        var templatePath = SetupTemplateFile("TestCache", html);

        localizer.Translate("email.verification.title", "en-US").Returns("Verify");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        await renderer.RenderAsync("TestCache", "en-US", new { });

        File.Delete(templatePath);

        var result = await renderer.RenderAsync("TestCache", "en-US", new { });

        Assert.Contains("Verify", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldHandleMultipleTranslationKeys_InSameLine()
    {
        var html = "<html><body>{{email.common.footer.contact}} | {{email.common.footer.rights}}</body></html>";
        SetupTemplateFile("TestMultiInline", html);

        localizer.Translate("email.common.footer.contact", "en-US").Returns("contact@eztrip.com");
        localizer.Translate("email.common.footer.rights", "en-US").Returns("2026 EzTrip");

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestMultiInline", "en-US", new { });

        Assert.Contains("contact@eztrip.com | 2026 EzTrip", result);
    }

    [Fact]
    public async Task RenderAsync_ShouldResolveHelloText_FromModel()
    {
        var html = "<html><body>{{helloText}}</body></html>";
        SetupTemplateFile("TestHelloText", html);

        var renderer = new FileTemplateRenderer(settings, localizer, logger);
        var result = await renderer.RenderAsync("TestHelloText", "en-US", new
        {
            helloText = "Hello, John!"
        });

        Assert.Equal("<html><body>Hello, John!</body></html>", result);
    }
}
