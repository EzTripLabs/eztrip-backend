using EzTrip.Api.Extensions;
using Microsoft.AspNetCore.SignalR;
using Trips.Domain.Repositories;

namespace EzTrip.Api.RealTime.Hubs.User;

public class UserHub : Hub<IUserHubMessages>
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

	/// <summary>
	/// Adiciona a conexão atual do usuário ao group da trip informada.
	/// 
	/// Esse método existe para resolver o cenário onde o usuário já está conectado
	/// ao Hub e, durante essa conexão ativa, passa a fazer parte de uma nova trip
	/// (ex: ao aceitar um convite).
	/// 
	/// Como os groups do SignalR são associados à conexão e não ao domínio,
	/// o usuário não é automaticamente inscrito no group da trip quando o estado
	/// no banco muda. Portanto, é necessário sincronizar explicitamente a conexão
	/// atual com o novo group.
	/// 
	/// Esse método deve ser chamado pelo client imediatamente após a confirmação
	/// de que o usuário passou a participar da trip, garantindo que ele comece a
	/// receber eventos em tempo real daquela trip sem precisar reconectar.
	/// </summary>
	public async Task JoinTripGroupAsync(Guid tripId)
	{
		var groupName = TripGroup(tripId);

		await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

		logger.LogInformation(
			"User {UserId} with connection {ConnectionId} joined group {Group}",
			Context.UserIdentifier,
			Context.ConnectionId,
			groupName
		);

		return;
	}

	#endregion
}
