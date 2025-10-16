using Trips.Application.Abstractions;

namespace Trips.Application.FeatureName.Commands.CreateFeatureName;

public record CreateFeatureNameCommand() : ICommand<Guid>;
