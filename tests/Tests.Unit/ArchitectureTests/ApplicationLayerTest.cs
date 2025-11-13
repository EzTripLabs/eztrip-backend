using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;
using Trips.Application.Abstractions;

namespace Tests.Unit.ArchitectureTests;

public class ApplicationLayerTest
{
	private static readonly Assembly ApplicationAssembly = typeof(Trips.Application.AssemblyReference).Assembly;

	[Fact]
	public void LayerDependencies_ShouldNotHaveDependencyOnApiOrInfrastructure()
	{
		var result = Types
			.InAssembly(ApplicationAssembly)
			.ShouldNot()
			.HaveDependencyOnAny("EzTrip.Api", "Trips.Infrastructure")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void Commands_ShouldHaveNameEndingWithCommand()
	{
		var result = Types
			.InAssembly(ApplicationAssembly)
			.That()
			.ImplementInterface(typeof(ICommand<>))
			.Should()
			.HaveNameEndingWith("Command")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void CommandHandlers_ShouldHaveNameEndingWithCommandHandler()
	{
		var result = Types
			.InAssembly(ApplicationAssembly)
			.That()
			.Inherit(typeof(CommandHandler<,>))
			.Or()
			.Inherit(typeof(CommandHandler<>))
			.Should()
			.HaveNameEndingWith("CommandHandler")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void Queries_ShouldHaveNameEndingWithQuery()
	{
		var result = Types
			.InAssembly(ApplicationAssembly)
			.That()
			.ImplementInterface(typeof(IQuery<>))
			.Should()
			.HaveNameEndingWith("Query")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}

	[Fact]
	public void QueryHandlers_ShouldHaveNameEndingWithQueryHandler()
	{
		var result = Types
			.InAssembly(ApplicationAssembly)
			.That()
			.ImplementInterface(typeof(IQueryHandler<,>))
			.Should()
			.HaveNameEndingWith("QueryHandler")
			.GetResult();

		Assert.True(result.IsSuccessful);
	}
}
