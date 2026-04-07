using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.Invitation;

namespace Trips.Application.AccessRequests.Commands.RequestAccess;

public record RequestAccessCommand(
	Guid RequesterId,
	InvitationLink InvitationLink
) : ICommand<Result<Guid>>;
