using System.Reflection;
using NetArchTest.Rules;
using Xunit.Abstractions;

namespace Tests.Unit.ArchitectureTests;

public class GenericArchitectureTest
{
	private static readonly IEnumerable<Assembly> AllAssemblies = [
		typeof(Trips.Domain.AssemblyReference).Assembly,
		typeof(Trips.Application.AssemblyReference).Assembly,
		typeof(Trips.Infrastructure.AssemblyReference).Assembly,
		typeof(EzTrip.Api.AssemblyReference).Assembly
	];

	[Fact]
	public void Interfaces_ShouldHaveNameStartingWithLetterIUppercase()
	{
		var result = Types
			.InAssemblies(AllAssemblies)
			.That()
			.AreInterfaces()
			.Should()
			.HaveNameStartingWith("I")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}
}
