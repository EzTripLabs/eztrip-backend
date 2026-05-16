using System.Reflection;
using NetArchTest.Rules;

namespace Tests.Unit.ArchitectureTests;

public class InfrastructureLayerTest
{
	private static readonly Assembly InfrastructureAssembly = typeof(Trips.Infrastructure.AssemblyReference).Assembly;

	[Fact]
	public void Repositories_ShouldHaveDependencyOnDomainDirectly()
	{
		var result = Types
		  .InAssembly(InfrastructureAssembly)
		  .That()
		  .HaveNameEndingWith("Repository")
		  .And()
		  .DoNotResideInNamespace("Trips.Infrastructure.Email")
		  .Should()
		  .HaveDependencyOn("Trips.Domain")
		  .GetResult();

		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void Repositories_ShouldAreClasses()
	{
		var result = Types
		  .InAssembly(InfrastructureAssembly)
		  .That()
		  .HaveNameEndingWith("Repository")
		  .Should()
		  .BeClasses()
		  .GetResult();

		Assert.True(result.IsSuccessful);
	}
}
