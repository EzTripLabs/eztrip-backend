using Trips.Application.Abstractions;

namespace Trips.Application.FeatureName.Queries.GetFeatureName;

public class GetFeatureNameQueryHandler() : IQueryHandler<GetFeatureNameQuery, string[]>
{
	public async Task<string[]> Handle(GetFeatureNameQuery command, CancellationToken cancellationToken)
	{
		return await Task.FromResult(new string[] { "Hello", "World" });
	}
}
