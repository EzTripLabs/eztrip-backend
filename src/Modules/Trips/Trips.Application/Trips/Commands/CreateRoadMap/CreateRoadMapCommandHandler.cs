using MediatR;
using Microsoft.Extensions.Logging;
using Trips.Application.Abstractions;
using Trips.Domain.Entities.Trip.RoadMap;
using Trips.Domain.Repositories;
using Trips.Domain.Services.Trip.RoadMap;
using RoadMap = Trips.Domain.Entities.Trip.RoadMap.RoadMap;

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

			var roadMap = RoadMap.Create(trip.Id);

			var items = suggestions.Select(s => RoadMapItem.Create(
				roadMap.Id,
				s.Date,
				s.Name,
				s.ExpectedTime,
				s.Address,
				s.Description,
				s.AvgCost
			));

			using (var transaction = UnitOfWork.StartTransaction())
			{
				try
				{
					var unitOfWorkTx = UnitOfWork.WithTransaction(transaction);

					await unitOfWorkTx.RoadMapRepository.Insert(roadMap);
					await unitOfWorkTx.RoadMapItemRepository.BulkInsert(items);

					transaction.Commit();
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Logger.LogError(ex, "Failed to create road map");
					return "Failed to create road map";
				}
			}

			return Result<Guid>.Success(roadMap.Id);
		}
		catch (Exception ex) when (ex.Message.Contains("temporariamente indisponível"))
		{
			return ex.Message;
		}
	}
}
