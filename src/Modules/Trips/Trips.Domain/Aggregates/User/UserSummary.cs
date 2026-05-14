namespace Trips.Domain.Aggregates.User;

public class UserSummary
{
	public Guid Id { get; private set; }
	public string Name { get; private set; }
	public Avatar Avatar { get; private set; }
	public string Language { get; private set; }

	public UserSummary(Entities.User.User user)
	{
		Id = user.Id;
		Name = user.Name;
		Avatar = new Avatar(user.AvatarUrl, user.Name, user.AvatarColor, user.UpdatedAt);
		Language = user.Language;
	}
}
