using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Trips.Domain.Repositories;

namespace Tests.Integration.Abstractions;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime
{
	private readonly IServiceScope _scope;
	protected readonly IMediator Mediator;
	protected readonly IUnitOfWork UnitOfWork;
	protected readonly FakeEmailSender FakeEmailSender;

	protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
	{
		_scope = factory.Services.CreateScope();

		Mediator = _scope.ServiceProvider.GetRequiredService<IMediator>();
		UnitOfWork = _scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
		FakeEmailSender = _scope.ServiceProvider.GetRequiredService<FakeEmailSender>();
	}
	public virtual async Task InitializeAsync()
	{
		// Este método roda ANTES de cada [Fact]
		await DatabaseCleaner.ClearDatabaseAsync(UnitOfWork.GetConnection());
		FakeEmailSender.Clear();
	}

	public Task DisposeAsync()
	{
		_scope?.Dispose();

		var connection = UnitOfWork.GetConnection();

		connection?.Dispose();

		return Task.CompletedTask;
	}
}
