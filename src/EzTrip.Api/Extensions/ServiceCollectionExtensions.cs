using System.Data;
using System.Text;
using Amazon.S3;
using EzTrip.Api.Attributes.ParticipantPermission;
using EzTrip.Api.Middlewares;
using FluentMigrator.Runner;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;
using Npgsql;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Shared.Kernel.Email.Abstractions;
using Shared.Observability;
using Trips.Infrastructure.Observability.Hangfire;
using Shared.Kernel.Email.Configuration;
using Shared.Kernel.Email.Contracts;
using Shared.Kernel.Email.Localization;
using Shared.Kernel.Email.Security;
using Shared.Kernel.Settings;
using StackExchange.Redis;
using Trips.Application.Behaviors;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Media;
using Trips.Domain.Services.Trip.Event;
using Trips.Domain.Services.Trip.Invitations;
using Trips.Domain.Services.User.Auth;
using Trips.Domain.Services.User.Auth.External;
using Trips.Infrastructure.Email;
using Trips.Infrastructure.Email.Tracking;
using Trips.Infrastructure.Email.Unsubscribe;
using Trips.Infrastructure.Repositories;
using Trips.Infrastructure.Services.OAuth.Google;
using Trips.Infrastructure.Services.Trip.Event;
using Trips.Infrastructure.Storage;

namespace EzTrip.Api.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
	{
		services.AddScoped<IDbConnection>(sp =>
			new NpgsqlConnection(config.GetConnectionString("PostgreSql"))
		);

		return services;
	}

	public static IServiceCollection AddMigrations(this IServiceCollection services, IConfiguration config)
	{
		services.AddFluentMigratorCore()
			.ConfigureRunner(runnerBuilder => runnerBuilder
				.AddPostgres()
				.WithGlobalConnectionString(config.GetConnectionString("PostgreSql"))
				.WithGlobalCommandTimeout(TimeSpan.FromSeconds(5))
				.ScanIn(typeof(Trips.Infrastructure.AssemblyReference).Assembly)
				.For.Migrations()
			)
			.AddLogging(loggingBuilder => loggingBuilder.AddFluentMigratorConsole());

		return services;
	}

	public static IServiceCollection AddCacheStorage(this IServiceCollection services, IConfiguration config)
	{
		services.AddSingleton<IConnectionMultiplexer>(sp =>
			ConnectionMultiplexer.Connect(config.GetConnectionString("Valkey"))
		);

		return services;
	}

	public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration config)
	{
		var allowedOrigins = config.GetSection("AllowedOrigins").Get<string[]>();

		services.AddCors(options =>
		{
			options.AddDefaultPolicy(policy =>
			{
				policy.WithOrigins(allowedOrigins)
					.AllowAnyHeader()
					.AllowAnyMethod()
					.AllowCredentials();
			});
		});

		return services;
	}

	public static IServiceCollection AddMediator(this IServiceCollection services)
	{
		services.AddMediatR(config =>
		{
			config.RegisterServicesFromAssembly(typeof(Trips.Application.AssemblyReference).Assembly);

			config.RegisterServicesFromAssembly(typeof(EzTrip.Api.AssemblyReference).Assembly);

			config.AddOpenBehavior(typeof(RequestLoggingPipelineBehavior<,>));
			config.AddOpenBehavior(typeof(TelemetryBehavior<,>));
		});

		return services;
	}

	public static IServiceCollection AddRealTime(this IServiceCollection services, IConfiguration config)
	{
		var valkeyConnectionString = config.GetConnectionString("Valkey");

		services.AddSignalR()
			.AddJsonProtocol()
			.AddStackExchangeRedis(valkeyConnectionString, options =>
			{
				options.Configuration.ChannelPrefix = RedisChannel.Literal("eztrip-real-time");
			});

		return services;
	}

	public static IServiceCollection AddOpenApiWithBearerSecuritySchemeTransformer(this IServiceCollection services)
	{
		services.AddOpenApi(options =>
		{
			options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
		});

		return services;
	}

	public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
	{
		JwtSettings jwtSettings = config.GetSection("JwtSettings").Get<JwtSettings>();

		services
			.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
			.AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,

					ValidIssuer = jwtSettings?.Issuer,
					ValidAudience = jwtSettings?.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.SecretKey)),
					ClockSkew = TimeSpan.Zero
				};

				options.Events = new JwtBearerEvents
				{
					OnMessageReceived = context =>
					{
						var accessToken = context.Request.Query["access_token"];

						var path = context.HttpContext.Request.Path;

						if (!string.IsNullOrEmpty(accessToken)
							&& path.StartsWithSegments("/hubs/user"))
						{
							context.Token = accessToken;
						}

						return Task.CompletedTask;
					}
				};
			});

		services.AddAuthorization();

		return services;
	}

	public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
	{
		services.AddAuthorization();
		services.AddSingleton<IAuthorizationPolicyProvider, ParticipantPermissionPolicyProvider>();
		services.AddScoped<IAuthorizationHandler, ParticipantPermissionHandler>();

		return services;
	}

	public static IServiceCollection AddTracingAndMetrics(this IServiceCollection services, IConfiguration config)
	{
		var otlpEndpoint = new Uri(config.GetValue<string>(
			"OpenTelemetry:OtelExporterOtlpEndpoint"
		));

		var connectionMultiplexer = services.BuildServiceProvider()
			.GetRequiredService<IConnectionMultiplexer>();

		services.AddOpenTelemetry()
			.ConfigureResource(resource => resource.AddService(TelemetryConstants.ServiceName))
			.WithTracing(tracing =>
			{
				tracing
					.AddAspNetCoreInstrumentation()
					.AddHttpClientInstrumentation()
					.AddAWSInstrumentation()
					.AddNpgsql()
					.AddRedisInstrumentation(connectionMultiplexer)
					.AddSource(TelemetryConstants.HangfireSourceName)
					.AddSource(TelemetryConstants.ApplicationSourceName);

				tracing.AddOtlpExporter(options => options.Endpoint = otlpEndpoint);
			})
			.WithMetrics(metrics =>
			{
				metrics
					.AddAspNetCoreInstrumentation()
					.AddHttpClientInstrumentation()
					.AddAWSInstrumentation()
					.AddNpgsqlInstrumentation()
					.AddMeter(TelemetryConstants.HangfireMeterName);

				metrics.AddOtlpExporter(options => options.Endpoint = otlpEndpoint);
			});

		return services;
	}

	public static IServiceCollection AddHangfire(this IServiceCollection services, IConfiguration config)
	{
		var connectionString = config.GetConnectionString("PostgreSql");

		services.AddHangfire(hangfireConfig => hangfireConfig
			.UsePostgreSqlStorage(
				connectionString,
				new PostgreSqlStorageOptions
				{
					SchemaName = "hangfire"
				}
			)
		);

		services.AddHangfireServer(serverOptions =>
		{
			serverOptions.Queues = ["emails", "default"];
			serverOptions.WorkerCount = 5;
		});

		services.AddHangfireTelemetry();

		return services;
	}

	public static IServiceCollection AddEmailModule(this IServiceCollection services, IConfiguration config)
	{
		var smtpSettings = config.GetSection("SmtpSettings").Get<SmtpSettings>()
			?? new SmtpSettings();

		var retrySettings = config.GetSection("EmailRetrySettings").Get<EmailRetrySettings>()
			?? new EmailRetrySettings();

		var templateSettings = config.GetSection("EmailTemplateSettings").Get<EmailTemplateSettings>()
			?? new EmailTemplateSettings();

		var unsubscribeSettings = config.GetSection("EmailUnsubscribeSettings").Get<EmailUnsubscribeSettings>()
			?? new EmailUnsubscribeSettings();

		services.AddSingleton(new EmailOptions
		{
			Smtp = smtpSettings,
			Retry = retrySettings,
			Templates = templateSettings,
			Unsubscribe = unsubscribeSettings
		});

		services.AddSingleton<IEmailLocalizer>(_ =>
			new JsonEmailLocalizer(
				Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources")));

		services.AddSingleton<ITemplateRenderer, FileTemplateRenderer>();
		services.AddSingleton<EmailUnsubscribeTokenGenerator>();
		services.AddSingleton<SmtpConnectionPool>();
		services.AddScoped<IEmailSender, MailKitEmailSender>();
		services.AddScoped<IEmailQueue, HangfireEmailQueue>();
		services.AddScoped<IEmailTrackingRepository, EmailTrackingRepository>();
		services.AddScoped<IEmailUnsubscribeRepository, EmailUnsubscribeRepository>();

		return services;
	}

	public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration config)
	{
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		services.AddScoped<ICacheRepository, CacheRepository>();

		services.AddScoped<ParticipantContextMiddleware>();

		services.AddSingleton(_ =>
			new AppSettings()
			{
				JwtSettings = config.GetSection("JwtSettings").Get<JwtSettings>() ?? new JwtSettings(),
				AuthFlowSettings = config.GetSection("AuthFlowSettings").Get<AuthFlowSettings>() ?? new AuthFlowSettings(),
				GoogleOAuthSettings = config.GetSection("GoogleOAuth").Get<GoogleOAuthSettings>() ?? new GoogleOAuthSettings(),
				InvitationLinkSettings = config.GetSection("InvitationLink").Get<InvitationLinkSettings>() ?? new InvitationLinkSettings(),
				EmailInvitationSettings = config.GetSection("EmailInvitationSettings").Get<EmailInvitationSettings>() ?? new EmailInvitationSettings(),
				UrlSettings = config.GetSection("UrlSettings").Get<UrlSettings>() ?? new UrlSettings(),
			}
		);

		services.AddScoped<TokenService>();
		services.AddScoped<AccountActionTokenService>();
		services.AddScoped<AccountSessionService>();
		services.AddScoped<AuthEmailMessageFactory>();
		services.AddScoped<IOAuthStateStore, GoogleOAuthStateStore>();
		services.AddHttpClient<IOAuthService, GoogleOAuthService>();
		services.AddHttpClient<IOAuthAvatarSyncService, GoogleOAuthAvatarSyncService>();

		services.Configure<StorageConfig>(config.GetSection("Storage"));

		services.AddSingleton<IAmazonS3>(sp =>
		{
			var storageConfig = sp.GetRequiredService<IOptions<StorageConfig>>().Value;

			return S3ClientFactory.Create(storageConfig);
		});

		services.AddSingleton<InvitationGenerator>();

		services.AddScoped<MediaService>();

		services.AddSingleton<GenerativeModel>(_ =>
		{
			var googleAI = new GoogleAI(config["Gemini:SecretKey"]);
			return googleAI.GenerativeModel(model: Model.Gemini25Flash);
		});

		services.AddScoped<IAiEventsGenerationService, GeminiEventsGenerationService>();

		return services;
	}


}

internal sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
{
	public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
	{
		var authenticationSchemes = await authenticationSchemeProvider.GetAllSchemesAsync();

		if (authenticationSchemes.Any(authScheme => authScheme.Name == "Bearer"))
		{
			var securitySchemes = new Dictionary<string, IOpenApiSecurityScheme>
			{
				["Bearer"] = new OpenApiSecurityScheme
				{
					Name = "Authorization",
					Type = SecuritySchemeType.Http,
					Scheme = "Bearer",
					BearerFormat = "JWT",
					In = ParameterLocation.Header,
				}
			};

			document.Components ??= new OpenApiComponents();
			document.Components.SecuritySchemes = securitySchemes;
		}
	}
}
