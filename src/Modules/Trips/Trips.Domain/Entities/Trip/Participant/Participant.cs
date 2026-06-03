using Trips.Domain.Events.Trip.Participant;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.Trip.Participant;

public class Participant : Entity
{
	public Guid TripId { get; private set; }
	public Guid UserId { get; private set; }
	public bool IsAdmin { get; private set; }
	public bool Active { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }
	public decimal? Budget { get; private set; }
	public string? BudgetCurrency { get; private set; }

	private Participant() { }

	public Participant(
		Guid tripId,
		Guid userId,
		bool isAdmin,
		bool active,
		DateTime createdAt,
		DateTime updatedAt,
		decimal? budget = null,
		string? budgetCurrency = null
	)
	{
		TripId = tripId;
		UserId = userId;
		IsAdmin = isAdmin;
		Active = active;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
		Budget = budget;
		BudgetCurrency = budgetCurrency;
	}

	public static Participant CreateAsAdmin(Guid tripId, Guid userId)
	{
		var participant = new Participant()
		{
			TripId = tripId,
			UserId = userId,
			IsAdmin = true,
			Active = true,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow
		};

		participant.RaiseDomainEvent(new ParticipantJoinedDomainEvent(
			participant.TripId,
			participant.UserId
		));

		return participant;
	}

	public static Participant CreateAsParticipant(Guid tripId, Guid userId)
	{
		var participant = new Participant()
		{
			TripId = tripId,
			UserId = userId,
			IsAdmin = false,
			Active = true,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow
		};

		participant.RaiseDomainEvent(new ParticipantJoinedDomainEvent(
			participant.TripId,
			participant.UserId
		));

		return participant;
	}

	public void SetBudget(decimal amount, string currency)
	{
		if (amount <= 0)
			throw new InvalidOperationException("Budget amount must be greater than zero.");

		if (string.IsNullOrWhiteSpace(currency))
			throw new InvalidOperationException("Budget currency is required.");

		Budget = amount;
		BudgetCurrency = currency;
		UpdatedAt = DateTime.UtcNow;
	}

	public void RemoveFromTheTrip(Guid? removedBy = null)
	{
		Active = false;
		IsAdmin = false;
		UpdatedAt = DateTime.UtcNow;

		if (removedBy is not null)
		{
			RaiseDomainEvent(new ParticipantRemovedDomainEvent(
				TripId,
				UserId,
				removedBy.Value
			));
		}
	}

	public void TransferAdminTo(Participant newAdmin)
	{
		IsAdmin = false;
		UpdatedAt = DateTime.UtcNow;

		newAdmin.MakeAdmin();

		RaiseDomainEvent(new ParticipantAdminTransferredDomainEvent(
			TripId,
			UserId,
			newAdmin.UserId
		));
	}

	public void MakeAdmin()
	{
		IsAdmin = true;
		UpdatedAt = DateTime.UtcNow;
	}

	public void ReactivateOnTheTrip()
	{
		Active = true;
		UpdatedAt = DateTime.UtcNow;

		RaiseDomainEvent(new ParticipantJoinedDomainEvent(
			TripId,
			UserId
		));
	}
}
