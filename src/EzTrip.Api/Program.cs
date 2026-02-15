using EzTrip.Api.Extensions;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
	.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
	.AddEnvironmentVariables();

builder.Host.UseSerilog((context, loggerConfig) =>
	loggerConfig.ReadFrom.Configuration(context.Configuration)
);

builder.Services.AddControllers();

builder.Services
	.AddDatabase(builder.Configuration)
	.AddMigrations(builder.Configuration)
	.AddCorsPolicy(builder.Configuration)
	.AddMediator()
	.AddOpenApiWithBearerSecuritySchemeTransformer()
	.AddDependencyInjection(builder.Configuration)
	.AddJwtAuthentication(builder.Configuration)
	.AddCustomAuthorization();

var app = builder.Build();

app.UseSerilogRequestLogging(options =>
{
	options.GetLevel = (httpContext, elapsed, ex) =>
	{
		var status = httpContext.Response.StatusCode;

		// Se houve exception ou status code 4xx/5xx -> Error
		if (ex != null || status >= 400)
			return LogEventLevel.Error;

		// Caso contr�rio -> Info
		return LogEventLevel.Information;
	};
});

app.RunMigrations();
app.EnsureBucketExistsAsync();
app.UseCors();
app.UseRouting();
app.UseAuthentication();
app.AddMiddlewares();
app.UseAuthorization();
app.UseHttpsRedirection();

app.UseScalarApiReference();

app.MapControllers();
app.Run();

public partial class Program { }
