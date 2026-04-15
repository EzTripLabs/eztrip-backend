using Trips.Application.Abstractions;
using Trips.Domain.Repositories;
using Trips.Domain.ValueObjects;

namespace Trips.Application.Trips.Queries.FindTripPermissions;

public sealed class FindTripPermissionsQueryHandler : IQueryHandler<FindTripPermissionsQuery, IEnumerable<Permission>>
{
	private readonly IUnitOfWork unitOfWork;

	public FindTripPermissionsQueryHandler(IUnitOfWork unitOfWork)
	{
		this.unitOfWork = unitOfWork;
	}

	public async Task<IEnumerable<Permission>> Handle(FindTripPermissionsQuery request, CancellationToken cancellationToken)
	{
		var tripPermissions = await unitOfWork.TripRepository.FindTripPermissons(request.TripId);

		return tripPermissions.Permissions.FillWithDefaults();
	}
}
