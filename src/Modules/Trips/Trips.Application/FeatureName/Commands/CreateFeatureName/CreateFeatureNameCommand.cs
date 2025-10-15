using MediatR;

namespace Trips.Application.FeatureName.Commands.CreateFeatureName;

public record FeatureNameCommand() : IRequest<Guid>;
