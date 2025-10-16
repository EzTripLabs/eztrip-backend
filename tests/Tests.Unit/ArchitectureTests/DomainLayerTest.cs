using System.Reflection;
using NetArchTest.Rules;

namespace Tests.Unit.ArchitectureTests;

public class DomainLayerTest
{
	private static readonly Assembly DomainAssembly = typeof(Trips.Domain.AssemblyReference).Assembly;

	[Fact]
	public void LayerDependencies_ShouldNotHaveDependencyOnTopLayers()
	{
		var result = Types
			.InAssembly(DomainAssembly)
			.ShouldNot()
			.HaveDependencyOnAny("EzTrip.Api", "Trips.Application", "Trips.Infrastructure")
			.GetResult();

		Assert.True(result.IsSuccessful, "Camada de dominio precisa ser o Core da aplicação e não pode depender de camadas acima dela");
	}

	[Fact]
	public void Repositories_ShouldAreInterfaces()
	{
		var result = Types
		  .InAssembly(DomainAssembly)
		  .That()
		  .HaveNameEndingWith("Repository")
		  .Should()
		  .BeInterfaces()
		  .GetResult();

		Assert.True(result.IsSuccessful, "Todos os repositorios na camada de dominio devem ser Interfaces");
	}
}
