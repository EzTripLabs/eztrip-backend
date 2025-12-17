using Tests.Integration.Abstractions;
using Trips.Application.Auth.Commands.LoginCommand;
using Trips.Application.Auth.Commands.LogoutCommand;
using Trips.Application.Auth.Commands.RefreshCommand;
using Trips.Application.Auth.Commands.RegisterCommand;
using Trips.Domain.Entities.Account;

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
			Password: "123456",
			Language: "enUS"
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
			Password: "123456",
			Language: "enUS"
		);

		var command2 = new RegisterCommand(
			Name: "Dev 2",
			Email: "dev@gmail.com",
			Password: "123456",
			Language: "enUS"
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
		await Mediator.Send(new RegisterCommand("Dev", loginCommand.Email, loginCommand.Password, Language: "enUS"));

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
		await Mediator.Send(new RegisterCommand("Dev", loginCommand.Email, "abcdefgh", Language: "enUS"));

		// Act
		var result = await Mediator.Send(loginCommand);

		// Assert
		Assert.False(result.IsSuccess);
		Assert.Equal("Invalid credentials", result.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task RefreshCommand_ShouldSuccesfully_WhenRefreshTokenIsValid()
	{
		// Arrange
		await Mediator.Send(new RegisterCommand("Dev", "john@gmail.com", "12345678", Language: "enUS"));
		var loginResult = await Mediator.Send(new LoginCommand("john@gmail.com", "12345678"));

		var refreshCommand = new RefreshCommand(loginResult.Data?.RefreshToken);

		// Act
		var refreshResult = await Mediator.Send(refreshCommand);

		// Assert
		Assert.True(refreshResult.IsSuccess);
		Assert.NotEqual(loginResult.Data?.RefreshToken, refreshResult.Data?.RefreshToken);
	}

	[Fact]
	public async Task RefreshCommand_ShouldFail_WhenRefreshTokenIsExpired()
	{
		// Arrange
		await Mediator.Send(new RegisterCommand("Dev", "john@gmail.com", "12345678", Language: "enUS"));

		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail("john@gmail.com");

		var fakeRefreshToken = "fake-token";

		account.UpdateRefreshToken(fakeRefreshToken, DateTime.UtcNow.AddMinutes(-5));

		await UnitOfWork.AccountRepository.Update(account);

		var refreshCommand = new RefreshCommand(fakeRefreshToken);

		// Act
		var result = await Mediator.Send(refreshCommand);

		// Assert
		Assert.False(result.IsSuccess);
		Assert.Equal("Refresh token expired", result.Errors?.FirstOrDefault()?.Message);
	}

	[Fact]
	public async Task LogoutCommand_ShouldSuccessfully_WhenRefreshTokenExists()
	{
		// Arrange
		await Mediator.Send(new RegisterCommand("Dev", "john@gmail.com", "12345678", Language: "enUS"));
		var loginResult = await Mediator.Send(new LoginCommand("john@gmail.com", "12345678"));

		var logoutCommand = new LogoutCommand(loginResult.Data?.RefreshToken);

		// Act
		var logoutResult = await Mediator.Send(logoutCommand);

		// Assert
		Assert.True(logoutResult.IsSuccess);

		var account = await UnitOfWork.AccountRepository.FindUniqueByEmail("john@gmail.com");

		Assert.Null(account.RefreshToken);
	}
}
