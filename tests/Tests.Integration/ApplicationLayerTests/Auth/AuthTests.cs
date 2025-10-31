using Tests.Integration.Abstractions;
using Trips.Application.Auth.Commands.RegisterCommand;

namespace Tests.Integration.ApplicationLayerTests.Auth;

public class AuthTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
	[Fact]
	public async Task RegisterCommand_ShouldSuccessfully_WhenPassCorrectParameters()
	{
		// Arrange
		var command = new RegisterCommand(
			Name: "Dev",
			Email: "dev@gmail.com",
			Password: "123456"
		);

		// Act
		var result = await Mediator.Send(command);


		// Assert
		Assert.True(result.IsSuccess);
		Assert.NotNull(result?.Data);

		var createdUserId = result.Data;
		var user = UnitOfWork.UserRepository.FindById(createdUserId);

		Assert.NotNull(user);
	}
}
