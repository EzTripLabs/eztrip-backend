using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Tests.Integration.Fakers;
using Trips.Domain.Repositories;

namespace Tests.Integration.Abstractions;

public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime
{
	private readonly IServiceScope _scope;
	protected readonly IntegrationTestWebAppFactory Factory;
	protected readonly IMediator Mediator;
	protected readonly IUnitOfWork UnitOfWork;
	protected readonly FakeEmailSender FakeEmailSender;
	protected readonly FakeGoogleOAuthService FakeGoogleOAuthService;
	protected readonly FakeGoogleOAuthStateStore FakeGoogleOAuthStateStore;
	protected readonly FakeOAuthAvatarSyncService FakeOAuthAvatarSyncService;

	protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
	{
		Factory = factory;
		_scope = factory.Services.CreateScope();

		Mediator = _scope.ServiceProvider.GetRequiredService<IMediator>();
		UnitOfWork = _scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
		FakeEmailSender = _scope.ServiceProvider.GetRequiredService<FakeEmailSender>();
		FakeGoogleOAuthService = _scope.ServiceProvider.GetRequiredService<FakeGoogleOAuthService>();
		FakeGoogleOAuthStateStore = _scope.ServiceProvider.GetRequiredService<FakeGoogleOAuthStateStore>();
		FakeOAuthAvatarSyncService = _scope.ServiceProvider.GetRequiredService<FakeOAuthAvatarSyncService>();
	}
	public virtual async Task InitializeAsync()
	{
		// Este método roda ANTES de cada [Fact]
		await DatabaseCleaner.ClearDatabaseAsync(UnitOfWork.GetConnection());
		FakeEmailSender.Clear();
		FakeGoogleOAuthService.Reset();
		FakeGoogleOAuthStateStore.Reset();
		FakeOAuthAvatarSyncService.Reset();
	}

	public Task DisposeAsync()
	{
		_scope?.Dispose();

		var connection = UnitOfWork.GetConnection();

		connection?.Dispose();

		return Task.CompletedTask;
	}
}
