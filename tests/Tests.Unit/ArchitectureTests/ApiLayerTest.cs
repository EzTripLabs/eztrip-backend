using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;

namespace Tests.Unit.ArchitectureTests;

public class ApiLayerTest
{
	private static readonly Assembly ApiAssembly = typeof(EzTrip.Api.AssemblyReference).Assembly;

	[Fact]
	public void Controllers_ShouldHaveNameEndingWithController()
	{
		var result = Types
			.InAssembly(ApiAssembly)
			.That()
			.Inherit(typeof(ControllerBase))
			.Should()
			.HaveNameEndingWith("Controller")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void Controllers_ShouldNotReferencesRepositoriesDirectly()
	{
		var result = Types
			.InAssembly(ApiAssembly)
			.That()
			.Inherit(typeof(ControllerBase))
			.Or()
			.HaveNameEndingWith("Controller")
			.ShouldNot()
			.HaveDependencyOnAny("Trips.Domain.Repositories", "Trips.Infrastructure.Repositories")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}
}
