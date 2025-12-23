using System.Text.Json.Serialization;
using Trips.Domain.Aggregates.User;
using Trips.Domain.Primitives;

namespace Trips.Domain.Aggregates.Trip.Participant;

public class ParticipantSummary : Entity
{
	public Guid TripId { get; private set; }
	public Guid UserId { get; private set; }
	public string Name { get; private set; }
	public bool IsAdmin { get; private set; }
	public Avatar Avatar { get; private set; }

	[JsonConstructor]
	public ParticipantSummary(
		Guid trip_id,
		Guid user_id,
		string name,
		bool is_admin,
		string avatar_path,
		string avatar_color
	)
	{
		TripId = trip_id;
		UserId = user_id;
		Name = name;
		IsAdmin = is_admin;
		Avatar = new Avatar(avatar_path, name, avatar_color);
	}
}
