using EzTrip.Api.Middlewares;
using FluentMigrator.Runner;
using Scalar.AspNetCore;

namespace EzTrip.Api.Extensions;

public static class ApplicationBuilderExtensions
{
	public static IApplicationBuilder RunMigrations(this WebApplication app)
	{
		using (var scope = app.Services.CreateScope())
		{
			var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
			runner.MigrateUp();
		}

		return app;
	}

	public static IApplicationBuilder AddMiddlewares(this WebApplication app)
	{
		app.UseMiddleware<ErrorHandlerMiddleware>();

		return app;
	}

	public static IApplicationBuilder UseScalarApiReference(this WebApplication app)
	{
		app.MapOpenApi();
		app.MapScalarApiReference(options =>
		{
			options
				.WithTitle("Minha API - Documentação")
				.WithTheme(ScalarTheme.BluePlanet)
				.WithPersistentAuthentication(true);
		});

		// Redirecionar múltiplas rotas para o Scalar
		string scalarPath = "/scalar";

		app.MapGet("/docs", context =>
		{
			context.Response.Redirect(scalarPath);
			return Task.CompletedTask;
		});

		app.MapGet("/swagger", context =>
		{
			context.Response.Redirect(scalarPath);
			return Task.CompletedTask;
		});

		return app;
	}
}
