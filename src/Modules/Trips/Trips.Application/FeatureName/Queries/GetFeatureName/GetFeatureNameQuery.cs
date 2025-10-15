using MediatR;

namespace Trips.Application.FeatureName.Queries.GetFeatureName;

public record GetFeatureNameQuery() : IRequest<string[]>;
