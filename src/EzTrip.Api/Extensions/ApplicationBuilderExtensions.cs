using Amazon.S3;
using Dapper;
using EzTrip.Api.Middlewares;
using FluentMigrator.Runner;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using Trips.Infrastructure.Storage;
using Trips.Infrastructure.TypeHandlers;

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

	public static IApplicationBuilder ConfigureSqlMappers(this WebApplication app)
	{
		SqlMapper.AddTypeHandler(new UtcDateTimeHandler());
		SqlMapper.AddTypeHandler(new UtcNullableDateTimeHandler());

		return app;
	}

	public static IApplicationBuilder EnsureBucketExistsAsync(this WebApplication app)
	{
		using (var scope = app.Services.CreateScope())
		{
			var client = scope.ServiceProvider.GetRequiredService<IAmazonS3>();

			var storageConfig = scope.ServiceProvider.GetRequiredService<IOptions<StorageConfig>>().Value;

			client.EnsureBucketExistsAsync(storageConfig.Bucket);
		}

		return app;
	}

	public static IApplicationBuilder AddMiddlewares(this WebApplication app)
	{
		app.UseMiddleware<ParticipantContextMiddleware>();
		app.UseMiddleware<ErrorHandlerMiddleware>();

		return app;
	}

	public static IApplicationBuilder UseScalarApiReference(this WebApplication app)
	{
		if (app.Environment.IsDevelopment() == false)
			return app;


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
