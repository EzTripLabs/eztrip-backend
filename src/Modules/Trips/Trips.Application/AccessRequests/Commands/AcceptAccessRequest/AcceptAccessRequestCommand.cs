using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.AccessRequests.Commands.AcceptAccessRequest;

public sealed record AcceptAccessRequestCommand(Guid AccessRequestId, Guid ReviewerId) : ICommand<Result>;
