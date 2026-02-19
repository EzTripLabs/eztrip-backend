using EzTrip.Api.Extensions;
using Microsoft.AspNetCore.SignalR;
using Trips.Domain.Repositories;

namespace EzTrip.Api.RealTime.Hubs.User;

internal class UserHub : Hub<IUserHubMessages>
{
	private readonly ILogger logger;
	private readonly IUnitOfWork unitOfWork;

	public UserHub(
		ILogger<UserHub> logger,
		IUnitOfWork unitOfWork
	)
	{
		this.logger = logger;
		this.unitOfWork = unitOfWork;
	}

	public static string TripGroup(Guid tripId)
		=> $"trip:{tripId}";

	public override async Task OnConnectedAsync()
	{
		logger.LogInformation(
			"User {UserId} connected with {ConnectionId}",
			Context.UserIdentifier,
			Context.ConnectionId
		);

		var userId = Context.User.GetId();

		var tripsIds = await unitOfWork.ParticipantRepository.FindAllTripsIdsByUserId(userId);

		foreach (var tripId in tripsIds)
		{
			await Groups.AddToGroupAsync(Context.ConnectionId, TripGroup(tripId));
		}

		await base.OnConnectedAsync();
	}

	public override async Task OnDisconnectedAsync(Exception? ex)
	{
		logger.LogInformation(
			"User {UserId} disconnected with {ConnectionId}",
			Context.UserIdentifier,
			Context.ConnectionId
		);

		var userId = Context.User.GetId();

		var tripsIds = await unitOfWork.ParticipantRepository.FindAllTripsIdsByUserId(userId);

		foreach (var tripId in tripsIds)
		{
			await Groups.RemoveFromGroupAsync(Context.ConnectionId, TripGroup(tripId));
		}

		await base.OnDisconnectedAsync(ex);
	}

	#region Métodos

	#endregion
}
