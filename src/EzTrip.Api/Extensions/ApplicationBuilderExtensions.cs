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
		app.UseDeveloperExceptionPage();
		app.UseSwagger();
		app.UseSwaggerUI(options =>
		{
			options.SwaggerEndpoint("/swagger/v1/swagger.json", "EzTrip API v1");
			options.RoutePrefix = "docs";
		});

		return app;
	}
}
