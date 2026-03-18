using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.RoadMap;

namespace Trips.Application.Trips.Commands.CreateRoadMap;

public class CreateRoadMapCommandHandler : CommandHandler<CreateRoadMapCommand, Guid>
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

	public override async Task<Result<Guid>> Handle(
		CreateRoadMapCommand request,
		CancellationToken cancellationToken)
	{
		var trip = await UnitOfWork.TripRepository.FindById(request.TripId);
		if (trip is null)
			return "Trip not found";

		var participants = await UnitOfWork.ParticipantRepository.FindSummariesByTripsIds([request.TripId]);

		var promptContext = new RoadMapPromptContext(
			trip.Destination,
			trip.StartAt,
			trip.EndAt,
			participants.Count()
		);

		try
		{
			var suggestions = await aiRoadMapService.GenerateRoadMapAsync(promptContext, cancellationToken);

			using (var transaction = UnitOfWork.StartTransaction())
			{
				try
				{
					var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

					await unitOfWorkTx.RoadMapRepository.DeleteByTripId(request.TripId);

					var roadMaps = suggestions.Select(s => RoadMap.Create(
						request.TripId,
						s.Date,
						s.Name,
						s.Address,
						s.Description,
						s.AvgCost
					));

					await unitOfWorkTx.RoadMapRepository.BulkInsert(roadMaps);

					transaction.Commit();

					return Result<Guid>.Success(request.TripId);
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Logger.LogError(ex, "Failed to create road map for trip {TripId}, requested by {UserId}", request.TripId, request.RequestedBy);
					throw;
				}
			}
		}
		catch (Exception ex) when (ex.Message.Contains("temporarily unavailable"))
		{
			return ex.Message;
		}
	}
}
