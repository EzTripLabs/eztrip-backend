using EzTrip.Api.Extensions;
using EzTrip.Api.HealthChecks;
using EzTrip.Api.RealTime.Hubs.User;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Hangfire;
using Serilog;
using Serilog.Events;
using Trips.Infrastructure.Email;
using Trips.Infrastructure.Observability.Hangfire;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
	.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
	.AddEnvironmentVariables();

builder.Host.UseSerilog((context, loggerConfig) =>
{
	loggerConfig
		.ReadFrom.Configuration(context.Configuration)
		.WriteTo.OpenTelemetry(options =>
		{
			options.Endpoint = builder.Configuration.GetValue<string>(
				"OpenTelemetry:OtelExporterOtlpEndpoint"
			);
			options.Protocol = Serilog.Sinks.OpenTelemetry.OtlpProtocol.Grpc;
			options.ResourceAttributes = new Dictionary<string, object>
			{
				["service.name"] = "EzTrip.Api"
			};
		});
});

builder.Services.AddControllers();

builder.Services
	.AddDatabase(builder.Configuration)
	.AddMigrations(builder.Configuration)
	.AddCacheStorage(builder.Configuration)
	.AddCorsPolicy(builder.Configuration)
	.AddMediator()
	.AddOpenApiWithBearerSecuritySchemeTransformer()
	.AddDependencyInjection(builder.Configuration)
	.AddJwtAuthentication(builder.Configuration)
	.AddCustomAuthorization()
	.AddRealTime(builder.Configuration)
	.AddTracingAndMetrics(builder.Configuration)
	.AddHangfire(builder.Configuration)
	.AddEmailModule(builder.Configuration)
	.AddRateLimiting(builder.Configuration)
	.AddHealthChecks()
		.AddCheck<PostgresHealthCheck>("postgresql")
		.AddCheck<RedisHealthCheck>("valkey")
		.AddCheck<S3HealthCheck>("s3");

var app = builder.Build();

app.Services.UseHangfireTelemetry();

app.UseSerilogRequestLogging(options =>
{
	options.GetLevel = (httpContext, elapsed, ex) =>
	{
		var status = httpContext.Response.StatusCode;

		// Se houve exception ou status code 4xx/5xx -> Error
		if (ex != null || status >= 400)
			return LogEventLevel.Error;

		// Caso contrario -> Info
		return LogEventLevel.Information;
	};
});

var apiBasePath = builder.Configuration.GetValue<string>("UrlSettings:ApiBasePath");

if (!string.IsNullOrWhiteSpace(apiBasePath))
{
	app.UsePathBase(apiBasePath);
}

app.RunMigrations();
app.ConfigureSqlMappers();
app.EnsureBucketExistsAsync();
app.UseCors();
app.UseRouting();
app.UseAuthentication();
app.UseRateLimiter();
app.AddMiddlewares();
app.UseAuthorization();
app.UseHttpsRedirection();

app.UseScalarApiReference();

app.MapControllers();

app.MapHub<UserHub>("/hubs/user")
   .RequireAuthorization();

app.MapHealthChecks("/health", new HealthCheckOptions
{
	AllowCachingResponses = false,
	ResponseWriter = async (context, report) =>
	{
		context.Response.ContentType = "application/json";
		var response = new
		{
			status = report.Status.ToString(),
			checks = report.Entries.Select(e => new
			{
				name = e.Key,
				status = e.Value.Status.ToString(),
				duration = e.Value.Duration.TotalMilliseconds
			})
		};
		await context.Response.WriteAsJsonAsync(response);
	}
});

app.Run();
