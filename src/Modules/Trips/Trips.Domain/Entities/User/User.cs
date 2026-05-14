using Trips.Domain.Aggregates.User;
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
	public string Language { get; private set; }
	public string AvatarUrl => BuildAvatarUrl(Id);

	private User() { }

	public User(
		Guid id,
		string name,
		string avatarPath,
		string avatarColor,
		bool active,
		DateTime createdAt,
		DateTime updatedAt,
		string language
	)
	{
		Id = id;
		Name = name;
		AvatarPath = avatarPath;
		AvatarColor = avatarColor;
		Active = active;
		CreatedAt = createdAt;
		UpdatedAt = updatedAt;
		Language = language;
	}

	public static User Create(string name, string? language)
	{
		var user = new User()
		{
			Id = Guid.CreateVersion7(),
			Name = name,
			AvatarPath = string.Empty,
			AvatarColor = Trips.Domain.Aggregates.User.Avatar.GetRandomColorHex(),
			Active = true,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
			Language = language ?? "ptBR",
		};

		user.RaiseDomainEvent(new UserCreatedDomainEvent(user.Id));

		return user;
	}

	public static string BuildAvatarUrl(Guid userId) => $"media/users/{userId}/avatar";

	public void ChangeLanguage(string language) => Language = language;

	public void UpdateProfile(string name, string avatarColor)
	{
		Name = name;
		AvatarColor = avatarColor;
		UpdatedAt = DateTime.UtcNow;
	}

	public void UpdateAvatarPath(string avatarPath)
	{
		AvatarPath = avatarPath;
		UpdatedAt = DateTime.UtcNow;
	}

	public void ClearAvatarPath()
	{
		AvatarPath = string.Empty;
		UpdatedAt = DateTime.UtcNow;
	}

	public void MarkAsDeleted()
	{
		Active = false;
		UpdatedAt = DateTime.UtcNow;
	}
}
