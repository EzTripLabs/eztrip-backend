using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using RoadMap = Trips.Domain.Entities.Trip.RoadMap.RoadMap;
using Trips.Domain.Repositories;

namespace Trips.Application.Trips.Commands.CreateRoadMap;

public class CreateRoadMapCommandHandler : CommandHandler<CreateRoadMapCommand, RoadMap>
{
	private readonly IAiRoadMapService aiRoadMapService;

	public CreateRoadMapCommandHandler(
		ILogger logger,
		IUnitOfWork unitOfWork,
		IMediator mediator,
		IAiRoadMapService aiRoadMapService) : base(logger, unitOfWork, mediator)
	{
		this.aiRoadMapService = aiRoadMapService;
	}

	public override async Task<Result<RoadMap>> Handle(
		CreateRoadMapCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return Result.Failure(new Error("Trip not found"));

		var participants = await UnitOfWork.ParticipantRepository.FindSummariesByTripsIds([request.TripId]);

		var context = new RoadMapPromptContext(
			trip.Destination,
			trip.StartAt,
			trip.EndAt,
			participants.Count()
		);

		try
		{
			var content = await aiRoadMapService.GenerateRoadMapAsync(context, cancellationToken);

			var roadMap = RoadMap.Create(trip.Id, content);

			await UnitOfWork.RoadMapRepository.Insert(roadMap);

			return Result<RoadMap>.Success(roadMap);
		}
		catch (Exception ex) when (ex.Message.Contains("temporariamente indisponível"))
		{
			return Result.Failure(new Error(ex.Message));
		}
	}
}
