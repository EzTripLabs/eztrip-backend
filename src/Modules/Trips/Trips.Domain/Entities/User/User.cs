using Trips.Domain.Events.User;
using Trips.Domain.Primitives;

namespace Trips.Domain.Entities.User;

public class User : Entity
{
	public Guid Id { get; private set; }
	public string Name { get; private set; }
	public string AvatarPath { get; private set; }
	public string AvatarColor { get; private set; }
	public bool Active { get; private set; }
	public DateTime CreatedAt { get; private set; }
	public DateTime UpdatedAt { get; private set; }

	private User() { }

	public User(
		Guid id,
		string name,
		string avatarPath,
		string avatarColor,
		bool active,
		DateTime createdAt,
		DateTime updatedAt
	)
	{
		Id = id;
		Name = name;
		AvatarPath = avatarPath;
		AvatarColor = avatarColor;
		Active = active;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
	}

	public static User Create(string name)
	{
		var user = new User()
		{
			Id = Guid.CreateVersion7(),
			Name = name,
			AvatarPath = string.Empty,
			AvatarColor = string.Empty,
			Active = true,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
		};

		user.RaiseDomainEvent(new UserCreatedDomainEvent(user.Id));

		return user;
	}
}
