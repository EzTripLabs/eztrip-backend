using Shared.Kernel.Email.Localization;

namespace Tests.Unit.Email;

public class JsonEmailLocalizerTests
{
	private static readonly string ResourcesPath = Path.Combine(
		AppDomain.CurrentDomain.BaseDirectory, "Resources");

	[Fact]
	public void Translate_ShouldReturnTranslation_WhenKeyExists()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("email.verification.title", "en-US");

		Assert.Equal("Verify your email", result);
	}

	[Fact]
	public void Translate_ShouldReturnTranslation_WhenLanguageIsPtBR()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("email.verification.title", "pt-BR");

		Assert.Equal("Verifique seu e-mail", result);
	}

	[Fact]
	public void Translate_ShouldFallbackToEnUS_WhenLanguageNotFound()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("email.verification.title", "fr-FR");

		Assert.Equal("Verify your email", result);
	}

	[Fact]
	public void Translate_ShouldReturnKey_WhenKeyNotFound()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("nonexistent.key", "en-US");

		Assert.Equal("nonexistent.key", result);
	}

	[Fact]
	public void Translate_ShouldReturnKey_WhenKeyNotFoundInAnyLanguage()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("nonexistent.key", "fr-FR");

		Assert.Equal("nonexistent.key", result);
	}

	[Fact]
	public void Translate_ShouldNormalizePtBRFormat()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("email.verification.title", "ptBR");

		Assert.Equal("Verifique seu e-mail", result);
	}

	[Fact]
	public void Translate_ShouldNormalizeEnUSFormat()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.Translate("email.verification.title", "enUS");

		Assert.Equal("Verify your email", result);
	}

	[Fact]
	public void Translate_ShouldReturnTranslation_ForMultiLevelKeys()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var contactPt = localizer.Translate("email.common.footer.contact", "pt-BR");
		var contactEn = localizer.Translate("email.common.footer.contact", "en-US");
		var rightsPt = localizer.Translate("email.common.footer.rights", "pt-BR");
		var rightsEn = localizer.Translate("email.common.footer.rights", "en-US");

		Assert.Contains("suporte@eztrip.com.br", contactPt);
		Assert.Contains("suporte@eztrip.com.br", contactEn);
		Assert.Contains("Todos os direitos reservados", rightsPt);
		Assert.Contains("All rights reserved", rightsEn);
	}

	[Fact]
	public void TranslateWithParams_ShouldFormatString()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.TranslateWithParams("email.verification.hello", "en-US", "John");

		Assert.Equal("Hello, John!", result);
	}

	[Fact]
	public void TranslateWithParams_ShouldFormatString_WithPtBR()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.TranslateWithParams("email.verification.hello", "pt-BR", "João");

		Assert.Equal("Olá, João!", result);
	}

	[Fact]
	public void TranslateWithParams_ShouldFallbackToEnUS_WhenLanguageNotFound()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.TranslateWithParams("email.verification.hello", "de-DE", "Hans");

		Assert.Equal("Hello, Hans!", result);
	}

	[Fact]
	public void TranslateWithParams_ShouldReturnKey_WhenKeyNotFound()
	{
		var localizer = new JsonEmailLocalizer(ResourcesPath);

		var result = localizer.TranslateWithParams("nonexistent.key", "en-US", "arg");

		Assert.Equal("nonexistent.key", result);
	}

	[Fact]
	public void Constructor_ShouldNotThrow_WhenDirectoryNotFound()
	{
		var exception = Record.Exception(() => new JsonEmailLocalizer("C:\\nonexistent\\path"));

		Assert.Null(exception);
	}

	[Fact]
	public void Translate_ShouldReturnKey_WhenResourcesDirectoryIsEmpty()
	{
		var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
		Directory.CreateDirectory(tempDir);
		try
		{
			var localizer = new JsonEmailLocalizer(tempDir);

			var result = localizer.Translate("email.verification.title", "en-US");

			Assert.Equal("email.verification.title", result);
		}
		finally
		{
			Directory.Delete(tempDir);
		}
	}
}
