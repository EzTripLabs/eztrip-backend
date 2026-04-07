using Shared.Kernel.Abstractions;
using Trips.Application.Abstractions;

namespace Trips.Application.AccessRequests.Commands.RejectAccessRequest;

public sealed record RejectAccessRequestCommand(Guid AccessRequestId, Guid ReviewerId) : ICommand<Result>;
