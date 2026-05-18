using System.Data;
using EzTrip.Api.Extensions;
using FluentMigrator.Runner;
using FluentMigrator.Runner.Processors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shared.Kernel.Email.Contracts;
using Testcontainers.PostgreSql;
using Tests.Integration.Fakers;
using Trips.Domain.Services.User.Auth.External;
using Trips.Infrastructure.Email;

namespace Tests.Integration.Abstractions;

public class IntegrationTestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder().WithImage("postgres:18").Build();

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.ConfigureAppConfiguration((context, configBuilder) =>
		{
			var testConfig = new Dictionary<string, string?>
			{
				["ConnectionStrings:PostgreSql"] = dbContainer.GetConnectionString(),
				["GoogleOAuth:FrontendCallbackPath"] = "/auth/callback",
				["GoogleOAuth:CallbackPath"] = "/auth/google/callback",
				["GoogleOAuth:ClientId"] = "test-client-id",
				["GoogleOAuth:ClientSecret"] = "test-client-secret",
				["UrlSettings:FrontendBaseUrl"] = "http://localhost",
				["UrlSettings:ApiBaseUrl"] = "http://localhost",
			};

			configBuilder.AddInMemoryCollection(testConfig);
		});

		builder.ConfigureTestServices(services =>
		{
			List<Type> serviceTypesToRemove = [typeof(IDbConnection), typeof(IMigrationRunner)];

			var serviceDescriptorsToRemove = services.Where(
				s => serviceTypesToRemove.Contains(s.ServiceType)
					|| (s.ServiceType.Namespace?.StartsWith("Hangfire.JobStorage") ?? false)
			).ToList();

			foreach (var serviceDescriptorToRemove in serviceDescriptorsToRemove)
				services.Remove(serviceDescriptorToRemove);

			var sp = services.BuildServiceProvider();
			var configuration = sp.GetRequiredService<IConfiguration>();

			if (configuration is not null)
			{
				services.AddDatabase(configuration);
				services.AddMigrations(configuration);
				services.AddEzTripEmail(configuration, dbContainer.GetConnectionString());
			}

			services.RemoveAll<IEmailSender>();
			services.AddSingleton<FakeEmailSender>();
			services.AddSingleton<IEmailSender>(sp => sp.GetRequiredService<FakeEmailSender>());

			services.RemoveAll<IEmailQueue>();
			services.AddSingleton<IEmailQueue, FakeEmailQueue>();

			services.RemoveAll<IOAuthService>();
			services.AddSingleton<FakeGoogleOAuthService>();
			services.AddSingleton<IOAuthService>(sp => sp.GetRequiredService<FakeGoogleOAuthService>());

			services.RemoveAll<IOAuthStateStore>();
			services.AddSingleton<FakeGoogleOAuthStateStore>();
			services.AddSingleton<IOAuthStateStore>(sp => sp.GetRequiredService<FakeGoogleOAuthStateStore>());

			services.RemoveAll<IOAuthAvatarSyncService>();
			services.AddSingleton<FakeOAuthAvatarSyncService>();
			services.AddSingleton<IOAuthAvatarSyncService>(sp => sp.GetRequiredService<FakeOAuthAvatarSyncService>());

			// Necessário para a Migration rodar sem erros
			services.Configure<SelectingProcessorAccessorOptions>(options =>
			{
				options.ProcessorId = "PostgreSQL";
			});
		});
	}

	public async Task InitializeAsync()
	{
		await dbContainer.StartAsync();
	}

	public new async Task DisposeAsync()
	{
		await dbContainer.StopAsync();
	}
}
