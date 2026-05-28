using System.Data;
using EzTrip.Api.Extensions;
using EzTrip.Api.RealTime.Hubs.User;
using FluentMigrator.Runner;
using FluentMigrator.Runner.Processors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Shared.Kernel.Email.Contracts;
using StackExchange.Redis;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;
using Tests.Integration.Fakers;
using Trips.Domain.Services.User.Auth.External;

namespace Tests.Integration.Abstractions;

public class IntegrationTestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder()
		.WithName("postgres-test-container")
		.WithImage("postgres:18")
		.WithReuse(true)
		.Build();

	private readonly RedisContainer redisContainer = new RedisBuilder()
		.WithName("valkey-test-container")
		.WithImage("valkey/valkey:8")
		.WithReuse(true)
		.Build();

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
				["ConnectionStrings:Valkey"] = redisContainer.GetConnectionString(),
				["OpenTelemetry:OtelExporterOtlpEndpoint"] = "http://localhost:4317",
				["Storage:ServiceUrl"] = "http://localhost:9000",
				["Storage:AccessKey"] = "test",
				["Storage:SecretKey"] = "test",
				["Storage:Bucket"] = "eztrip-api-test",
				["Storage:Region"] = "us-east-1",
				["Storage:ForcePathStyle"] = "true",
			};

			configBuilder.AddInMemoryCollection(testConfig);
		});

		builder.ConfigureTestServices(services =>
		{
			List<Type> serviceTypesToRemove = [
				typeof(IDbConnection),
				typeof(IConnectionMultiplexer),
				typeof(IMigrationRunner),
			];

			var serviceDescriptorsToRemove = services.Where(
				s => serviceTypesToRemove.Contains(s.ServiceType)
					|| (s.ServiceType.Namespace?.StartsWith("Hangfire.JobStorage") ?? false)
					|| (s.ServiceType.Namespace?.Contains("Redis") ?? false)
					|| (s.ServiceType.Name?.Contains("HubLifetimeManager") ?? false)
					|| (s.ServiceType.IsGenericType
						&& s.ServiceType.GetGenericTypeDefinition() == typeof(IConfigureOptions<>)
						&& s.ServiceType.GenericTypeArguments[0].Name.Contains("Redis"))
			).ToList();

			foreach (var serviceDescriptorToRemove in serviceDescriptorsToRemove)
				services.Remove(serviceDescriptorToRemove);

			var sp = services.BuildServiceProvider();
			var configuration = sp.GetRequiredService<IConfiguration>();

			if (configuration is not null)
			{
				services.AddDatabase(configuration);
				services.AddCacheStorage(configuration);
				services.AddRealTime(configuration);
				services.AddMigrations(configuration);
				services.AddHangfire(configuration);
				services.AddTracingAndMetrics(configuration);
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
		await redisContainer.StartAsync();
	}

	public new async Task DisposeAsync()
	{
		await dbContainer.StopAsync();
		await redisContainer.StopAsync();
	}
}
