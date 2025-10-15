using MediatR;

namespace Trips.Application.FeatureName.Commands.CreateFeatureName;

public class CreateFeatureNameHandler() : IRequestHandler<CreateFeatureNameCommand, Guid>
{
	public async Task<Guid> Handle(CreateFeatureNameCommand command, CancellationToken cancellationToken)
	{
		return await Task.FromResult(Guid.NewGuid());
	}
}
