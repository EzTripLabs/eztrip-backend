using EzTrip.Api.Middlewares;
using FluentMigrator.Runner;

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

	public static IApplicationBuilder UseDevSwagger(this WebApplication app)
	{
		if (app.Environment.IsDevelopment())
		{
			app.UseDeveloperExceptionPage();
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		return app;
	}
}
