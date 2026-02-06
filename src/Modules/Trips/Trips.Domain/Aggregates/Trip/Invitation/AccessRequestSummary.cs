using System.Text.Json.Serialization;
using Trips.Domain.Aggregates.User;

namespace Trips.Domain.Aggregates.Trip.Invitation;

public class AccessRequestSummary
{
	public Guid Id { get; set; }
	public DateTime RequestedAt { get; set; }
	public Avatar RequesterAvatar { get; set; }
	public Guid RequesterId { get; set; }
	public string RequesterName { get; set; }

	[JsonConstructor]
	public AccessRequestSummary(
		Guid id,
		Guid requester_id,
		string requester_name,
		DateTime requested_at,
		string avatar_color
	)
	{
		Id = id;
		RequestedAt = requested_at;
		RequesterId = requester_id;
		RequesterName = requester_name;

		var avatarUrl = Entities.User.User.BuildAvatarUrl(requester_id);

		RequesterAvatar = new Avatar(avatarUrl, requester_name, avatar_color);
	}
}
