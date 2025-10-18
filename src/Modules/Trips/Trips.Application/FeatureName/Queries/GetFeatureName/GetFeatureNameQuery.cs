using Trips.Application.Abstractions;

namespace Trips.Application.FeatureName.Queries.GetFeatureName;

public record GetFeatureNameQuery() : IQuery<string[]>;
