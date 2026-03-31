using System.Text.Json;
using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Services.Trip.Packing.Patch.Operations;

namespace Trips.Application.PackingList.Commands.ExecutePackingListPatchOperation;

public sealed record ExecutePackingListPatchOperationCommand(
	Guid TripId,
	Guid UserId,
	int BaseVersion,
	IEnumerable<PackingPatchOperation> Operations
) : ICommand<Result<ExecutePackingListPatchOperationCommandResponse>>;

public record ExecutePackingListPatchOperationCommandResponse(
	int AppliedVersion,
	bool ConflictHint
);
