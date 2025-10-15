using EzTrip.Api.Extensions;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
	.SetBasePath(Directory.GetCurrentDirectory())
	.AddJsonFile("Properties/appsettings.json", optional: false, reloadOnChange: true)
	.AddJsonFile($"Properties/appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
	.AddEnvironmentVariables();

builder.Host.UseSerilog((context, loggerConfig) =>
	loggerConfig.ReadFrom.Configuration(context.Configuration)
);

builder.Services
	.AddDatabase(builder.Configuration)
	.AddApplication()
	.AddSwagger();

var app = builder.Build();

app.UseSerilogRequestLogging(options =>
{
	options.GetLevel = (httpContext, elapsed, ex) =>
	{
		var status = httpContext.Response.StatusCode;

		// Se houve exception ou status code 4xx/5xx -> Error
		if (ex != null || status >= 400)
			return LogEventLevel.Error;

		// Caso contrário -> Info
		return LogEventLevel.Information;
	};
});

//app.RunMigrations();
app.AddMiddlewares();
app.UseDevSwagger();
app.UseHttpsRedirection();

app.MapGet("/", () =>
{
	return "Hello World!";
})
.WithTags("A", "B")
.WithOpenApi();

app.Run();


// TODO: Criar estrutura de pastas do dominio
// TODO: Documentar regras de codigo para Use Cases / Application Layer
// TODO: Criar testes de arquitetura para garantir nomenclatura e referencias entre projetos
// TODO: Adicionar o docker-compose para subir os serviçoes essenciais (Ex: BD)
// TODO: Adicionar exemplo de na camada de Infrastructure
// TODO: Iniciar com um UnitOfWork base
// TODO: Verificar configuração do SignalR
