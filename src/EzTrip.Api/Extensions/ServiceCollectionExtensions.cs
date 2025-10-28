using System.Data;
using FluentMigrator.Runner;
using Npgsql;
using Trips.Application.Behaviors;
using Trips.Domain.Repositories;
using Trips.Infrastructure.Repositories;

namespace EzTrip.Api.Extensions;

internal static class ServiceCollectionExtensions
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
				.ScanIn(typeof(Trips.Infrastructure.AssemblyReference).Assembly)
				.For.Migrations()
			)
			.AddLogging(loggingBuilder => loggingBuilder.AddFluentMigratorConsole());

		return services;
	}

	public static IServiceCollection AddMediator(this IServiceCollection services)
	{
		services.AddMediatR(config =>
		{
			config.RegisterServicesFromAssembly(typeof(Trips.Application.AssemblyReference).Assembly);

			config.AddOpenBehavior(typeof(RequestLoggingPipelineBehavior<,>));
		});

		return services;
	}

	public static IServiceCollection AddSwagger(this IServiceCollection services)
	{
		services.AddEndpointsApiExplorer();
		services.AddSwaggerGen();

		return services;
	}
	
	public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
	{
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		return services;
	}
}
