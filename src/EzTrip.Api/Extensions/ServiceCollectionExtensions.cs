using System.Data;
using System.Text;
using FluentMigrator.Runner;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Trips.Application.Auth.Services;
using Trips.Application.Behaviors;
using Trips.Domain.Repositories;
using Trips.Infrastructure.Repositories;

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
			});

		services.AddAuthorization();

		return services;
	}

	public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration config)
	{
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		services.Configure<JwtSettings>(config.GetSection("JwtSettings"));
		services.AddScoped<TokenService>();

		return services;
	}
}
