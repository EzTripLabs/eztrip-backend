using Tests.Integration.Abstractions;
using Trips.Application.Auth.Commands.LoginCommand;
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

		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail(command.Email);
		Assert.NotNull(account);

		var user = await UnitOfWork.UserRepository.FindByAccountId(account.Id);
		Assert.NotNull(user);
	}

	[Fact]
	public async Task RegisterCommand_ShouldFail_WhenUserWithSameEmailExists()
	{
		// Arrange
		var command1 = new RegisterCommand(
			Name: "Dev 1",
			Email: "dev@gmail.com",
			Password: "123456"
		);

		var command2 = new RegisterCommand(
			Name: "Dev 2",
			Email: "dev@gmail.com",
			Password: "123456"
		);

		// Act
		var result1 = await Mediator.Send(command1);
		var result2 = await Mediator.Send(command2);

		// Assert
		Assert.True(result1.IsSuccess);
		Assert.False(result2.IsSuccess);
		Assert.Equal("An account with that email already exists", result2.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task LoginCommand_ShouldSuccessfully_WhenCredentialsIsCorrect()
	{
		// Arrange
		var loginCommand = new LoginCommand("john@gmail.com", "12345678");

		// Cadastra um usuário com o email
		await Mediator.Send(new RegisterCommand("Dev", loginCommand.Email, loginCommand.Password));

		// Act
		var result = await Mediator.Send(loginCommand);

		// Assert
		Assert.True(result.IsSuccess);
		Assert.NotNull(result.Data?.AccessToken);
		Assert.NotNull(result.Data?.User);
	}

	[Fact]
	public async Task LoginCommand_ShouldFail_WhenCredentialsIsIncorrect()
	{
		// Arrange
		var loginCommand = new LoginCommand("john@gmail.com", "12345678");

		// Cadastra um usuário com o email
		await Mediator.Send(new RegisterCommand("Dev", loginCommand.Email, "abcdefgh"));

		// Act
		var result = await Mediator.Send(loginCommand);

		// Assert
		Assert.False(result.IsSuccess);
		Assert.Equal("Invalid credentials", result.Errors?.FirstOrDefault()?.Message);
	}
}
