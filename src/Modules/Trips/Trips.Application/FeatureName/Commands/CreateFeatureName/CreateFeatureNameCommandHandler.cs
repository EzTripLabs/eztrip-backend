using Trips.Application.Abstractions;

namespace Trips.Application.FeatureName.Commands.CreateFeatureName;

public class CreateFeatureNameCommandHandler() : ICommandHandler<CreateFeatureNameCommand, Guid>
{
	public async Task<Guid> Handle(CreateFeatureNameCommand command, CancellationToken cancellationToken)
	{
		return await Task.FromResult(Guid.NewGuid());
	}
}
